using System.Text.RegularExpressions;
using AirportApp.Entities.Common;
using AirportApp.Entities.Enums;

namespace AirportApp.Entities;

/// <summary>Bir yolcunun bir uçuş için aldığı bilet.</summary>
public class Ticket : BaseEntity
{
    /// <summary>13 haneli bilet numarası: havayolu ön eki + 10 rakam. Örnek: 2351234567890.</summary>
    public string TicketNumber { get; set; } = string.Empty;

    public int FlightId { get; set; }
    public Flight Flight { get; set; } = null!;

    public int PassengerId { get; set; }
    public Passenger Passenger { get; set; } = null!;

    /// <summary>Koltuk numarası. Örnek: 12C.</summary>
    public string SeatNumber { get; set; } = string.Empty;

    public SeatClass SeatClass { get; set; } = SeatClass.Economy;
    public decimal Price { get; set; }

    // "private set": durum sadece bu sınıfın metotlarıyla değişebilir (kapsülleme).
    public TicketStatus Status { get; private set; } = TicketStatus.Reserved;

    public DateTime PurchasedAt { get; set; } = DateTime.Now;

    /// <summary>Biletin ödemesi (bire-bir ilişki). Ödenmemişse null.</summary>
    public Payment? Payment { get; set; }

    /// <summary>Bu bilete bağlı bagajlar.</summary>
    public ICollection<Baggage> Baggages { get; set; } = new List<Baggage>();

    public override string DisplayName => $"{TicketNumber} - {SeatNumber}";

    /// <summary>Ödemeyi onaylar. Sadece rezerve bilet ödenebilir.</summary>
    public void MarkAsPaid()
    {
        if (Status != TicketStatus.Reserved)
            throw new InvalidOperationException("Sadece rezerve edilmiş bir bilet ödenebilir.");
        Status = TicketStatus.Paid;
    }

    /// <summary>Check-in yapar. Sadece ödenmiş bilet için yapılabilir.</summary>
    public void CheckIn()
    {
        if (Status != TicketStatus.Paid)
            throw new InvalidOperationException("Check-in için biletin ödenmiş olması gerekir.");
        Status = TicketStatus.CheckedIn;
    }

    /// <summary>Bileti iptal eder. Kullanılmış bilet iptal edilemez.</summary>
    public void Cancel()
    {
        if (Status is TicketStatus.Used or TicketStatus.Cancelled)
            throw new InvalidOperationException("Bu bilet artık iptal edilemez.");
        Status = TicketStatus.Cancelled;
    }

    protected override void AddValidationErrors(List<string> errors)
    {
        if (TicketNumber.Length != 13 || !TicketNumber.All(char.IsDigit))
            errors.Add("Bilet numarası 13 rakam olmalıdır.");
        if (FlightId <= 0) errors.Add("Uçuş seçilmelidir.");
        if (PassengerId <= 0) errors.Add("Yolcu seçilmelidir.");
        // Düzenli ifade (Regex): 1-2 rakam + A ile F arası bir harf. Örnek: 1A, 12C, 31F
        if (!Regex.IsMatch(SeatNumber, "^[0-9]{1,2}[A-F]$"))
            errors.Add("Koltuk numarası geçersiz (örnek: 12C).");
        if (Price <= 0) errors.Add("Fiyat 0'dan büyük olmalıdır.");
    }
}
