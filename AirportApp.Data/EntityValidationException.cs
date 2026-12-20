using AirportApp.Entities.Common;

namespace AirportApp.Data;

/// <summary>
/// Kendi özel hata sınıfımız: Exception sınıfından türer (kalıtım).
/// Geçersiz bir kayıt veritabanına yazılmak istendiğinde fırlatılır.
/// </summary>
public class EntityValidationException : Exception
{
    /// <summary>Kayıttaki tüm hata mesajları. Formlarda kullanıcıya gösterilir.</summary>
    public IReadOnlyList<string> Errors { get; }

    public EntityValidationException(BaseEntity entity, IReadOnlyList<string> errors)
        : base($"{entity.GetType().Name} kaydı geçersiz:{Environment.NewLine}- " +
               string.Join(Environment.NewLine + "- ", errors))
    {
        Errors = errors;
    }
}
