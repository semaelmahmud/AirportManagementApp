using AirportApp.Entities.Enums;

namespace AirportApp.Entities.Rules;

/// <summary>
/// Bilet fiyatı kuralları. Rakamlar 2026 Türkiye piyasasına yakın olacak şekilde seçildi:
/// İstanbul–Ankara THY ≈ 3.000 ₺, Pegasus ≈ 1.500 ₺; İstanbul–Paris ≈ 11.000 ₺.
/// </summary>
public static class FareCalculator
{
    /// <summary>Business sınıfı, ekonominin kaç katı.</summary>
    public const decimal BusinessMultiplier = 2.5m;

    /// <summary>Mesafeye göre tam hizmet (THY gibi) ekonomi taban fiyatı.</summary>
    public static decimal BaseFare(double km, bool domestic)
    {
        double fare = domestic
            ? 2200 + 2.2 * km                 // yurt içi
            : km < 4000
                ? 3000 + 3.6 * km             // kısa/orta mesafe yurt dışı
                : 7000 + 3.1 * km;            // uzun mesafe
        return (decimal)fare;
    }

    /// <summary>
    /// Kalkış gününe göre fiyat: Cuma/Pazar %15 pahalı, Salı/Çarşamba %7 ucuz.
    /// Düşük maliyetli havayolları (Pegasus, AJet...) daha ucuzdur. Sonuç tam TL'ye yuvarlanır.
    /// </summary>
    public static decimal Calculate(double km, bool domestic, bool lowCost, DateTime departure)
    {
        decimal fare = BaseFare(km, domestic);
        if (lowCost) fare *= domestic ? 0.52m : 0.42m;

        fare *= departure.DayOfWeek switch
        {
            DayOfWeek.Friday or DayOfWeek.Sunday => 1.15m,
            DayOfWeek.Tuesday or DayOfWeek.Wednesday => 0.93m,
            _ => 1.00m
        };
        return Math.Round(fare);
    }

    /// <summary>Koltuk sınıfına göre son fiyat.</summary>
    public static decimal ForSeatClass(decimal economyPrice, SeatClass seatClass) =>
        seatClass == SeatClass.Business ? Math.Round(economyPrice * BusinessMultiplier) : economyPrice;

    /// <summary>Fazla bagaj ücreti (kg başına).</summary>
    public const decimal ExcessBaggagePerKg = 300m;

    /// <summary>Ücretsiz hakkı (23 kg) aşan her kg için ücret. Örnek: 26,5 kg → 4 kg × 300 = 1.200 ₺.</summary>
    public static decimal ExcessBaggageFee(decimal weightKg) =>
        weightKg > Baggage.FreeAllowanceKg
            ? Math.Ceiling(weightKg - Baggage.FreeAllowanceKg) * ExcessBaggagePerKg
            : 0m;
}
