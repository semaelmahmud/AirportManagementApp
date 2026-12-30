using AirportApp.Data.Services;
using AirportApp.WinForms.Theme;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;


namespace AirportApp.WinForms.Reports;

/// <summary>
/// Satış raporu: biletler havayoluna göre gruplanır; her grubun ve raporun sonunda
/// bilet sayısı ve toplam tutar gösterilir (DevExpress gruplama + özet fonksiyonları).
/// </summary>
public class SalesReport : XtraReport
{
    private const float ContentWidth = 1650;

    // Sütunlar: (başlık, veri alanı, x, genişlik, hizalama)
    private static readonly (string Caption, string Field, float X, float W, TextAlignment Align)[] Columns =
    {
        ("Bilet No", nameof(SalesRow.TicketNumber), 0, 300, TextAlignment.MiddleLeft),
        ("Yolcu", nameof(SalesRow.Passenger), 300, 380, TextAlignment.MiddleLeft),
        ("Uçuş", nameof(SalesRow.FlightNumber), 680, 180, TextAlignment.MiddleLeft),
        ("Güzergâh", nameof(SalesRow.Route), 860, 220, TextAlignment.MiddleLeft),
        ("Sınıf", nameof(SalesRow.SeatClass), 1080, 170, TextAlignment.MiddleLeft),
        ("Satış", nameof(SalesRow.PurchasedAt), 1250, 180, TextAlignment.MiddleLeft),
        ("Tutar", nameof(SalesRow.Price), 1430, 220, TextAlignment.MiddleRight),
    };

    public SalesReport(List<SalesRow> rows, DateTime from, DateTime to, string? preparedBy)
    {
        ReportUnit = ReportUnit.TenthsOfAMillimeter;
        // Sayfa: A4, 15 mm kenar boşluğu → kullanılabilir genişlik 180 mm (içerik 165 mm, sayfaya sığar)
        PaperKind = DevExpress.Drawing.Printing.DXPaperKind.A4;
        Margins = new DevExpress.Drawing.DXMargins(150, 150, 150, 150);
        DisplayName = $"Satış Raporu {from:dd.MM.yyyy}-{to:dd.MM.yyyy}";
        DataSource = rows;   // rapor bu listeyi satır satır basar

        // Rapor başlığı (sadece ilk sayfa)
        var reportHeader = new ReportHeaderBand();
        Bands.Add(reportHeader);
        reportHeader.HeightF = 260;
        ReportHelper.Header(reportHeader, "SATIŞ RAPORU",
            $"{from:dd.MM.yyyy} – {to:dd.MM.yyyy}   •   Hazırlayan: {preparedBy ?? "-"}   •   {DateTime.Now:dd.MM.yyyy HH:mm}", ContentWidth);

        // Sütun başlıkları (her sayfada)
        var pageHeader = new PageHeaderBand();
        Bands.Add(pageHeader);
        pageHeader.HeightF = 60;
        foreach (var c in Columns)
            ReportHelper.Label(pageHeader, c.Caption, c.X, 0, c.W, 55, 8.5f, bold: true, AppTheme.Navy, Color.FromArgb(232, 228, 250), c.Align);

        // Grup başlığı: havayolu adı
        var groupHeader = new GroupHeaderBand();
        Bands.Add(groupHeader);
        groupHeader.HeightF = 70;
        groupHeader.GroupFields.Add(new GroupField(nameof(SalesRow.Airline)));
        Bind(ReportHelper.Label(groupHeader, "", 0, 10, ContentWidth, 55, 11, bold: true, AppTheme.Accent), "[Airline]");

        // Detay: her bilet bir satır
        var detail = new DetailBand();
        Bands.Add(detail);
        detail.HeightF = 50;
        foreach (var c in Columns)
        {
            var cell = ReportHelper.Label(detail, "", c.X, 0, c.W, 48, 8.5f, alignment: c.Align);
            Bind(cell, $"[{c.Field}]");
            if (c.Field == nameof(SalesRow.Price)) cell.TextFormatString = "{0:#,##0.00} ₺";
            if (c.Field == nameof(SalesRow.PurchasedAt)) cell.TextFormatString = "{0:dd.MM.yyyy}";
        }

        // Grup sonu: o havayolunun toplamı
        var groupFooter = new GroupFooterBand();
        Bands.Add(groupFooter);
        groupFooter.HeightF = 70;
        var groupCount = ReportHelper.Label(groupFooter, "", 0, 5, 1000, 55, 9, bold: true, foreColor: Color.DimGray);
        AddSummary(groupCount, "sumCount([TicketNumber])", SummaryRunning.Group, "{0} bilet");
        var groupSum = ReportHelper.Label(groupFooter, "", 1100, 5, 550, 55, 10, bold: true, alignment: TextAlignment.MiddleRight);
        AddSummary(groupSum, "sumSum([Price])", SummaryRunning.Group, "Toplam: {0:#,##0.00} ₺");

        // Rapor sonu: genel toplam
        var reportFooter = new ReportFooterBand();
        Bands.Add(reportFooter);
        reportFooter.HeightF = 120;
        ReportHelper.Label(reportFooter, "", 0, 10, ContentWidth, 6, backColor: AppTheme.Accent);
        var totalCount = ReportHelper.Label(reportFooter, "", 0, 30, 1000, 70, 11, bold: true, AppTheme.Navy);
        AddSummary(totalCount, "sumCount([TicketNumber])", SummaryRunning.Report, "GENEL: {0} bilet");
        var totalSum = ReportHelper.Label(reportFooter, "", 900, 30, 750, 70, 13, bold: true, AppTheme.Navy, alignment: TextAlignment.MiddleRight);
        AddSummary(totalSum, "sumSum([Price])", SummaryRunning.Report, "{0:#,##0.00} ₺");

        // Sayfa altı: sayfa numarası
        var pageFooter = new PageFooterBand();
        Bands.Add(pageFooter);
        pageFooter.HeightF = 60;
        var pageInfo = new XRPageInfo
        {
            TextFormatString = "Sayfa {0} / {1}",
            TextAlignment = TextAlignment.MiddleRight,
        };
        pageFooter.Controls.Add(pageInfo);
        pageInfo.BoundsF = new RectangleF(1250, 10, 400, 45);
        // Not: bantlar oluşturulur oluşturulmaz rapora eklenir; böylece tüm ölçüler
        // milimetrenin onda biri olarak okunur (aksi hâlde 2,54 kat büyüyordu).
    }

    /// <summary>Etiketi bir veri alanına bağlar: rapor her satırda alanın değerini yazar.</summary>
    private static void Bind(XRLabel label, string expression) =>
        label.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", expression));

    /// <summary>Etikete özet (toplam/sayı) bağlar. running: grup veya rapor geneli.</summary>
    private static void AddSummary(XRLabel label, string expression, SummaryRunning running, string format)
    {
        label.Summary = new XRSummary { Running = running };
        label.TextFormatString = format;
        Bind(label, expression);
    }
}
