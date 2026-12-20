using AirportApp.Entities.Enums;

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
    };

    /// <summary>Türkçe karşılığı varsa onu, yoksa enum'un kendi adını döndürür.</summary>
    public static string Of(Enum value) => Texts.TryGetValue(value, out string? text) ? text : value.ToString();
}
