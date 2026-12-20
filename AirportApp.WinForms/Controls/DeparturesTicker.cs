using AirportApp.WinForms.Theme;

namespace AirportApp.WinForms.Controls;

/// <summary>
/// Havalimanı kalkış tabelası gibi sağdan sola kayan yazı bandı.
/// Metin iki kez arka arkaya çizilir; böylece kayarken boşluk oluşmaz.
/// </summary>
public class DeparturesTicker : Control
{
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 25 };
    private readonly Font _font = new("Segoe UI Semibold", 11f);
    private readonly Font _badgeFont = new("Segoe UI", 9f, FontStyle.Bold);
    private string _text = "Kalkış bilgileri yükleniyor...";
    private int _textWidth;
    private float _offset;

    public DeparturesTicker()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.ResizeRedraw, true);
        Height = AppTheme.S(42);
        _timer.Tick += (s, e) =>
        {
            _offset -= AppTheme.S(1) * 1.5f;
            if (_textWidth > 0 && -_offset >= _textWidth) _offset += _textWidth;   // bir tur bitti
            Invalidate();
        };
        _timer.Start();
    }

    /// <summary>Banda yazılacak kalkışları ayarlar.</summary>
    public void SetItems(IEnumerable<string> items)
    {
        _text = string.Join("      ✈      ", items) + "      ✈      ";
        _textWidth = TextRenderer.MeasureText(_text, _font).Width;
        _offset = 0;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(AppTheme.NavyLight);
        int badgeWidth = AppTheme.S(110);

        // Kayan yazı (rozetten sonra başlar)
        float x = badgeWidth + _offset;
        int y = (Height - _font.Height) / 2;
        while (x < Width)
        {
            TextRenderer.DrawText(g, _text, _font, new Point((int)x, y), AppTheme.TextLight);
            if (_textWidth <= 0) break;
            x += _textWidth;
        }

        // Soldaki mor "KALKIŞLAR" rozeti (yazının üstünde durur)
        using var badge = new SolidBrush(AppTheme.Accent);
        g.FillRectangle(badge, 0, 0, badgeWidth, Height);
        TextRenderer.DrawText(g, "KALKIŞLAR", _badgeFont, new Rectangle(0, 0, badgeWidth, Height),
            Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _timer.Dispose();
            _font.Dispose();
            _badgeFont.Dispose();
        }
        base.Dispose(disposing);
    }
}
