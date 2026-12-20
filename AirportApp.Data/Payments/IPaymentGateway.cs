using AirportApp.Data.Services;

namespace AirportApp.Data.Payments;

/// <summary>Ödeme sağlayıcısının cevabı.</summary>
public record GatewayResult(bool Success, string? ProviderReference, string? ErrorMessage);

/// <summary>
/// Ödeme sağlayıcısı sözleşmesi (interface). Uygulamanın geri kalanı hangi sağlayıcının
/// (simülasyon, iyzico sandbox...) kullanıldığını bilmez; sadece bu arayüzü çağırır.
/// Yeni bir sağlayıcı eklemek = bu arayüzü uygulayan yeni bir sınıf yazmak.
/// </summary>
public interface IPaymentGateway
{
    /// <summary>Ekranda gösterilecek ad. Örnek: "Simülasyon", "iyzico (Sandbox)".</summary>
    string Name { get; }

    /// <summary>Karttan tutarı çeker.</summary>
    GatewayResult Charge(decimal amount, CardInfo card, string description);
}
