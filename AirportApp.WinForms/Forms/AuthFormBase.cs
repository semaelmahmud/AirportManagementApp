using AirportApp.WinForms.Theme;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;

namespace AirportApp.WinForms.Forms;

/// <summary>
/// Giriş ve kayıt pencerelerinin ortak atası: lacivert başlık, mor çizgi,
/// alanlar için LayoutControl ve hata/bilgi mesajı alanı.
/// </summary>
public abstract class AuthFormBase : XtraForm
{
    private readonly LayoutControl _layout = new() { Dock = DockStyle.Fill };
    private readonly LabelControl _message = new()
    {
        AutoSizeMode = LabelAutoSizeMode.Vertical,
        Visible = false,
    };

    protected AuthFormBase(string windowTitle, string subtitle, int width, int height)
    {
        Text = windowTitle;
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = AppTheme.S(width, height);

        var header = new Panel { Dock = DockStyle.Top, Height = AppTheme.S(110), BackColor = AppTheme.Navy, Padding = AppTheme.P(28, 18, 28, 12) };
        var subtitleLabel = new Label
        {
            Text = subtitle, Dock = DockStyle.Top, Height = AppTheme.S(30),
            ForeColor = AppTheme.TextMuted, Font = new Font("Segoe UI", 10.5f),
        };
        var titleLabel = new Label
        {
            Text = "✈  AIRPORT MANAGEMENT", Dock = DockStyle.Top, Height = AppTheme.S(44),
            ForeColor = AppTheme.TextLight, Font = new Font("Segoe UI Semibold", 16f),
        };
        header.Controls.Add(subtitleLabel);
        header.Controls.Add(titleLabel);

        Controls.Add(_layout);
        Controls.Add(new Panel { Dock = DockStyle.Top, Height = AppTheme.S(3), BackColor = AppTheme.Accent });
        Controls.Add(header);
    }

    /// <summary>"Etiket: kutu" satırı ekler.</summary>
    protected void AddField(string caption, Control control) => _layout.Root.AddItem(caption, control);

    /// <summary>Etiketsiz satır ekler (düğme, bağlantı...).</summary>
    protected void AddRow(Control control)
    {
        var item = _layout.Root.AddItem("", control);
        item.TextVisible = false;
    }

    /// <summary>Mesaj alanını forma ekler (alanlardan sonra çağrılır).</summary>
    protected void AddMessageArea() => AddRow(_message);

    protected void ShowError(string message) => ShowMessage(message, AppTheme.Danger);

    protected void ShowInfo(string message) => ShowMessage(message, AppTheme.AccentLight);

    private void ShowMessage(string message, Color color)
    {
        _message.Text = message;
        _message.Appearance.ForeColor = color;
        _message.Visible = true;
    }

    /// <summary>Parola kutusu: yazılanlar nokta olarak görünür.</summary>
    protected static TextEdit PasswordBox()
    {
        var box = new TextEdit();
        box.Properties.UseSystemPasswordChar = true;
        box.Properties.MaxLength = 100;
        return box;
    }
}
