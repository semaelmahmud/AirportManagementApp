namespace AirportApp.Data.Payments;

/// <summary>
/// Ayar dosyasına (appsettings.json → "Payment:Provider") bakarak hangi ödeme sağlayıcısının
/// kullanılacağına karar verir (Factory tasarım deseni). Ayar yoksa simülasyon kullanılır.
/// </summary>
public static class PaymentGatewayFactory
{
    public static IPaymentGateway Create()
    {
        string provider = AppConfig.Get("Payment:Provider") ?? "Simulation";
        return provider switch
        {
            // "IyzicoSandbox" => new IyzicoPaymentGateway(...),   // API anahtarları alınınca eklenecek
            _ => new SimulatedPaymentGateway()
        };
    }
}
