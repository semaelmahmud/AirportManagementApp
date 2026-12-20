using AirportApp.Entities;
using AirportApp.WinForms.Common;
using AirportApp.WinForms.Theme;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace AirportApp.WinForms.Editors;

/// <summary>Personel ekleme / düzenleme penceresi.</summary>
public class EmployeeEditForm : EditFormBase<Employee>
{
    private static readonly string[] Departments =
        { "Yönetim", "Check-in", "Güvenlik", "Bagaj", "Yer Hizmetleri", "Bilgi İşlem" };

    private readonly TextEdit _number = new();
    private readonly TextEdit _firstName = new();
    private readonly TextEdit _lastName = new();
    private readonly ComboBoxEdit _department = new();
    private readonly DateEdit _hireDate = new();
    private readonly TextEdit _email = new();
    private readonly TextEdit _phone = new();

    public EmployeeEditForm(Employee employee, bool isNew)
        : base(isNew ? "Yeni Personel" : "Personeli Düzenle", employee)
    {
        ClientSize = AppTheme.S(560, 480);
        _number.Properties.MaxLength = 20;
        _firstName.Properties.MaxLength = 50;
        _lastName.Properties.MaxLength = 50;
        _department.Properties.Items.AddRange(Departments);
        _department.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;   // sadece listeden seçilir
        EditorHelper.SetupDate(_hireDate, withTime: false);
        _email.Properties.MaxLength = 150;
        _phone.Properties.MaxLength = 20;
    }

    protected override void CreateFields()
    {
        AddField("Sicil No", _number);
        AddField("Ad", _firstName);
        AddField("Soyad", _lastName);
        AddField("Birim", _department);
        AddField("İşe Giriş", _hireDate);
        AddField("E-posta", _email);
        AddField("Telefon", _phone);
    }

    protected override void ReadFromEntity()
    {
        _number.Text = Entity.EmployeeNumber;
        _firstName.Text = Entity.FirstName;
        _lastName.Text = Entity.LastName;
        _department.Text = Entity.Department;
        _hireDate.DateTime = Entity.HireDate;
        _email.Text = Entity.Email ?? string.Empty;
        _phone.Text = Entity.Phone ?? string.Empty;
    }

    protected override void WriteToEntity()
    {
        Entity.EmployeeNumber = _number.Text.Trim();
        Entity.FirstName = _firstName.Text;
        Entity.LastName = _lastName.Text;
        Entity.Department = _department.Text;
        Entity.HireDate = _hireDate.DateTime.Date;
        Entity.Email = string.IsNullOrWhiteSpace(_email.Text) ? null : _email.Text.Trim();
        Entity.Phone = string.IsNullOrWhiteSpace(_phone.Text) ? null : _phone.Text.Trim();
    }
}
