using System.Globalization;
using System.Text.Json;
using System.Xml.Linq;

namespace AirportApp.Data.Services;

/// <summary>
/// Döviz kurları. Fiyatlar veritabanında TL olarak saklanır; ekranda seçilen para birimine çevrilir.
/// Kaynak: TCMB'nin herkese açık günlük kur dosyası (tcmb.gov.tr/kurlar/today.xml).
/// İnternet yoksa son kaydedilen kurlar, o da yoksa yaklaşık sabit değerler kullanılır.
/// </summary>
public static class CurrencyService
{
    private const string TcmbUrl = "https://www.tcmb.gov.tr/kurlar/today.xml";

    /// <summary>Desteklenen para birimleri.</summary>
    public static readonly string[] Codes = { "TRY", "USD", "EUR", "GBP", "CHF", "JPY", "SAR", "RUB" };

    /// <summary>İnternet ve önbellek yokken kullanılan YAKLAŞIK değerler (1 birim = ? TL).</summary>
    private static readonly Dictionary<string, decimal> ApproximateRates = new()
    {
        ["USD"] = 43.0m, ["EUR"] = 50.5m, ["GBP"] = 57.5m, ["CHF"] = 53.5m,
        ["JPY"] = 0.28m, ["SAR"] = 11.45m, ["RUB"] = 0.53m,
    };

    private static Dictionary<string, decimal> _rates = new(ApproximateRates);

    /// <summary>Kurların tarihi (TCMB'den geldiyse).</summary>
    public static DateTime? RatesDate { get; private set; }

    /// <summary>Kurlar TCMB'den bu oturumda alındıysa true.</summary>
    public static bool IsLive { get; private set; }

    private static string CacheFile => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "AirportApp", "rates.json");

    /// <summary>1 birim kaç TL eder.</summary>
    public static decimal TryPerUnit(string code) =>
        code == "TRY" ? 1m : _rates.TryGetValue(code, out decimal rate) && rate > 0 ? rate : 1m;

    /// <summary>TL tutarını istenen para birimine çevirir.</summary>
    public static decimal Convert(decimal tryAmount, string code) => tryAmount / TryPerUnit(code);

    /// <summary>
    /// Kurları yeniler: önce önbelleği okur, sonra TCMB'den günceller (en fazla 5 sn bekler).
    /// Hata olursa sessizce eldeki kurlarla devam eder; uygulama internetsiz de çalışır.
    /// </summary>
    public static void Refresh()
    {
        LoadCache();
        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
            string xml = http.GetStringAsync(TcmbUrl).GetAwaiter().GetResult();
            var parsed = Parse(xml, out DateTime? date);
            if (parsed.Count == 0) return;

            _rates = parsed;
            RatesDate = date;
            IsLive = true;
            SaveCache();
        }
        catch
        {
            // İnternet yok veya TCMB'ye ulaşılamadı: önbellek / yaklaşık kurlar kullanılır.
        }
    }

    /// <summary>TCMB XML'ini okur: her &lt;Currency&gt; için ForexSelling / Unit.</summary>
    private static Dictionary<string, decimal> Parse(string xml, out DateTime? date)
    {
        var doc = XDocument.Parse(xml);
        date = DateTime.TryParseExact((string?)doc.Root?.Attribute("Date"), "MM/dd/yyyy",
            CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d : null;

        var result = new Dictionary<string, decimal>();
        foreach (var currency in doc.Root?.Elements("Currency") ?? Enumerable.Empty<XElement>())
        {
            string? code = (string?)currency.Attribute("CurrencyCode");
            if (code is null || !Codes.Contains(code)) continue;

            string? selling = (string?)currency.Element("ForexSelling");
            if (string.IsNullOrWhiteSpace(selling)) selling = (string?)currency.Element("BanknoteSelling");
            if (!decimal.TryParse(selling, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value)) continue;
            if (!int.TryParse((string?)currency.Element("Unit"), out int unit) || unit <= 0) unit = 1;

            result[code] = value / unit;   // örnek: 100 JPY = 28 TL → 1 JPY = 0,28 TL
        }
        return result;
    }

    private record CacheData(DateTime? Date, Dictionary<string, decimal> Rates);

    private static void LoadCache()
    {
        try
        {
            if (!File.Exists(CacheFile)) return;
            var cache = JsonSerializer.Deserialize<CacheData>(File.ReadAllText(CacheFile));
            if (cache?.Rates is { Count: > 0 })
            {
                _rates = cache.Rates;
                RatesDate = cache.Date;
            }
        }
        catch { /* bozuk önbellek: yok say */ }
    }

    private static void SaveCache()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(CacheFile)!);
            File.WriteAllText(CacheFile, JsonSerializer.Serialize(new CacheData(RatesDate, _rates)));
        }
        catch { /* yazılamazsa önemli değil */ }
    }
}
