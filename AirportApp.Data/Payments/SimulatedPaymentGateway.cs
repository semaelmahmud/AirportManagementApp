using AirportApp.Data.Services;
using AirportApp.Entities.Rules;

namespace AirportApp.Data.Payments;

/// <summary>
/// İnternet ve hesap gerektirmeyen sahte ödeme sağlayıcısı (demo ve test için).
/// Gerçek bankaların test kartı davranışını taklit eder: bazı kart numaraları bilerek reddedilir.
/// </summary>
public class SimulatedPaymentGateway : IPaymentGateway
{
    /// <summary>Bu numaralar "reddedildi" senaryosunu denemek içindir.</summary>
    private static readonly Dictionary<string, string> DeclinedCards = new()
    {
        ["4000000000000002"] = "Kart reddedildi: yetersiz bakiye.",
        ["4000000000000069"] = "Kart reddedildi: kartın süresi dolmuş.",
        ["4000000000000119"] = "Banka işlemi onaylamadı. Lütfen bankanızla görüşün.",
    };

    public string Name => "Simülasyon";

    public GatewayResult Charge(decimal amount, CardInfo card, string description)
    {
        Thread.Sleep(600);   // bankaya gidip gelme süresini taklit et

        string digits = CardValidator.Digits(card.Number);
        if (DeclinedCards.TryGetValue(digits, out string? reason))
            return new GatewayResult(false, null, reason);

        return new GatewayResult(true, $"SIM-{Guid.NewGuid():N}"[..16].ToUpperInvariant(), null);
    }
}
