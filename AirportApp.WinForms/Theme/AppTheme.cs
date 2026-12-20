using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;

namespace AirportApp.WinForms.Theme;

/// <summary>
/// Uygulamanın renkleri ve görünüm ayarları tek yerde: koyu lacivert + mor.
/// Bir rengi değiştirmek için sadece bu dosyayı düzenlemek yeterli.
/// </summary>
public static class AppTheme
{
    public static readonly Color Navy = Color.FromArgb(11, 31, 58);          // ana lacivert
    public static readonly Color NavyLight = Color.FromArgb(24, 50, 86);     // kutucuk arka planı
    public static readonly Color Accent = Color.FromArgb(124, 58, 237);      // vurgu rengi: mor (düğmeler, çizgi)
    public static readonly Color AccentLight = Color.FromArgb(167, 139, 250); // açık mor (lacivert üstünde sayılar)
    public static readonly Color TextLight = Color.White;
    public static readonly Color TextMuted = Color.FromArgb(165, 182, 204);  // ikincil yazı
    public static readonly Color Danger = Color.FromArgb(235, 87, 87);       // hata mesajları

    /// <summary>
    /// Ekran ölçek oranı. Windows'ta ölçek %100 ise 1, %250 ise 2,5 olur.
    /// Kodda yazdığımız piksel boyutları bu oranla çarpılır; böylece her ekranda düzgün görünür.
    /// </summary>
    public static float DpiFactor { get; private set; } = 1f;

    /// <summary>Piksel değerini ekran ölçeğine göre büyütür.</summary>
    public static int S(int pixels) => (int)Math.Round(pixels * DpiFactor);

    /// <summary>Boyutu (genişlik, yükseklik) ekran ölçeğine göre büyütür.</summary>
    public static Size S(int width, int height) => new(S(width), S(height));

    /// <summary>Kenar boşluğunu ekran ölçeğine göre büyütür.</summary>
    public static Padding P(int left, int top, int right, int bottom) =>
        new(S(left), S(top), S(right), S(bottom));

    /// <summary>Uygulama açılırken bir kez çağrılır: ekran ölçeği, yazı tipi ve DevExpress teması.</summary>
    public static void Apply()
    {
        using (var graphics = Graphics.FromHwnd(IntPtr.Zero))
            DpiFactor = graphics.DpiX / 96f;   // 96 DPI = %100 ölçek

        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 10f);
        // DevExpress'in "WXI" teması, koyu ("Darkness") renk paletiyle.
        UserLookAndFeel.Default.SetSkinStyle("WXI", "Darkness");
    }

    /// <summary>Standart düğme.</summary>
    public static SimpleButton Button(string text, EventHandler onClick)
    {
        var button = new SimpleButton
        {
            Text = text,
            Size = AppTheme.S(120, 36),
            Margin = AppTheme.P(8, 0, 0, 0),
        };
        button.Click += onClick;
        return button;
    }

    /// <summary>Mor vurgulu düğme (ana işlem: Yeni, Kaydet).</summary>
    public static SimpleButton AccentButton(string text, EventHandler onClick)
    {
        var button = Button(text, onClick);
        button.Appearance.BackColor = Accent;
        button.Appearance.ForeColor = Color.White;
        button.Appearance.Font = new Font("Segoe UI Semibold", 10f);
        button.Appearance.Options.UseBackColor = true;
        button.Appearance.Options.UseForeColor = true;
        button.Appearance.Options.UseFont = true;
        return button;
    }
}
