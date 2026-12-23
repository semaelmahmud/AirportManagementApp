using AirportApp.WinForms.Theme;
using DevExpress.Drawing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;

namespace AirportApp.WinForms.Reports;

/// <summary>
/// Raporlarda etiket oluşturmayı kısaltan yardımcı.
/// Ölçü birimi: milimetrenin onda biri (10 = 1 mm).
/// </summary>
public static class ReportHelper
{
    public const string FontName = "Segoe UI";

    /// <summary>Banda bir yazı etiketi ekler ve onu döndürür.</summary>
    public static XRLabel Label(Band band, string text, float x, float y, float width, float height,
        float fontSize = 10f, bool bold = false, Color? foreColor = null, Color? backColor = null,
        TextAlignment alignment = TextAlignment.MiddleLeft)
    {
        var label = new XRLabel
        {
            Text = text,
            Font = new DXFont(FontName, fontSize, bold ? DXFontStyle.Bold : DXFontStyle.Regular),
            ForeColor = foreColor ?? Color.FromArgb(30, 30, 40),
            BackColor = backColor ?? Color.Transparent,
            TextAlignment = alignment,
            Padding = new PaddingInfo(8, 8, 0, 0),
            Multiline = true,
        };
        // Önce banda eklenir, SONRA konum verilir: banda eklenmeden verilen ölçüler
        // varsayılan birimde (inçin yüzde biri) sayılıp 2,54 kat büyüyordu.
        band.Controls.Add(label);
        label.BoundsF = new RectangleF(x, y, width, height);
        return label;
    }

    /// <summary>Lacivert başlık şeridi + altında mor çizgi.</summary>
    public static void Header(Band band, string title, string subtitle, float width)
    {
        Label(band, "✈  AIRPORT MANAGEMENT", 0, 0, width, 90, 18, bold: true, Color.White, AppTheme.Navy);
        Label(band, title, 0, 90, width, 60, 12, bold: true, Color.White, AppTheme.Navy);
        Label(band, subtitle, 0, 150, width, 50, 9, foreColor: Color.FromArgb(200, 210, 230), backColor: AppTheme.Navy);
        Label(band, "", 0, 200, width, 8, backColor: AppTheme.Accent);
    }
}
