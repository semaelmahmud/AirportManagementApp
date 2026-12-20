namespace AirportApp.Entities.Common;

/// <summary>
/// Yolcu ve personelin ortak özellikleri. BaseEntity'den türer (kalıtım),
/// kendisi de abstract'tır: "kişi" diye bir kayıt yoktur, ya yolcu ya personel vardır.
/// </summary>
public abstract class Person : BaseEntity
{
    // Alanlar private: dışarıdan doğrudan değiştirilemez (kapsülleme).
    private string _firstName = string.Empty;
    private string _lastName = string.Empty;

    /// <summary>Ad. Atanırken baştaki/sondaki boşluklar otomatik silinir.</summary>
    public string FirstName
    {
        get => _firstName;
        set => _firstName = Clean(value);
    }

    /// <summary>Soyad. Atanırken baştaki/sondaki boşluklar otomatik silinir.</summary>
    public string LastName
    {
        get => _lastName;
        set => _lastName = Clean(value);
    }

    public string? Email { get; set; }
    public string? Phone { get; set; }

    /// <summary>Ad ve soyadın birleşimi. Veritabanına yazılmaz, hesaplanır.</summary>
    public string FullName => $"{FirstName} {LastName}";

    /// <summary>Kişinin rolü ("Yolcu", "Personel"). Alt sınıf belirler.</summary>
    public abstract string Role { get; }

    public override string DisplayName => $"{FullName} ({Role})";

    protected override void AddValidationErrors(List<string> errors)
    {
        if (FirstName.Length < 2) errors.Add("Ad en az 2 karakter olmalıdır.");
        if (LastName.Length < 2) errors.Add("Soyad en az 2 karakter olmalıdır.");
        if (!string.IsNullOrWhiteSpace(Email) && !Email.Contains('@'))
            errors.Add("E-posta adresi geçersiz.");
    }
}
