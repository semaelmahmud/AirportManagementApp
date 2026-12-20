using System.Drawing.Drawing2D;
using AirportApp.WinForms.Localization;
using AirportApp.WinForms.Theme;
using DevExpress.XtraEditors;

namespace AirportApp.WinForms.Controls;

/// <summary>
/// Ana sayfanın vitrini: solda serif başlık (altın renkli italik kelimeyle), açıklama ve iki düğme;
/// sağda büyük uçak çizimi, kesik çizgili yörünge, yörüngede dönen altın nokta ve yüzen bilgi kartları.
/// Her şey kodla çizilir. Timer ile uçak hafifçe süzülür, kartlar yukarı-aşağı yüzer.
/// </summary>
public class HeroBanner : Control
{
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 30 };
    private readonly SimpleButton _primary;
    private readonly SimpleButton _secondary;
    private readonly string _nextFlight;
    private readonly int _destinations;
    private int _tick;

    public HeroBanner(Action onPrimary, Action onSecondary, string nextFlight, int destinations)
    {
        _nextFlight = nextFlight;
        _destinations = destinations;
        DoubleBuffered = true;
        SetStyle(ControlStyles.ResizeRedraw, true);

        _primary = AppTheme.AccentButton("✈  " + L.T("hero.search"), (s, e) => onPrimary());
        _secondary = AppTheme.Button("▣  " + L.T("hero.checkin"), (s, e) => onSecondary());
        foreach (var button in new[] { _primary, _secondary })
        {
            button.Size = AppTheme.S(210, 48);
            button.Appearance.Font = new Font("Segoe UI Semibold", 11f);
            button.Appearance.Options.UseFont = true;
            Controls.Add(button);
        }

        _timer.Tick += (s, e) => { _tick++; Invalidate(); };
        _timer.Start();
    }

    private Color HeroText => AppTheme.IsDark ? Color.White : AppTheme.Navy;

    protected override void OnLayout(LayoutEventArgs levent)
    {
        base.OnLayout(levent);
        int left = AppTheme.S(40);
        int top = Height - AppTheme.S(84);
        _primary.Location = new Point(left, top);
        _secondary.Location = new Point(left + _primary.Width + AppTheme.S(14), top);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        var area = ClientRectangle;
        if (area.Width < 50 || area.Height < 50) return;

        PaintBackground(g, area);
        PaintText(g, area);
        PaintIllustration(g, area);
    }

    /// <summary>Zemin: koyu temada lacivert → mor, açık temada beyaz → lavanta; köşede mor ışıltı.</summary>
    private void PaintBackground(Graphics g, Rectangle area)
    {
        (Color from, Color to) = AppTheme.IsDark
            ? (AppTheme.Navy, Color.FromArgb(46, 22, 96))
            : (Color.FromArgb(252, 250, 255), Color.FromArgb(234, 226, 255));
        using (var background = new LinearGradientBrush(area, from, to, 20f))
            g.FillRectangle(background, area);

        // Yumuşak ışıltı: merkezden kenara saydamlaşan elips
        var glowRect = new RectangleF(area.Width * 0.55f, -area.Height * 0.3f, area.Width * 0.6f, area.Height * 1.4f);
        using var glowPath = new GraphicsPath();
        glowPath.AddEllipse(glowRect);
        using var glow = new PathGradientBrush(glowPath)
        {
            CenterColor = Color.FromArgb(AppTheme.IsDark ? 70 : 50, AppTheme.Accent),
            SurroundColors = new[] { Color.FromArgb(0, AppTheme.Accent) },
        };
        g.FillPath(glow, glowPath);
    }

    /// <summary>Sol taraf: etiket, iki satırlık serif başlık ve açıklama.</summary>
    private void PaintText(Graphics g, Rectangle area)
    {
        float x = AppTheme.S(40);
        float y = AppTheme.S(30);
        float textWidth = area.Width * 0.52f;

        using var tagFont = new Font("Segoe UI", 9f, FontStyle.Bold);
        using var goldBrush = new SolidBrush(AppTheme.GoldText);
        g.DrawString("✦  " + L.T("hero.tagline"), tagFont, goldBrush, x, y);

        // Serif başlık (Georgia: Windows'ta hazır gelen zarif bir yazı tipi)
        using var titleFont = new Font("Georgia", 30f, FontStyle.Bold);
        using var goldFont = new Font("Georgia", 30f, FontStyle.Bold | FontStyle.Italic);
        using var textBrush = new SolidBrush(HeroText);
        y += AppTheme.S(28);
        g.DrawString(L.T("hero.line1"), titleFont, textBrush, x - AppTheme.S(4), y);

        y += titleFont.GetHeight(g) * 1.05f;
        string gold = L.T("hero.gold");
        string rest = " " + L.T("hero.line2");
        if (L.Current.IsRightToLeft)
        {
            // Arapça: kelimeleri ayrı ölçmek yerine satırı bütün olarak altınla çiz.
            g.DrawString(gold + rest, goldFont, goldBrush, x - AppTheme.S(4), y);
        }
        else
        {
            g.DrawString(gold, goldFont, goldBrush, x - AppTheme.S(4), y);
            float goldWidth = g.MeasureString(gold, goldFont).Width;
            g.DrawString(rest, titleFont, textBrush, x - AppTheme.S(4) + goldWidth - AppTheme.S(8), y);
        }

        // Açıklama (kutunun içinde kelime kaydırmalı)
        y += titleFont.GetHeight(g) * 1.25f;
        using var bodyFont = new Font("Segoe UI", 11.5f);
        using var mutedBrush = new SolidBrush(AppTheme.IsDark ? Color.FromArgb(205, 212, 230) : AppTheme.TextMuted);
        var bodyRect = new RectangleF(x, y, textWidth, _primary.Top - y - AppTheme.S(10));
        g.DrawString(L.T("hero.text"), bodyFont, mutedBrush, bodyRect);
    }

    /// <summary>Sağ taraf: yörünge, uçak, altın nokta ve yüzen kartlar.</summary>
    private void PaintIllustration(Graphics g, Rectangle area)
    {
        float radius = Math.Min(area.Height * 0.40f, area.Width * 0.15f);
        var center = new PointF(area.Width * 0.77f, area.Height * 0.52f);

        // Kesik çizgili yörünge
        using (var orbit = new Pen(Color.FromArgb(120, AppTheme.AccentLight), AppTheme.S(1)) { DashStyle = DashStyle.Dash })
            g.DrawEllipse(orbit, center.X - radius, center.Y - radius, radius * 2, radius * 2);

        // Yörüngede dönen altın nokta
        double angle = _tick * 0.02;
        var dot = new PointF(center.X + radius * (float)Math.Cos(angle), center.Y + radius * (float)Math.Sin(angle));
        float dotSize = AppTheme.S(12);
        using (var dotBrush = new SolidBrush(AppTheme.GoldLight))
            g.FillEllipse(dotBrush, dot.X - dotSize / 2, dot.Y - dotSize / 2, dotSize, dotSize);

        // Büyük uçak: beyazdan pembeye geçişli, hafifçe süzülür
        float bob = (float)Math.Sin(_tick * 0.05) * AppTheme.S(6);
        float tilt = -32f + (float)Math.Sin(_tick * 0.03) * 2f;
        var planeCenter = new PointF(center.X, center.Y + bob);
        var planeBounds = new RectangleF(center.X - radius, center.Y - radius, radius * 2, radius * 2);
        using (var planeBrush = new LinearGradientBrush(planeBounds, Color.White, Color.FromArgb(255, 214, 232), 45f))
            AnimatedBanner.DrawPlane(g, planeCenter, tilt, radius * 0.95f, planeBrush);

        // Yüzen kartlar (her biri farklı ritimde)
        float float1 = (float)Math.Sin(_tick * 0.04) * AppTheme.S(4);
        float float2 = (float)Math.Sin(_tick * 0.04 + 2) * AppTheme.S(4);
        float float3 = (float)Math.Sin(_tick * 0.04 + 4) * AppTheme.S(4);

        DrawCard(g, new RectangleF(center.X + radius * 0.25f, center.Y - radius * 1.05f + float1, AppTheme.S(250), AppTheme.S(70)),
            L.T("hero.nextFlight"), _nextFlight, progress: null);
        DrawCard(g, new RectangleF(center.X - radius * 1.35f, center.Y + radius * 0.35f + float2, AppTheme.S(220), AppTheme.S(84)),
            "✔  KVKK", L.T("hero.secure"), progress: 0.7f);
        DrawCard(g, new RectangleF(center.X + radius * 0.55f, center.Y + radius * 0.55f + float3, AppTheme.S(220), AppTheme.S(64)),
            "●", L.T("hero.destinations", _destinations), progress: null);
    }

    /// <summary>Yarı saydam, köşeleri yuvarlak bilgi kartı. progress verilirse altın çubuk çizer.</summary>
    private void DrawCard(Graphics g, RectangleF r, string caption, string value, float? progress)
    {
        using var path = RoundRect(r, AppTheme.S(14));
        using (var fill = new SolidBrush(AppTheme.IsDark ? Color.FromArgb(48, 255, 255, 255) : Color.FromArgb(235, 255, 255, 255)))
            g.FillPath(fill, path);
        using (var border = new Pen(AppTheme.IsDark ? Color.FromArgb(70, 255, 255, 255) : Color.FromArgb(60, AppTheme.Accent)))
            g.DrawPath(border, path);

        float pad = AppTheme.S(14);
        using var captionFont = new Font("Segoe UI", 8.5f);
        using var valueFont = new Font("Segoe UI Semibold", 11f);
        using var captionBrush = new SolidBrush(AppTheme.IsDark ? Color.FromArgb(200, 210, 230) : AppTheme.TextMuted);
        using var valueBrush = new SolidBrush(HeroText);
        g.DrawString(caption, captionFont, captionBrush, r.X + pad, r.Y + pad * 0.6f);
        g.DrawString(value, valueFont, valueBrush, new RectangleF(r.X + pad, r.Y + pad * 1.9f, r.Width - pad * 2, AppTheme.S(26)));

        if (progress is float p)
        {
            float barY = r.Bottom - pad * 1.1f;
            float barWidth = r.Width - pad * 2;
            using var track = new SolidBrush(Color.FromArgb(70, 160, 160, 170));
            using var bar = new SolidBrush(AppTheme.GoldLight);
            g.FillRectangle(track, r.X + pad, barY, barWidth, AppTheme.S(5));
            g.FillRectangle(bar, r.X + pad, barY, barWidth * p, AppTheme.S(5));
        }
    }

    private static GraphicsPath RoundRect(RectangleF r, float radius)
    {
        float d = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _timer.Dispose();
        base.Dispose(disposing);
    }
}
