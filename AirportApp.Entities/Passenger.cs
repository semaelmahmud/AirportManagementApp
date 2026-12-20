using AirportApp.Entities.Common;

namespace AirportApp.Entities;

/// <summary>Bir yolcu. Person sınıfından türer (kalıtım).</summary>
public class Passenger : Person
{
    private string _passportNumber = string.Empty;

    /// <summary>Pasaport numarası. Boşluklar silinir, büyük harfe çevrilir.</summary>
    public string PassportNumber
    {
        get => _passportNumber;
        set => _passportNumber = Clean(value).Replace(" ", "").ToUpperInvariant();
    }

    public string Nationality { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }

    /// <summary>Yolcunun biletleri.</summary>
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();

    /// <summary>Yolcunun bugünkü yaşı. Hesaplanır.</summary>
    public int Age
    {
        get
        {
            var today = DateTime.Today;
            int age = today.Year - BirthDate.Year;
            if (BirthDate.Date > today.AddYears(-age)) age--;   // doğum günü henüz gelmediyse
            return age;
        }
    }

    /// <summary>Person'daki soyut Role özelliğinin yolcu için cevabı (override).</summary>
    public override string Role => "Yolcu";

    protected override void AddValidationErrors(List<string> errors)
    {
        base.AddValidationErrors(errors);   // önce ad, soyad, e-posta kuralları (Person)
        if (PassportNumber.Length is < 6 or > 9 || !PassportNumber.All(char.IsLetterOrDigit))
            errors.Add("Pasaport numarası 6-9 harf/rakam olmalıdır.");
        if (string.IsNullOrWhiteSpace(Nationality)) errors.Add("Uyruk boş olamaz.");
        if (BirthDate > DateTime.Today) errors.Add("Doğum tarihi gelecekte olamaz.");
    }
}
