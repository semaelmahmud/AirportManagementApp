namespace AirportApp.Data;

/// <summary>
/// İş kuralı ihlali: "Koltuk dolu", "Bu uçuşa artık bilet satılamaz" gibi.
/// Kullanıcıya olduğu gibi gösterilebilecek bir mesaj taşır.
/// </summary>
public class BusinessRuleException : Exception
{
    public BusinessRuleException(string message, Exception? inner = null) : base(message, inner) { }
}
