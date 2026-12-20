using AirportApp.Entities.Common;

namespace AirportApp.Entities;

/// <summary>Havalimanı personeli. Person sınıfından türer (kalıtım).</summary>
public class Employee : Person
{
    /// <summary>Sicil numarası. Örnek: P-1001.</summary>
    public string EmployeeNumber { get; set; } = string.Empty;

    /// <summary>Çalıştığı birim. Örnek: Check-in, Güvenlik, Yer Hizmetleri.</summary>
    public string Department { get; set; } = string.Empty;

    public DateTime HireDate { get; set; } = DateTime.Today;

    /// <summary>Person'daki soyut Role özelliğinin personel için cevabı (override).</summary>
    public override string Role => "Personel";

    protected override void AddValidationErrors(List<string> errors)
    {
        base.AddValidationErrors(errors);
        if (string.IsNullOrWhiteSpace(EmployeeNumber)) errors.Add("Sicil numarası boş olamaz.");
        if (string.IsNullOrWhiteSpace(Department)) errors.Add("Birim boş olamaz.");
        if (HireDate > DateTime.Today) errors.Add("İşe giriş tarihi gelecekte olamaz.");
    }
}
