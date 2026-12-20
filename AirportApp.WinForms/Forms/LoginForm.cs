using AirportApp.Data;
using AirportApp.Data.Services;
using AirportApp.Entities;
using AirportApp.WinForms.Theme;
using DevExpress.XtraEditors;

namespace AirportApp.WinForms.Forms;

/// <summary>Giriş penceresi. Başarılı girişte User dolar ve DialogResult.OK döner.</summary>
public class LoginForm : AuthFormBase
{
    private readonly AuthService _auth = new();
    private readonly TextEdit _username = new();
    private readonly TextEdit _password = PasswordBox();

    /// <summary>Giriş yapan kullanıcı.</summary>
    public AppUser? User { get; private set; }

    public LoginForm() : base("Giriş Yap", "Personel girişi", 480, 520)
    {
        _username.Properties.MaxLength = 50;
        _username.Properties.NullValuePrompt = "kullanıcı adı";
        _password.Properties.NullValuePrompt = "parola";

        var loginButton = AppTheme.AccentButton("Giriş Yap", (s, e) => Login());
        var registerButton = AppTheme.Button("Hesabın yok mu? Kayıt ol", (s, e) => OpenRegister());

        AddField("Kullanıcı adı", _username);
        AddField("Parola", _password);
        AddMessageArea();
        AddRow(loginButton);
        AddRow(registerButton);
        AcceptButton = loginButton;   // Enter = Giriş Yap
    }

    private void Login()
    {
        if (string.IsNullOrWhiteSpace(_username.Text) || string.IsNullOrEmpty(_password.Text))
        {
            ShowError("Kullanıcı adı ve parola gerekli.");
            return;
        }
        try
        {
            User = _auth.Login(_username.Text, _password.Text);
            DialogResult = DialogResult.OK;
        }
        catch (BusinessRuleException ex)
        {
            ShowError(ex.Message);
            _password.Text = string.Empty;   // güvenlik: yanlış parolayı kutuda bırakma
            _password.Focus();
        }
        catch (Exception ex)
        {
            ShowError("Bağlantı hatası: " + ex.Message);
        }
    }

    private void OpenRegister()
    {
        using var form = new RegisterForm(firstAdmin: false);
        if (form.ShowDialog(this) == DialogResult.OK && form.CreatedUser is AppUser user)
        {
            _username.Text = user.Username;
            _password.Text = string.Empty;
            _password.Focus();
            ShowInfo("Kayıt tamamlandı. Şimdi parolanla giriş yapabilirsin.");
        }
    }
}
