using AirportApp.Data;
using AirportApp.Data.Services;
using AirportApp.Entities;
using AirportApp.Entities.Enums;
using AirportApp.WinForms.Theme;
using DevExpress.XtraEditors;

namespace AirportApp.WinForms.Forms;

/// <summary>
/// Kayıt penceresi. firstAdmin = true ise ilk kurulumdur ve oluşan hesap Yönetici olur;
/// sonraki kayıtlar Personel rolüyle açılır.
/// </summary>
public class RegisterForm : AuthFormBase
{
    private readonly AuthService _auth = new();
    private readonly UserRole _role;

    private readonly TextEdit _fullName = new();
    private readonly TextEdit _username = new();
    private readonly TextEdit _email = new();
    private readonly TextEdit _password = PasswordBox();
    private readonly TextEdit _passwordAgain = PasswordBox();

    /// <summary>Oluşturulan kullanıcı.</summary>
    public AppUser? CreatedUser { get; private set; }

    public RegisterForm(bool firstAdmin)
        : base(firstAdmin ? "İlk Kurulum" : "Kayıt Ol",
               firstAdmin ? "İlk kurulum: yönetici hesabını oluşturun" : "Yeni personel hesabı",
               520, 680)
    {
        _role = firstAdmin ? UserRole.Admin : UserRole.Staff;
        _fullName.Properties.MaxLength = 100;
        _username.Properties.MaxLength = 50;
        _email.Properties.MaxLength = 150;

        var hint = new LabelControl
        {
            Text = "Parola en az 8 karakter olmalı, harf ve rakam içermelidir.",
            AutoSizeMode = LabelAutoSizeMode.Vertical,
        };
        hint.Appearance.ForeColor = AppTheme.TextMuted;
        var saveButton = AppTheme.AccentButton(firstAdmin ? "Yöneticiyi Oluştur" : "Kayıt Ol", (s, e) => Register());

        AddField("Ad Soyad", _fullName);
        AddField("Kullanıcı adı", _username);
        AddField("E-posta", _email);
        AddField("Parola", _password);
        AddField("Parola (tekrar)", _passwordAgain);
        AddRow(hint);
        AddMessageArea();
        AddRow(saveButton);
        AcceptButton = saveButton;
    }

    private void Register()
    {
        try
        {
            CreatedUser = _auth.Register(_username.Text, _fullName.Text, _email.Text,
                _password.Text, _passwordAgain.Text, _role);
            DialogResult = DialogResult.OK;
        }
        catch (BusinessRuleException ex)
        {
            ShowError(ex.Message);
        }
        catch (EntityValidationException ex)
        {
            ShowError(string.Join(Environment.NewLine, ex.Errors));
        }
    }
}
