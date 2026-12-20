using AirportApp.Entities.Common;
using AirportApp.Entities.Enums;

namespace AirportApp.Entities;

/// <summary>
/// Yolcudan gelen değerlendirme, şikayet veya öneri. Personel kaydeder ve yanıtlar.
/// Yanıt ve durum sadece Respond metoduyla değişir (kapsülleme).
/// </summary>
public class Feedback : BaseEntity
{
    public const int MaxRating = 5;

    public FeedbackType Type { get; set; } = FeedbackType.Review;

    /// <summary>1-5 arası puan. Sadece değerlendirmelerde zorunlu.</summary>
    public int? Rating { get; set; }

    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;

    /// <summary>Konu başlığı: Check-in, Bagaj, Personel, Rötar, Temizlik, Diğer...</summary>
    public string? Category { get; set; }

    /// <summary>Kayıtlı yolcuysa bağlantı; değilse ContactName yazılır.</summary>
    public int? PassengerId { get; set; }
    public Passenger? Passenger { get; set; }
    public string? ContactName { get; set; }

    public FeedbackStatus Status { get; private set; } = FeedbackStatus.New;
    public string? Response { get; private set; }
    public string? RespondedBy { get; private set; }
    public DateTime? RespondedAt { get; private set; }

    /// <summary>Yıldızlarla puan: ★★★★☆ (hesaplanır, veritabanında yok).</summary>
    public string Stars => Rating is int r ? new string('★', r) + new string('☆', MaxRating - r) : "";

    /// <summary>Gönderenin adı: kayıtlı yolcu ya da elle yazılan ad.</summary>
    public string SenderName => Passenger?.FullName ?? ContactName ?? "-";

    public override string DisplayName => Subject;

    /// <summary>Geri bildirimi yanıtlar. resolve = true ise "Çözüldü", değilse "İnceleniyor" olur.</summary>
    public void Respond(string response, string? respondedBy, bool resolve)
    {
        if (string.IsNullOrWhiteSpace(response))
            throw new InvalidOperationException("Yanıt metni boş olamaz.");
        Response = response.Trim();
        RespondedBy = respondedBy;
        RespondedAt = DateTime.Now;
        Status = resolve ? FeedbackStatus.Resolved : FeedbackStatus.InProgress;
    }

    protected override void AddValidationErrors(List<string> errors)
    {
        if (Subject.Trim().Length < 3) errors.Add("Konu en az 3 karakter olmalıdır.");
        if (Message.Trim().Length < 10) errors.Add("Mesaj en az 10 karakter olmalıdır.");
        if (Type == FeedbackType.Review && Rating is not (>= 1 and <= MaxRating))
            errors.Add("Değerlendirme için 1-5 arası puan seçilmelidir.");
        if (PassengerId is null && string.IsNullOrWhiteSpace(ContactName))
            errors.Add("Yolcu seçin veya gönderenin adını yazın.");
    }
}
