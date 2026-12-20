using System.Drawing.Drawing2D;
using AirportApp.WinForms.Theme;

namespace AirportApp.WinForms.Controls;

/// <summary>
/// Sağ altta duran "✦ Yardım" düğmesi: maviden mora geçişli hap şekli, altın parıltılar.
/// Kendi çizdiğimiz bir kontrol: OnPaint ile çizilir, Region ile köşeleri gerçekten yuvarlatılır
/// (hap dışındaki alan tıklanamaz ve arkadaki ekran görünür).
/// </summary>
public class HelpButton : Control
{
    private static readonly Color Blue = Color.FromArgb(59, 91, 236);
    private static readonly Color Purple = Color.FromArgb(192, 38, 211);
    private readonly string _text;
    private bool _hover;

    public HelpButton(string text)
    {
        _text = text;
        DoubleBuffered = true;
        Cursor = Cursors.Hand;
        Size = AppTheme.S(196, 64);
        SetStyle(ControlStyles.ResizeRedraw, true);
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        using var pill = Pill(new RectangleF(0, 0, Width, Height));
        Region = new Region(pill);   // kontrolün şekli artık hap
    }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var bounds = new RectangleF(0, 0, Width, Height);

        // 1) Maviden mora geçiş
        using (var fill = new LinearGradientBrush(bounds, Blue, Purple, 0f))
            g.FillRectangle(fill, bounds);
        if (_hover)
            using (var light = new SolidBrush(Color.FromArgb(30, Color.White)))   // üzerine gelince hafif parlar
                g.FillRectangle(light, bounds);

        // 2) İnce açık kenarlık
        using (var path = Pill(new RectangleF(1, 1, Width - 3, Height - 3)))
        using (var border = new Pen(Color.FromArgb(110, 190, 200, 255), AppTheme.S(2)))
            g.DrawPath(border, path);

        // 3) Altın parıltılar: bir büyük, bir küçük dört köşeli yıldız
        float left = Height * 0.42f;
        DrawSparkle(g, new PointF(left + AppTheme.S(4), Height * 0.58f), AppTheme.S(13));
        DrawSparkle(g, new PointF(left + AppTheme.S(16), Height * 0.30f), AppTheme.S(6));
        DrawSparkle(g, new PointF(left - AppTheme.S(6), Height * 0.33f), AppTheme.S(5));

        // 4) Yazı
        using var font = new Font("Segoe UI", 14f, FontStyle.Bold);
        var textRect = new Rectangle((int)(left + AppTheme.S(30)), 0, Width - (int)(left + AppTheme.S(30)), Height);
        TextRenderer.DrawText(g, _text, font, textRect, Color.White,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding);
    }

    /// <summary>Dört köşeli parıltı (✦): dört uç ve aradaki içe çekilmiş noktalar.</summary>
    private static void DrawSparkle(Graphics g, PointF c, float r)
    {
        float i = r * 0.28f;   // içe çekilmiş noktaların uzaklığı
        var points = new[]
        {
            new PointF(c.X, c.Y - r), new PointF(c.X + i, c.Y - i),
            new PointF(c.X + r, c.Y), new PointF(c.X + i, c.Y + i),
            new PointF(c.X, c.Y + r), new PointF(c.X - i, c.Y + i),
            new PointF(c.X - r, c.Y), new PointF(c.X - i, c.Y - i),
        };
        using var gold = new SolidBrush(AppTheme.GoldLight);
        g.FillPolygon(gold, points);
    }

    /// <summary>Hap (iki ucu yarım daire) şekli.</summary>
    private static GraphicsPath Pill(RectangleF r)
    {
        var path = new GraphicsPath();
        float d = r.Height;
        path.AddArc(r.X, r.Y, d, d, 90, 180);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 180);
        path.CloseFigure();
        return path;
    }
}
