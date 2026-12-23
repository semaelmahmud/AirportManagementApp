using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;

namespace AirportApp.WinForms.Theme;

/// <summary>
/// Uygulamanın renkleri ve görünüm ayarları tek yerde: lacivert + mor + altın + beyaz.
/// İki tema var: koyu ve açık. Zemine bağlı renkler (TextPrimary, Surface...) seçili temaya göre değişir.
/// </summary>
public static class AppTheme
{
    // --- Marka renkleri: iki temada da aynı ---
    public static readonly Color Navy = Color.FromArgb(11, 31, 58);          // ana lacivert (başlık şeridi)
    public static readonly Color NavyLight = Color.FromArgb(24, 50, 86);     // lacivert zemin üstü kutular
    public static readonly Color Accent = Color.FromArgb(124, 58, 237);      // mor (düğmeler)
    public static readonly Color AccentLight = Color.FromArgb(167, 139, 250); // açık mor
    public static readonly Color Gold = Color.FromArgb(212, 175, 55);        // altın (vurgu, sayılar)
    public static readonly Color GoldLight = Color.FromArgb(245, 208, 97);   // parlak altın
    public static readonly Color TextLight = Color.White;                    // lacivert zemin üstü yazı
    public static readonly Color Danger = Color.FromArgb(235, 87, 87);       // hata mesajları

    /// <summary>Koyu tema mı?</summary>
    public static bool IsDark { get; private set; } = true;

    // --- Temaya göre değişen renkler ---
    /// <summary>Ana yazı rengi (ekran zemininin üstünde).</summary>
    public static Color TextPrimary => IsDark ? Color.White : Color.FromArgb(20, 28, 48);

    /// <summary>İkincil, soluk yazı rengi.</summary>
    public static Color TextMuted => IsDark ? Color.FromArgb(165, 182, 204) : Color.FromArgb(96, 106, 128);

    /// <summary>Kutucuk/kart zemini.</summary>
    public static Color Surface => IsDark ? NavyLight : Color.White;

    /// <summary>Altın vurgu: açık temada okunurluk için biraz koyulaştırılır.</summary>
    public static Color GoldText => IsDark ? GoldLight : Color.FromArgb(166, 124, 0);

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

    /// <summary>Temayı değiştirir: DevExpress'in WXI teması koyu ("Darkness") veya açık paletle.</summary>
    public static void SetTheme(bool dark)
    {
        IsDark = dark;
        if (dark) UserLookAndFeel.Default.SetSkinStyle("WXI", "Darkness");
        else UserLookAndFeel.Default.SetSkinStyle("WXI", "Clearness");   // WXI'nin açık paleti (palet adı verilmezse önceki koyu palet kalıyordu)
    }

    /// <summary>Uygulama açılırken bir kez çağrılır: ekran ölçeği, yazı tipi ve DevExpress teması.</summary>
    public static void Apply(bool dark = true)
    {
        using (var graphics = Graphics.FromHwnd(IntPtr.Zero))
            DpiFactor = graphics.DpiX / 96f;   // 96 DPI = %100 ölçek

        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 10f);
        SetTheme(dark);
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
