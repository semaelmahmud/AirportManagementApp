using AirportApp.Data.Services;
using AirportApp.WinForms.Common;
using AirportApp.WinForms.Reports;
using AirportApp.WinForms.Theme;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;

namespace AirportApp.WinForms.Modules;

/// <summary>
/// Raporlar ekranı: tarih aralığı seç → grafikler (havayoluna göre gelir, günlük satış)
/// + satış raporunu önizle / PDF olarak kaydet.
/// </summary>
public class ReportsModule : XtraUserControl
{
    private readonly ReportService _service = new();
    private readonly DateEdit _from = new();
    private readonly DateEdit _to = new();
    private readonly LabelControl _summary = new() { Dock = DockStyle.Top };
    private readonly ChartControl _revenueChart = new() { Dock = DockStyle.Fill };
    private readonly ChartControl _dailyChart = new() { Dock = DockStyle.Fill };
    private List<SalesRow> _rows = new();

    public ReportsModule()
    {
        Dock = DockStyle.Fill;
        Padding = AppTheme.P(20, 12, 20, 12);

        var title = new LabelControl { Text = "Raporlar", Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.None, Height = AppTheme.S(52) };
        title.Appearance.Font = new Font("Segoe UI Semibold", 18f);
        title.Appearance.ForeColor = AppTheme.TextPrimary;

        EditorHelper.SetupDate(_from, withTime: false);
        EditorHelper.SetupDate(_to, withTime: false);
        _from.DateTime = DateTime.Today.AddDays(-30);
        _to.DateTime = DateTime.Today;
        _from.Width = _to.Width = AppTheme.S(160);

        var filterRow = new FlowLayoutPanel { Dock = DockStyle.Top, Height = AppTheme.S(48), WrapContents = false };
        foreach (var control in new Control[]
        {
            new LabelControl { Text = "Başlangıç:", Padding = AppTheme.P(0, 8, 4, 0) }, _from,
            new LabelControl { Text = "Bitiş:", Padding = AppTheme.P(12, 8, 4, 0) }, _to,
            AppTheme.Button("Uygula", (s, e) => LoadData()),
            AppTheme.AccentButton("Satış Raporu", (s, e) => PreviewSalesReport()),
            AppTheme.Button("PDF Kaydet", (s, e) => SaveSalesReportPdf()),
        })
        {
            control.Margin = AppTheme.P(0, 0, 8, 0);
            filterRow.Controls.Add(control);
        }

        _summary.Appearance.Font = new Font("Segoe UI", 11f);
        _summary.Appearance.ForeColor = AppTheme.AccentLight;
        _summary.Padding = AppTheme.P(0, 10, 0, 10);
        _summary.AutoSizeMode = LabelAutoSizeMode.Vertical;

        // İki grafik yan yana
        var charts = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        charts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        charts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        charts.Controls.Add(_revenueChart, 0, 0);
        charts.Controls.Add(_dailyChart, 1, 0);

        Controls.Add(charts);
        Controls.Add(_summary);
        Controls.Add(filterRow);
        Controls.Add(title);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!DesignMode) LoadData();
    }

    private void LoadData()
    {
        try
        {
            _rows = _service.GetSales(_from.DateTime, _to.DateTime);
            decimal total = _rows.Sum(r => r.Price);
            _summary.Text = $"{_rows.Count:N0} bilet satıldı   •   Toplam gelir: {total:#,##0} ₺   •   " +
                            $"Ortalama bilet: {(_rows.Count > 0 ? total / _rows.Count : 0):#,##0} ₺";

            ShowChart(_revenueChart, "Havayoluna Göre Gelir (₺)", ViewType.Bar,
                ReportService.RevenueByAirline(_rows), nameof(AirlineRevenue.Airline), nameof(AirlineRevenue.Revenue));
            ShowChart(_dailyChart, "Günlük Bilet Satışı", ViewType.Spline,
                ReportService.SalesByDay(_rows), nameof(DailySales.Day), nameof(DailySales.TicketCount));
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(FindForm(), ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>DevExpress ChartControl'e tek serilik grafik çizer.</summary>
    private static void ShowChart(ChartControl chart, string title, ViewType type, object data,
        string argumentField, string valueField)
    {
        chart.Series.Clear();
        chart.Titles.Clear();
        chart.Titles.Add(new ChartTitle { Text = title });
        chart.Legend.Visibility = DefaultBoolean.False;

        var series = new Series(title, type)
        {
            DataSource = data,
            ArgumentDataMember = argumentField,
        };
        series.ValueDataMembers.AddRange(valueField);
        series.View.Color = AppTheme.Accent;   // mor
        chart.Series.Add(series);
    }

    private SalesReport CreateReport() =>
        new(_rows, _from.DateTime, _to.DateTime, Session.CurrentUser?.FullName);

    private void PreviewSalesReport()
    {
        if (_rows.Count == 0) { NoData(); return; }
        using var report = CreateReport();
        ReportViewer.Preview(report);
    }

    private void SaveSalesReportPdf()
    {
        if (_rows.Count == 0) { NoData(); return; }
        using var report = CreateReport();
        ReportViewer.SavePdf(FindForm(), report, $"Satis_Raporu_{_from.DateTime:yyyyMMdd}_{_to.DateTime:yyyyMMdd}");
    }

    private void NoData() =>
        XtraMessageBox.Show(FindForm(), "Seçilen tarih aralığında satış yok.", "Rapor",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
}
