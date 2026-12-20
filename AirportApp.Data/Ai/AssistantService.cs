using System.Globalization;
using System.Text;
using AirportApp.Entities;
using AirportApp.Entities.Enums;
using AirportApp.Entities.Rules;
using AirportApp.Data.Services;
using Microsoft.EntityFrameworkCore;

namespace AirportApp.Data.Ai;

/// <summary>
/// Yapay zeka asistanı. Soruyu modele göndermeden önce veritabanından ilgili bilgiyi
/// (uçuşlar, kurallar, istatistikler) toplayıp "bağlam" olarak ekler; böylece model
/// uydurmak yerine gerçek veriyle cevap verir. Model yoksa veya ulaşılamazsa
/// kurallara dayalı çevrimdışı cevap üretir.
/// GİZLİLİK: Modele yolcu adı, pasaport veya kart bilgisi GÖNDERİLMEZ.
/// </summary>
public class AssistantService
{
    private readonly IAiProvider _provider;

    public AssistantService(IAiProvider provider) => _provider = provider;
    public AssistantService() : this(AiProviderFactory.Create()) { }

    public string ProviderName => _provider.Name;
    public bool UsesModel => _provider.IsModel;

    /// <summary>Ayarlı model şu an gerçekten çalışıyor mu?</summary>
    public Task<bool> IsModelAvailableAsync(CancellationToken cancellationToken = default) =>
        _provider.IsModel ? _provider.IsAvailableAsync(cancellationToken) : Task.FromResult(false);

    /// <summary>Soruyu cevaplar. languageName: cevabın dili (örnek "Türkçe", "English").</summary>
    public async Task<string> AskAsync(string question, string languageName, CancellationToken cancellationToken = default)
    {
        var flights = FindRelevantFlights(question);
        if (!_provider.IsModel)
            return AnswerOffline(question, flights);

        string system =
            "Sen bir havalimanı yönetim sisteminin personel asistanısın. " +
            "SADECE aşağıdaki BAĞLAM'daki bilgilere dayanarak cevap ver; bağlamda olmayan uçuş, saat veya fiyat uydurma. " +
            "Bilgi yoksa bunu açıkça söyle. Kısa, net ve maddeli cevap ver. " +
            $"Cevabı {languageName} dilinde yaz. Fiyatlar Türk lirasıdır (₺).";
        string user = $"BAĞLAM:\n{BuildContext(flights)}\n\nSORU: {question}";

        try
        {
            return await _provider.AskAsync(system, user, cancellationToken);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or BusinessRuleException)
        {
            // Model çalışmazsa kullanıcı cevapsız kalmasın.
            return $"⚠ {_provider.Name} şu an yanıt veremedi ({ex.Message}). Çevrimdışı cevap:\n\n" +
                   AnswerOffline(question, flights);
        }
    }

    /// <summary>Geri bildirimleri yapay zekayla özetler (föydeki "metin özetleme" senaryosu).</summary>
    public async Task<string> SummarizeFeedbackAsync(IReadOnlyList<Feedback> items, string languageName,
        CancellationToken cancellationToken = default)
    {
        if (items.Count == 0) return "Özetlenecek geri bildirim yok.";

        // Gönderen adları GÖNDERİLMEZ; sadece tür, puan, kategori ve metin.
        var lines = items.Take(40).Select(f =>
            $"- [{f.Type}] puan:{f.Rating?.ToString() ?? "-"} kategori:{f.Category ?? "-"} | {f.Subject}: {f.Message}");
        string data = string.Join("\n", lines);

        if (!_provider.IsModel)
            return SummarizeOffline(items);

        string system =
            "Sen bir havalimanı müşteri deneyimi analistisin. Verilen geri bildirimleri özetle: " +
            "1) genel memnuniyet, 2) en sık şikayet konuları, 3) öne çıkan öneriler, 4) yönetime 3 somut aksiyon önerisi. " +
            $"Kısa ve maddeli yaz. Cevabı {languageName} dilinde yaz.";
        try
        {
            return await _provider.AskAsync(system, data, cancellationToken);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or BusinessRuleException)
        {
            return $"⚠ {_provider.Name} yanıt veremedi. Çevrimdışı özet:\n\n{SummarizeOffline(items)}";
        }
    }

    // ------------------------------------------------------------------ bağlam

    /// <summary>
    /// Sorudaki şehir / IATA kodlarına uyan, önümüzdeki 3 gündeki uçuşlar.
    /// Hiç eşleşme yoksa en yakın 25 kalkış.
    /// </summary>
    private static List<Flight> FindRelevantFlights(string question)
    {
        using var db = new AirportDbContext();
        var airports = db.Airports.AsNoTracking().ToList();
        string q = question.ToLower(new CultureInfo("tr-TR"));

        var matchedIds = airports
            .Where(a => q.Contains(a.City.ToLower(new CultureInfo("tr-TR"))) ||
                        q.Contains(a.IataCode.ToLowerInvariant() + " ") || q.EndsWith(a.IataCode.ToLowerInvariant()) ||
                        q.Contains(a.City.ToLower(new CultureInfo("tr-TR")).TrimEnd('ı', 'i', 'a', 'e')))
            .Select(a => a.Id)
            .ToList();

        DateTime now = DateTime.Now;
        var query = db.Flights.AsNoTracking()
            .Include(f => f.Airline).Include(f => f.DepartureAirport).Include(f => f.ArrivalAirport)
            .Where(f => f.DepartureTime >= now.AddHours(-2) && f.DepartureTime <= now.AddDays(3));

        if (matchedIds.Count > 0)
            query = query.Where(f => matchedIds.Contains(f.DepartureAirportId) || matchedIds.Contains(f.ArrivalAirportId));
        if (q.Contains("rötar") || q.Contains("gecik") || q.Contains("delay"))
            query = query.Where(f => f.Status == FlightStatus.Delayed);

        return query.OrderBy(f => f.DepartureTime).Take(25).ToList();
    }

    /// <summary>Modele gönderilen bağlam metni: bugün özeti, kurallar ve ilgili uçuşlar.</summary>
    private static string BuildContext(List<Flight> flights)
    {
        var stats = DashboardService.GetStats();
        var sb = new StringBuilder();
        sb.AppendLine($"Şu an: {DateTime.Now:dd.MM.yyyy HH:mm}");
        sb.AppendLine($"Bugünkü uçuş: {stats.TodayFlights}, bugün uçacak yolcu: {stats.TodayPassengers}, rötarlı uçuş: {stats.DelayedFlights}");
        sb.AppendLine("Kurallar: check-in kalkıştan 24 saat önce açılır; ücretsiz bagaj 23 kg, tek bagaj en fazla 32 kg, " +
                      $"bilet başına en fazla 2 bagaj, fazla kg başına {FareCalculator.ExcessBaggagePerKg:0} ₺; " +
                      $"Business = ekonominin {FareCalculator.BusinessMultiplier} katı (1-3. sıralar).");
        sb.AppendLine("Uçuşlar (no | havayolu | kalkış → varış | kalkış saati | varış saati | kapı | durum | ekonomi fiyatı):");
        foreach (var f in flights)
            sb.AppendLine($"{f.FlightNumber} | {f.Airline.Name} | {f.DepartureAirport.City} ({f.DepartureAirport.IataCode}) → " +
                          $"{f.ArrivalAirport.City} ({f.ArrivalAirport.IataCode}) | {f.DepartureTime:dd.MM HH:mm} | " +
                          $"{f.ArrivalTime:dd.MM HH:mm} | {f.Gate ?? "-"} | {f.Status} | {f.BasePrice:#,##0} ₺");
        return sb.ToString();
    }

    // ------------------------------------------------------------------ çevrimdışı

    /// <summary>Anahtar kelimelere göre kurallı cevap (dil modeli yokken).</summary>
    private static string AnswerOffline(string question, List<Flight> flights)
    {
        string q = question.ToLower(new CultureInfo("tr-TR"));

        if (q.Contains("bagaj") || q.Contains("baggage") || q.Contains("kg"))
            return "🧳 Bagaj kuralları:\n" +
                   $"• Ücretsiz hak: {Baggage.FreeAllowanceKg:0} kg\n" +
                   $"• Tek bagaj en fazla {Baggage.MaxWeightKg:0} kg, bilet başına en fazla {BaggageService.MaxBagsPerTicket} bagaj\n" +
                   $"• Fazlası kg başına {FareCalculator.ExcessBaggagePerKg:0} ₺ (örnek: 26 kg → 3 kg × {FareCalculator.ExcessBaggagePerKg:0} = {FareCalculator.ExcessBaggageFee(26):#,##0} ₺)";

        if (q.Contains("check-in") || q.Contains("checkin") || q.Contains("check in"))
            return "🛂 Check-in kalkıştan 24 saat önce açılır ve kalkışa kadar yapılabilir. " +
                   "Bilet ödenmiş olmalıdır. Check-in'den sonra bagaj kabulü yapılır.";

        if (q.Contains("bugün") || q.Contains("istatistik") || q.Contains("kaç uçuş") || q.Contains("today"))
        {
            var s = DashboardService.GetStats();
            return $"📊 Bugün: {s.TodayFlights} uçuş, {s.TodayPassengers} yolcu, {s.DelayedFlights} rötarlı uçuş. " +
                   $"Kayıtlı yolcu sayısı: {s.TotalPassengers}.";
        }

        bool asksFlights = q.Contains("uçuş") || q.Contains("sefer") || q.Contains("flight") || q.Contains("rötar") ||
                           q.Contains("kalkış") || q.Contains("var mı");
        if (asksFlights || flights.Count < 25)
        {
            if (flights.Count == 0) return "Bu kritere uyan, önümüzdeki 3 gün içinde uçuş bulamadım.";
            var sb = new StringBuilder($"✈ Bulduğum uçuşlar ({flights.Count}):\n");
            foreach (var f in flights.Take(12))
                sb.AppendLine($"• {f.FlightNumber} {f.DepartureAirport.IataCode} → {f.ArrivalAirport.IataCode}  " +
                              $"{f.DepartureTime:dd.MM HH:mm}  kapı {f.Gate ?? "-"}  {f.BasePrice:#,##0} ₺  ({f.Status})");
            if (flights.Count > 12) sb.AppendLine($"… ve {flights.Count - 12} uçuş daha.");
            return sb.ToString().TrimEnd();
        }

        return "Çevrimdışı moddayım. Şunları sorabilirsiniz:\n" +
               "• \"Yarın Ankara'ya uçuş var mı?\"\n• \"Rötarlı uçuşlar hangileri?\"\n" +
               "• \"Bagaj hakkı ne kadar?\"\n• \"Bugün kaç uçuş var?\"\n" +
               "Serbest sorular için appsettings.json'a Claude API anahtarı ekleyin veya Ollama'yı kurun.";
    }

    /// <summary>Dil modeli yokken basit istatistiksel özet.</summary>
    private static string SummarizeOffline(IReadOnlyList<Feedback> items)
    {
        var stats = FeedbackService.Stats(items.ToList());
        var topCategories = items.Where(f => f.Type == FeedbackType.Complaint && f.Category != null)
            .GroupBy(f => f.Category!).OrderByDescending(g => g.Count()).Take(3)
            .Select(g => $"{g.Key} ({g.Count()})");
        return $"• Ortalama puan: {(stats.AverageRating is double avg ? avg.ToString("0.0") + " / 5" : "-")}\n" +
               $"• {stats.Reviews} değerlendirme, {stats.Complaints} şikayet, {stats.Suggestions} öneri\n" +
               $"• Açık (çözülmemiş) kayıt: {stats.Open}\n" +
               $"• En çok şikayet edilen konular: {string.Join(", ", topCategories)}";
    }
}
