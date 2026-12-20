using AirportApp.Entities.Common;

namespace AirportApp.Entities;

/// <summary>Bir havalimanı. Örnek: IST - İstanbul Havalimanı.</summary>
public class Airport : BaseEntity
{
    private string _iataCode = string.Empty;

    /// <summary>3 harfli uluslararası kod (IATA). Atanırken büyük harfe çevrilir.</summary>
    public string IataCode
    {
        get => _iataCode;
        set => _iataCode = Clean(value).ToUpperInvariant();
    }

    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;

    /// <summary>Enlem ve boylam: iki havalimanı arası mesafeyi (fiyat için) hesaplamakta kullanılır.</summary>
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public override string DisplayName => $"{IataCode} - {Name}";

    protected override void AddValidationErrors(List<string> errors)
    {
        if (IataCode.Length != 3 || !IataCode.All(char.IsLetter))
            errors.Add("IATA kodu 3 harften oluşmalıdır (örnek: IST).");
        if (string.IsNullOrWhiteSpace(Name)) errors.Add("Havalimanı adı boş olamaz.");
        if (string.IsNullOrWhiteSpace(City)) errors.Add("Şehir boş olamaz.");
        if (string.IsNullOrWhiteSpace(Country)) errors.Add("Ülke boş olamaz.");
        if (Latitude is < -90 or > 90) errors.Add("Enlem -90 ile 90 arasında olmalıdır.");
        if (Longitude is < -180 or > 180) errors.Add("Boylam -180 ile 180 arasında olmalıdır.");
    }
}
