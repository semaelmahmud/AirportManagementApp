using AirportApp.Entities.Common;
using AirportApp.Entities.Enums;

namespace AirportApp.Entities;

/// <summary>Bir uçuş. Örnek: TK 2120, İstanbul → Ankara.</summary>
public class Flight : BaseEntity
{
    private string _flightNumber = string.Empty;

    /// <summary>Uçuş numarası. Örnek: "TK 2120". Büyük harfe çevrilir.</summary>
    public string FlightNumber
    {
        get => _flightNumber;
        set => _flightNumber = Clean(value).ToUpperInvariant();
    }

    // Yabancı anahtarlar (Foreign Key) ve gezinme özellikleri (navigation property).
    public int AirlineId { get; set; }
    public Airline Airline { get; set; } = null!;

    public int DepartureAirportId { get; set; }
    public Airport DepartureAirport { get; set; } = null!;

    public int ArrivalAirportId { get; set; }
    public Airport ArrivalAirport { get; set; } = null!;

    public DateTime DepartureTime { get; set; }
    public DateTime ArrivalTime { get; set; }

    public string? Gate { get; set; }

    /// <summary>Uçaktaki toplam koltuk sayısı.</summary>
    public int Capacity { get; set; }

    /// <summary>Ekonomi sınıfı taban fiyatı (TL).</summary>
    public decimal BasePrice { get; set; }

    public FlightStatus Status { get; set; } = FlightStatus.Scheduled;

    /// <summary>Bu uçuşa satılan biletler.</summary>
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();

    /// <summary>Uçuş süresi. Veritabanına yazılmaz, hesaplanır.</summary>
    public TimeSpan Duration => ArrivalTime - DepartureTime;

    public override string DisplayName =>
        $"{FlightNumber} {DepartureAirport?.IataCode} → {ArrivalAirport?.IataCode}";

    protected override void AddValidationErrors(List<string> errors)
    {
        if (string.IsNullOrWhiteSpace(FlightNumber)) errors.Add("Uçuş numarası boş olamaz.");
        if (AirlineId <= 0) errors.Add("Havayolu seçilmelidir.");
        if (DepartureAirportId <= 0) errors.Add("Kalkış havalimanı seçilmelidir.");
        if (ArrivalAirportId <= 0) errors.Add("Varış havalimanı seçilmelidir.");
        if (DepartureAirportId > 0 && DepartureAirportId == ArrivalAirportId)
            errors.Add("Kalkış ve varış havalimanı aynı olamaz.");
        if (ArrivalTime <= DepartureTime) errors.Add("Varış zamanı kalkıştan sonra olmalıdır.");
        if (Capacity <= 0) errors.Add("Kapasite 0'dan büyük olmalıdır.");
        if (BasePrice <= 0) errors.Add("Fiyat 0'dan büyük olmalıdır.");
    }
}
