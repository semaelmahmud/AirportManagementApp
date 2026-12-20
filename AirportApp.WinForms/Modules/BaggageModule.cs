using AirportApp.Data.Repositories;
using AirportApp.Data.Services;
using AirportApp.Data;
using AirportApp.Entities.Enums;
using AirportApp.Entities;
using AirportApp.WinForms.Common;
using AirportApp.WinForms.Localization;
using AirportApp.WinForms.Theme;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid;

namespace AirportApp.WinForms.Modules;

/// <summary>Bagaj takip ekranı: tüm bagajlar, durumu ilerletme ve kayıp bildirimi.</summary>
public class BaggageModule : XtraUserControl
{
    private readonly BaggageRepository _repository = new();
    private readonly BaggageService _service = new();
    private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
    private readonly GridView _view;
    private readonly LabelControl _countLabel = new() { Dock = DockStyle.Bottom };

    public BaggageModule()
    {
        Dock = DockStyle.Fill;
        Padding = AppTheme.P(20, 12, 20, 12);

        _view = new GridView(_grid);
        _grid.MainView = _view;
        GridHelper.Configure(_view);
        _view.OptionsFind.FindNullPrompt = "Etiket no, yolcu veya uçuş ara...";
        _view.Columns.AddVisible(nameof(Baggage.TagNumber), L.T("col.tag"));
        _view.Columns.AddVisible("Ticket.Passenger.FullName", L.T("col.passenger"));
        _view.Columns.AddVisible("Ticket.Flight.FlightNumber", L.T("col.flight"));
        _view.Columns.AddVisible("Ticket.Flight.DepartureAirport.IataCode", L.T("col.from"));
        _view.Columns.AddVisible("Ticket.Flight.ArrivalAirport.IataCode", L.T("col.to"));
        _view.Columns.AddVisible("Ticket.Flight.DepartureTime", L.T("col.departure"));
        var weight = _view.Columns.AddVisible(nameof(Baggage.WeightKg), L.T("col.weight"));
        weight.DisplayFormat.FormatType = FormatType.Numeric;
        weight.DisplayFormat.FormatString = "0.0 kg";
        _view.Columns.AddVisible(nameof(Baggage.Status), L.T("col.status"));
        _view.RowCellStyle += (s, e) =>
        {
            if (e.Column.FieldName == nameof(Baggage.Status) && e.CellValue is BaggageStatus.Lost)
                e.Appearance.ForeColor = AppTheme.Danger;   // kayıp bagaj kırmızı
        };

        var header = new Panel { Dock = DockStyle.Top, Height = AppTheme.S(64) };
        var title = new LabelControl { Text = "Bagaj Takip", Dock = DockStyle.Left, AutoSizeMode = LabelAutoSizeMode.Horizontal };
        title.Appearance.Font = new Font("Segoe UI Semibold", 18f);
        title.Appearance.ForeColor = AppTheme.TextPrimary;
        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            WrapContents = false,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = AppTheme.P(0, 12, 0, 0),
        };
        buttons.Controls.Add(AppTheme.AccentButton("Sonraki Aşama", (s, e) => Change(_service.Advance)));
        buttons.Controls.Add(AppTheme.Button("Kayıp Bildir", (s, e) => Change(_service.MarkLost)));
        buttons.Controls.Add(AppTheme.Button("Yenile", (s, e) => RefreshData()));
        header.Controls.Add(title);
        header.Controls.Add(buttons);

        _countLabel.Appearance.ForeColor = AppTheme.TextMuted;
        _countLabel.Padding = AppTheme.P(2, 8, 0, 0);

        Controls.Add(_grid);
        Controls.Add(header);
        Controls.Add(_countLabel);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!DesignMode) RefreshData();
    }

    private void RefreshData()
    {
        try
        {
            var items = _repository.GetAll();
            _grid.DataSource = items;
            int lost = items.Count(b => b.Status == BaggageStatus.Lost);
            _countLabel.Text = $"{items.Count} bagaj   •   {lost} kayıp";
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(FindForm(), ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void Change(Action<int> action)
    {
        if (_view.GetFocusedRow() is not Baggage baggage) return;
        try
        {
            action(baggage.Id);
            int row = _view.FocusedRowHandle;
            RefreshData();
            _view.FocusedRowHandle = row;
        }
        catch (BusinessRuleException ex)
        {
            XtraMessageBox.Show(FindForm(), ex.Message, "Bagaj", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
