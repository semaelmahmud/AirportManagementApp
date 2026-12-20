using AirportApp.Data.Payments;
using AirportApp.Entities;
using AirportApp.Entities.Enums;
using AirportApp.Entities.Rules;
using Microsoft.EntityFrameworkCore;

namespace AirportApp.Data.Services;

/// <summary>Formdan gelen kart bilgisi. Sadece bellekte durur; bu haliyle hiçbir yere kaydedilmez.</summary>
public record CardInfo(string Holder, string Number, int ExpiryMonth, int ExpiryYear, string Cvv);

/// <summary>
/// Ödeme işlemleri. Kart önce burada biçim olarak doğrulanır, sonra ödeme sağlayıcısına
/// (IPaymentGateway: simülasyon veya iyzico sandbox) gönderilir.
/// Veritabanına sadece maskelenmiş kart numarası yazılır; CVV hiç saklanmaz.
/// </summary>
public class PaymentService
{
    private readonly Random _random = new();
    private readonly IPaymentGateway _gateway;

    /// <summary>Hangi sağlayıcı verilirse onunla çalışır (bağımlılığın dışarıdan verilmesi).</summary>
    public PaymentService(IPaymentGateway gateway) => _gateway = gateway;

    /// <summary>Ayar dosyasındaki sağlayıcıyla çalışır.</summary>
    public PaymentService() : this(PaymentGatewayFactory.Create()) { }

    /// <summary>Kullanılan sağlayıcının adı (ekranda gösterilir).</summary>
    public string ProviderName => _gateway.Name;

    public Payment PayByCard(int ticketId, CardInfo card, string? processedBy)
    {
        string brand = CardValidator.Brand(card.Number);
        var errors = new List<string>();
        if (card.Holder.Trim().Length < 3) errors.Add("Kart üzerindeki ad soyad eksik.");
        if (!CardValidator.IsLuhnValid(card.Number)) errors.Add("Kart numarası geçersiz.");
        if (!CardValidator.IsExpiryValid(card.ExpiryMonth, card.ExpiryYear, DateTime.Today))
            errors.Add("Son kullanma tarihi geçersiz veya geçmiş.");
        if (!CardValidator.IsCvvValid(card.Cvv, brand))
            errors.Add(brand == "American Express" ? "CVV 4 haneli olmalıdır." : "CVV 3 haneli olmalıdır.");
        if (errors.Count > 0)
            throw new BusinessRuleException(string.Join(Environment.NewLine, errors));

        // Bilet var mı, ödenebilir mi? Karttan para çekmeden ÖNCE kontrol et.
        decimal amount = GetPayableAmount(ticketId);

        GatewayResult result = _gateway.Charge(amount, card, $"Bilet ödemesi #{ticketId}");
        if (!result.Success)
            throw new BusinessRuleException(result.ErrorMessage ?? "Ödeme reddedildi.");

        return SavePayment(ticketId, PaymentMethod.Card, processedBy, payment =>
        {
            payment.ReferenceNumber = result.ProviderReference ?? payment.ReferenceNumber;
            payment.CardHolder = card.Holder.Trim().ToUpperInvariant();
            payment.MaskedCardNumber = CardValidator.Mask(card.Number);   // sadece son 4 hane
            payment.CardBrand = brand;
            // CVV bilerek hiçbir alana yazılmaz.
        });
    }

    public Payment PayCash(int ticketId, string? processedBy) =>
        SavePayment(ticketId, PaymentMethod.Cash, processedBy, _ => { });

    /// <summary>Ödenecek tutar. Bilet yoksa, ödenmişse veya rezerve değilse hata verir.</summary>
    private static decimal GetPayableAmount(int ticketId)
    {
        using var db = new AirportDbContext();
        Ticket ticket = db.Tickets.Include(t => t.Payment).AsNoTracking().FirstOrDefault(t => t.Id == ticketId)
            ?? throw new BusinessRuleException("Bilet bulunamadı.");
        if (ticket.Payment is not null || ticket.Status != TicketStatus.Reserved)
            throw new BusinessRuleException("Bu bilet ödeme beklemiyor (zaten ödenmiş veya iptal edilmiş).");
        return ticket.Price;
    }

    /// <summary>Ödeme kaydını oluşturur ve bileti "Ödendi" yapar; ikisi tek transaction içinde.</summary>
    private Payment SavePayment(int ticketId, PaymentMethod method, string? processedBy, Action<Payment> fill)
    {
        using var db = new AirportDbContext();
        using var transaction = db.Database.BeginTransaction();

        Ticket ticket = db.Tickets.Include(t => t.Payment).FirstOrDefault(t => t.Id == ticketId)
            ?? throw new BusinessRuleException("Bilet bulunamadı.");
        if (ticket.Payment is not null)
            throw new BusinessRuleException("Bu biletin ödemesi zaten alınmış.");

        try { ticket.MarkAsPaid(); }
        catch (InvalidOperationException ex) { throw new BusinessRuleException(ex.Message, ex); }

        var payment = new Payment
        {
            TicketId = ticketId,
            Amount = ticket.Price,
            Method = method,
            ReferenceNumber = $"PAY{DateTime.Now:yyyyMMddHHmmss}{_random.Next(100, 1000)}",
            PaidAt = DateTime.Now,
            ProcessedBy = processedBy,
        };
        fill(payment);

        db.Payments.Add(payment);
        db.SaveChanges();
        transaction.Commit();
        return payment;
    }
}
