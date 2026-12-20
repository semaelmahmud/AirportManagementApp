using AirportApp.Entities.Common;

namespace AirportApp.Entities;

/// <summary>Bir havayolu şirketi. Örnek: TK - Türk Hava Yolları.</summary>
public class Airline : BaseEntity
{
    private string _iataCode = string.Empty;

    /// <summary>2 karakterli havayolu kodu (IATA). Örnek: TK, PC.</summary>
    public string IataCode
    {
        get => _iataCode;
        set => _iataCode = Clean(value).ToUpperInvariant();
    }

    public string Name { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;

    /// <summary>Bilet numarasının başındaki 3 haneli kod. Örnek: THY için 235.</summary>
    public string TicketPrefix { get; set; } = string.Empty;

    /// <summary>Bu havayolunun uçuşları (bire-çok ilişki).</summary>
    public ICollection<Flight> Flights { get; set; } = new List<Flight>();

    public override string DisplayName => $"{IataCode} - {Name}";

    protected override void AddValidationErrors(List<string> errors)
    {
        if (IataCode.Length != 2 || !IataCode.All(char.IsLetterOrDigit))
            errors.Add("Havayolu kodu 2 karakter olmalıdır (örnek: TK).");
        if (string.IsNullOrWhiteSpace(Name)) errors.Add("Havayolu adı boş olamaz.");
        if (TicketPrefix.Length != 3 || !TicketPrefix.All(char.IsDigit))
            errors.Add("Bilet ön eki 3 rakam olmalıdır (örnek: 235).");
    }
}
