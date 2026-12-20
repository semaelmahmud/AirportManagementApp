using AirportApp.WinForms.Controls;
using AirportApp.WinForms.Localization;
using AirportApp.WinForms.Theme;
using DevExpress.XtraEditors;

namespace AirportApp.WinForms.Forms;

/// <summary>Açılış ekranı: veritabanı hazırlanırken hareketli başlık ve ilerleme çubuğu gösterir.</summary>
public class SplashForm : Form
{
    public SplashForm()
    {
        FormBorderStyle = FormBorderStyle.None;   // çerçevesiz
        StartPosition = FormStartPosition.CenterScreen;
        ShowInTaskbar = false;
        TopMost = true;
        ClientSize = AppTheme.S(640, 300);
        BackColor = AppTheme.Navy;

        var banner = new AnimatedBanner("✈  AIRPORT MANAGEMENT", L.T("app.subtitle")) { Dock = DockStyle.Fill };
        var status = new Label
        {
            Text = L.T("splash.loading"),
            Dock = DockStyle.Bottom,
            Height = AppTheme.S(30),
            ForeColor = AppTheme.TextMuted,
            BackColor = AppTheme.Navy,
            TextAlign = ContentAlignment.MiddleCenter,
        };
        // DevExpress "sonsuz" ilerleme çubuğu: ne kadar süreceği bilinmeyen işler için
        var progress = new MarqueeProgressBarControl { Dock = DockStyle.Bottom, Height = AppTheme.S(6) };

        Controls.Add(banner);
        Controls.Add(status);
        Controls.Add(progress);
    }
}
