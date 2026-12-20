using System.Drawing.Drawing2D;
using AirportApp.Entities;
using AirportApp.WinForms.Common;
using AirportApp.WinForms.Theme;

namespace AirportApp.WinForms.Controls;

/// <summary>
/// Üst çubuktaki kullanıcı rozeti: baş harfler (mor→altın daire) + ad + rol (altın renkli).
/// </summary>
public class UserChip : Control
{
    private readonly string _initials;
    private readonly string _name;
    private readonly string _role;

    public UserChip(AppUser user)
    {
        _name = user.FullName;
        _role = EnumText.Of(user.Role);
        // Baş harfler: "Sema Elmahmud" → "SE"
        _initials = string.Concat(user.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Take(2).Select(word => char.ToUpper(word[0])));
        DoubleBuffered = true;
        Size = AppTheme.S(270, 52);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(AppTheme.Navy);

        // Rozetin çerçevesi (hap şeklinde)
        var bounds = new RectangleF(1, 1, Width - 2, Height - 2);
        using (var pill = new GraphicsPath())
        {
            float d = bounds.Height;
            pill.AddArc(bounds.X, bounds.Y, d, d, 90, 180);
            pill.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 180);
            pill.CloseFigure();
            using var border = new Pen(Color.FromArgb(90, AppTheme.AccentLight));
            g.DrawPath(border, pill);
        }

        // Baş harf dairesi: mordan altına geçiş
        float circle = Height - AppTheme.S(12);
        var circleRect = new RectangleF(AppTheme.S(6), AppTheme.S(6), circle, circle);
        using (var gradient = new LinearGradientBrush(circleRect, AppTheme.Accent, AppTheme.Gold, 45f))
            g.FillEllipse(gradient, circleRect);
        using var initialsFont = new Font("Segoe UI Semibold", 10f);
        TextRenderer.DrawText(g, _initials, initialsFont, Rectangle.Round(circleRect), Color.White,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

        // Ad ve rol
        int textLeft = (int)circleRect.Right + AppTheme.S(10);
        using var nameFont = new Font("Segoe UI Semibold", 10f);
        using var roleFont = new Font("Segoe UI", 8.5f);
        TextRenderer.DrawText(g, _name, nameFont, new Point(textLeft, AppTheme.S(7)), Color.White);
        TextRenderer.DrawText(g, _role, roleFont, new Point(textLeft, AppTheme.S(27)), AppTheme.GoldLight);
    }
}
