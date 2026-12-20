namespace AirportApp.Entities.Common;

/// <summary>
/// Tüm varlık sınıflarının ortak atası. "abstract" olduğu için tek başına
/// nesnesi oluşturulamaz; sadece Airport, Flight gibi sınıflar ondan türetilir.
/// </summary>
public abstract class BaseEntity : IValidatable
{
    /// <summary>Veritabanındaki birincil anahtar (Primary Key).</summary>
    public int Id { get; set; }

    /// <summary>Kaydın oluşturulma zamanı.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>Kaydın son güncellenme zamanı. Hiç güncellenmediyse null.</summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Kaydın ekranda nasıl görüneceği. Her alt sınıf kendine göre yazmak
    /// ZORUNDADIR (abstract) — çok biçimlilik (polymorphism) örneği.
    /// </summary>
    public abstract string DisplayName { get; }

    /// <summary>
    /// Doğrulama işleminin iskeleti. Listeyi burada oluşturur, kuralları
    /// alt sınıfa sorar (Template Method tasarım deseni).
    /// </summary>
    public IReadOnlyList<string> Validate()
    {
        var errors = new List<string>();
        AddValidationErrors(errors);
        return errors;
    }

    /// <summary>Hiç hata yoksa true döner.</summary>
    public bool IsValid => Validate().Count == 0;

    /// <summary>Her alt sınıf kendi kurallarını bu metotta ekler.</summary>
    protected abstract void AddValidationErrors(List<string> errors);

    /// <summary>
    /// object sınıfındaki ToString metodunu ezer (override). Böylece bir nesne
    /// ComboBox gibi kontrollerde DisplayName ile görünür.
    /// </summary>
    public override string ToString() => DisplayName;

    /// <summary>Metni temizler: null ise boş metin yapar, baştaki/sondaki boşlukları siler.</summary>
    protected static string Clean(string? value) => (value ?? string.Empty).Trim();
}
