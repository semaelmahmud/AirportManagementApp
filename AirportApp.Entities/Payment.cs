using AirportApp.Entities.Common;
using AirportApp.Entities.Enums;

namespace AirportApp.Entities;

/// <summary>
/// Bir biletin ödemesi. Kartla ödemede güvenlik gereği kart numarasının sadece
/// maskelenmiş hali (**** **** **** 1234) saklanır; CVV hiçbir yerde saklanmaz.
/// </summary>
public class Payment : BaseEntity
{
    public int TicketId { get; set; }
    public Ticket Ticket { get; set; } = null!;

    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }

    /// <summary>Kart sahibinin adı (sadece kartla ödemede).</summary>
    public string? CardHolder { get; set; }

    /// <summary>Maskelenmiş kart numarası. Örnek: **** **** **** 1111</summary>
    public string? MaskedCardNumber { get; set; }

    /// <summary>Kart markası: Visa, Mastercard, American Express, Troy.</summary>
    public string? CardBrand { get; set; }

    /// <summary>Ödeme referans numarası (dekontta görünür).</summary>
    public string ReferenceNumber { get; set; } = string.Empty;

    public DateTime PaidAt { get; set; } = DateTime.Now;

    /// <summary>Ödemeyi alan kullanıcının adı.</summary>
    public string? ProcessedBy { get; set; }

    public override string DisplayName => $"{ReferenceNumber} - {Amount:#,##0} ₺";

    protected override void AddValidationErrors(List<string> errors)
    {
        if (TicketId <= 0) errors.Add("Bilet seçilmelidir.");
        if (Amount <= 0) errors.Add("Tutar 0'dan büyük olmalıdır.");
        if (string.IsNullOrWhiteSpace(ReferenceNumber)) errors.Add("Referans numarası boş olamaz.");
        if (Method == PaymentMethod.Card && string.IsNullOrWhiteSpace(MaskedCardNumber))
            errors.Add("Kart bilgisi eksik.");
    }
}
