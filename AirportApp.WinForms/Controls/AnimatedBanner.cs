using System.Drawing.Drawing2D;
using AirportApp.WinForms.Theme;

namespace AirportApp.WinForms.Controls;

/// <summary>
/// Hareketli başlık: lacivert → mor gökyüzü, yanıp sönen yıldızlar ve kıvrımlı bir
/// rota boyunca uçan uçak. Tamamen kodla çizilir (resim dosyası yok).
/// Bir Timer her 30 ms'de konumu ilerletir ve Invalidate() ile yeniden çizdirir.
/// </summary>
public class AnimatedBanner : Control
{
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 30 };
    private readonly string _title;
    private readonly string _subtitle;
    private readonly PointF[] _stars;          // 0..1 arası göreli konumlar
    private float _progress;                   // uçağın rota üzerindeki yeri: 0 → 1
    private float _textOpacity;                // yazının belirme efekti: 0 → 1
    private int _tick;

    public AnimatedBanner(string title, string subtitle)
    {
        _title = title;
        _subtitle = subtitle;
        DoubleBuffered = true;   // titremesiz çizim
        SetStyle(ControlStyles.ResizeRedraw, true);

        var random = new Random(7);
        _stars = Enumerable.Range(0, 40)
            .Select(_ => new PointF((float)random.NextDouble(), (float)random.NextDouble()))
            .ToArray();

        _timer.Tick += (s, e) =>
        {
            _tick++;
            _progress += 0.0045f;
            if (_progress > 1.15f) _progress = -0.15f;          // ekrandan çıkınca baştan gir
            _textOpacity = Math.Min(1f, _textOpacity + 0.035f);
            Invalidate();
        };
        _timer.Start();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var area = ClientRectangle;
        if (area.Width < 10 || area.Height < 10) return;

        // 1) Gökyüzü: soldan sağa lacivert → mor geçiş
        using (var sky = new LinearGradientBrush(area, AppTheme.Navy, Color.FromArgb(58, 28, 118), 0f))
            g.FillRectangle(sky, area);

        // 2) Yıldızlar: her biri farklı hızda yanıp söner (sinüs dalgası)
        for (int i = 0; i < _stars.Length; i++)
        {
            int alpha = (int)(90 + 90 * Math.Sin(_tick * 0.05 + i));
            using var star = new SolidBrush(Color.FromArgb(Math.Clamp(alpha, 0, 255), Color.White));
            float size = AppTheme.S(i % 3 == 0 ? 3 : 2);
            g.FillEllipse(star, _stars[i].X * area.Width, _stars[i].Y * area.Height, size, size);
        }

        // 3) Rota: Bézier eğrisi (sol alttan sağ üste)
        PointF p0 = new(area.Width * 0.38f, area.Height * 0.85f);
        PointF p1 = new(area.Width * 0.55f, area.Height * 0.10f);
        PointF p2 = new(area.Width * 0.75f, area.Height * 1.00f);
        PointF p3 = new(area.Width * 0.98f, area.Height * 0.25f);
        using (var route = new Pen(Color.FromArgb(110, AppTheme.AccentLight), AppTheme.S(2)) { DashStyle = DashStyle.Dash })
            g.DrawBezier(route, p0, p1, p2, p3);
        using (var dot = new SolidBrush(AppTheme.AccentLight))
        {
            float r = AppTheme.S(4);
            g.FillEllipse(dot, p0.X - r, p0.Y - r, r * 2, r * 2);
            g.FillEllipse(dot, p3.X - r, p3.Y - r, r * 2, r * 2);
        }

        // 4) Uçak: eğri üzerindeki nokta + eğimine göre döndürülmüş
        float t = Math.Clamp(_progress, 0f, 1f);
        PointF position = Bezier(p0, p1, p2, p3, t);
        PointF direction = BezierTangent(p0, p1, p2, p3, t);
        float angle = (float)(Math.Atan2(direction.Y, direction.X) * 180 / Math.PI);
        if (_progress is > 0f and < 1f)
            DrawPlane(g, position, angle, AppTheme.S(16));

        // 5) Yazılar: yavaşça belirir
        int textAlpha = (int)(255 * _textOpacity);
        using var titleFont = new Font("Segoe UI Semibold", 18f);
        using var subtitleFont = new Font("Segoe UI", 10.5f);
        using var titleBrush = new SolidBrush(Color.FromArgb(textAlpha, Color.White));
        using var subtitleBrush = new SolidBrush(Color.FromArgb(textAlpha, AppTheme.TextMuted));
        float left = AppTheme.S(28);
        float top = area.Height / 2f - AppTheme.S(30);
        g.DrawString(_title, titleFont, titleBrush, left, top);
        g.DrawString(_subtitle, subtitleFont, subtitleBrush, left, top + AppTheme.S(38));
    }

    /// <summary>Kübik Bézier eğrisinde t anındaki nokta.</summary>
    private static PointF Bezier(PointF a, PointF b, PointF c, PointF d, float t)
    {
        float u = 1 - t;
        return new PointF(
            u * u * u * a.X + 3 * u * u * t * b.X + 3 * u * t * t * c.X + t * t * t * d.X,
            u * u * u * a.Y + 3 * u * u * t * b.Y + 3 * u * t * t * c.Y + t * t * t * d.Y);
    }

    /// <summary>Eğrinin t anındaki yönü (türev): uçağın burnu bu yöne döner.</summary>
    private static PointF BezierTangent(PointF a, PointF b, PointF c, PointF d, float t)
    {
        float u = 1 - t;
        return new PointF(
            3 * u * u * (b.X - a.X) + 6 * u * t * (c.X - b.X) + 3 * t * t * (d.X - c.X),
            3 * u * u * (b.Y - a.Y) + 6 * u * t * (c.Y - b.Y) + 3 * t * t * (d.Y - c.Y));
    }

    /// <summary>Burnu sağa bakan basit uçak silueti çizer (gövde, kanatlar, kuyruk).</summary>
    public static void DrawPlane(Graphics g, PointF center, float angle, float size, Brush? brush = null)
    {
        PointF[] Scale(params (float X, float Y)[] points) =>
            points.Select(p => new PointF(p.X * size, p.Y * size)).ToArray();

        using var plane = new GraphicsPath();
        plane.AddPolygon(Scale((1.0f, 0), (0.75f, -0.10f), (-0.85f, -0.10f), (-1.0f, 0), (-0.85f, 0.10f), (0.75f, 0.10f)));  // gövde
        plane.AddPolygon(Scale((0.25f, -0.09f), (-0.25f, -0.80f), (-0.42f, -0.80f), (-0.15f, -0.09f)));                      // üst kanat
        plane.AddPolygon(Scale((0.25f, 0.09f), (-0.25f, 0.80f), (-0.42f, 0.80f), (-0.15f, 0.09f)));                          // alt kanat
        plane.AddPolygon(Scale((-0.70f, -0.09f), (-0.92f, -0.38f), (-1.0f, -0.38f), (-0.88f, -0.09f)));                      // kuyruk
        plane.AddPolygon(Scale((-0.70f, 0.09f), (-0.92f, 0.38f), (-1.0f, 0.38f), (-0.88f, 0.09f)));

        using var matrix = new Matrix();
        matrix.Translate(center.X, center.Y);
        matrix.Rotate(angle);
        plane.Transform(matrix);

        if (brush is not null)
        {
            g.FillPath(brush, plane);   // dışarıdan verilen fırça (örnek: geçişli renk)
            return;
        }
        using var fill = new SolidBrush(Color.White);
        g.FillPath(fill, plane);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _timer.Dispose();   // zamanlayıcıyı durdur
        base.Dispose(disposing);
    }
}
