using AirportApp.Entities;
using AirportApp.WinForms.Common;
using AirportApp.WinForms.Theme;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace AirportApp.WinForms.Editors;

/// <summary>Yolcu ekleme / düzenleme penceresi.</summary>
public class PassengerEditForm : EditFormBase<Passenger>
{
    private static readonly string[] Countries =
    {
        "Türkiye", "Almanya", "Azerbaycan", "Birleşik Krallık", "Fransa", "Hollanda",
        "İtalya", "Güney Kore", "Birleşik Arap Emirlikleri", "ABD", "Rusya", "İspanya",
    };

    private readonly TextEdit _firstName = new();
    private readonly TextEdit _lastName = new();
    private readonly TextEdit _passport = new();
    private readonly ComboBoxEdit _nationality = new();
    private readonly DateEdit _birthDate = new();
    private readonly TextEdit _email = new();
    private readonly TextEdit _phone = new();

    public PassengerEditForm(Passenger passenger, bool isNew)
        : base(isNew ? "Yeni Yolcu" : "Yolcuyu Düzenle", passenger)
    {
        ClientSize = AppTheme.S(560, 480);
        _firstName.Properties.MaxLength = 50;
        _lastName.Properties.MaxLength = 50;
        _passport.Properties.MaxLength = 9;
        _passport.Properties.CharacterCasing = CharacterCasing.Upper;
        _nationality.Properties.Items.AddRange(Countries);
        _nationality.Properties.TextEditStyle = TextEditStyles.Standard;   // listede yoksa yazılabilir
        EditorHelper.SetupDate(_birthDate, withTime: false);
        _email.Properties.MaxLength = 150;
        _phone.Properties.MaxLength = 20;
    }

    protected override void CreateFields()
    {
        AddField("Ad", _firstName);
        AddField("Soyad", _lastName);
        AddField("Pasaport No", _passport);
        AddField("Uyruk", _nationality);
        AddField("Doğum Tarihi", _birthDate);
        AddField("E-posta", _email);
        AddField("Telefon", _phone);
    }

    protected override void ReadFromEntity()
    {
        _firstName.Text = Entity.FirstName;
        _lastName.Text = Entity.LastName;
        _passport.Text = Entity.PassportNumber;
        _nationality.Text = Entity.Nationality;
        _birthDate.DateTime = Entity.Id == 0 ? DateTime.Today.AddYears(-30) : Entity.BirthDate;
        _email.Text = Entity.Email ?? string.Empty;
        _phone.Text = Entity.Phone ?? string.Empty;
    }

    protected override void WriteToEntity()
    {
        Entity.FirstName = _firstName.Text;
        Entity.LastName = _lastName.Text;
        Entity.PassportNumber = _passport.Text;
        Entity.Nationality = _nationality.Text.Trim();
        Entity.BirthDate = _birthDate.DateTime.Date;
        Entity.Email = string.IsNullOrWhiteSpace(_email.Text) ? null : _email.Text.Trim();
        Entity.Phone = string.IsNullOrWhiteSpace(_phone.Text) ? null : _phone.Text.Trim();
    }
}
