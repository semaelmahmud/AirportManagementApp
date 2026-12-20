using AirportApp.Entities.Enums;
using AirportApp.WinForms.Localization;

namespace AirportApp.WinForms.Common;

/// <summary>Enum değerlerinin ekranda görünecek Türkçe karşılıkları.</summary>
public static class EnumText
{
    private static readonly Dictionary<Enum, string> Texts = new()
    {
        [FlightStatus.Scheduled] = "Planlandı",
        [FlightStatus.Boarding] = "Biniş",
        [FlightStatus.Departed] = "Kalktı",
        [FlightStatus.Landed] = "İndi",
        [FlightStatus.Delayed] = "Rötarlı",
        [FlightStatus.Cancelled] = "İptal",

        [TicketStatus.Reserved] = "Rezerve",
        [TicketStatus.Paid] = "Ödendi",
        [TicketStatus.CheckedIn] = "Check-in yapıldı",
        [TicketStatus.Used] = "Kullanıldı",
        [TicketStatus.Cancelled] = "İptal",

        [SeatClass.Economy] = "Ekonomi",
        [SeatClass.Business] = "Business",

        [BaggageStatus.CheckedIn] = "Teslim alındı",
        [BaggageStatus.Loaded] = "Uçağa yüklendi",
        [BaggageStatus.Arrived] = "Varışta",
        [BaggageStatus.Delivered] = "Teslim edildi",
        [BaggageStatus.Lost] = "Kayıp",

        [UserRole.Admin] = "Yönetici",
        [UserRole.Staff] = "Personel",

        [PaymentMethod.Card] = "Kart",
        [PaymentMethod.Cash] = "Nakit",

        [FeedbackType.Review] = "Değerlendirme",
        [FeedbackType.Complaint] = "Şikayet",
        [FeedbackType.Suggestion] = "Öneri",
        [FeedbackStatus.New] = "Yeni",
        [FeedbackStatus.InProgress] = "İnceleniyor",
        [FeedbackStatus.Resolved] = "Çözüldü",
    };

    /// <summary>
    /// Enum değerinin seçili dildeki karşılığı (anahtar: enum.TürAdı.DeğerAdı).
    /// Çeviri yoksa Türkçesi, o da yoksa enum'un kendi adı döner.
    /// </summary>
    public static string Of(Enum value)
    {
        string key = $"enum.{value.GetType().Name}.{value}";
        if (L.Has(key)) return L.T(key);
        return Texts.TryGetValue(value, out string? text) ? text : value.ToString();
    }

    /// <summary>Bir enum'un tüm değerleri, açılır listelerde kullanmak için. Örnek: Items&lt;FlightStatus&gt;().</summary>
    public static List<EnumItem> Items<TEnum>() where TEnum : struct, Enum =>
        Enum.GetValues<TEnum>().Select(value => new EnumItem(value, Of(value))).ToList();
}

/// <summary>Açılır listedeki bir enum seçeneği: değer + Türkçe metin.</summary>
public record EnumItem(object Value, string Text);
