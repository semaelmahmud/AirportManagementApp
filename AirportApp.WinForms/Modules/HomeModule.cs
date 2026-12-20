using AirportApp.Data.Repositories;
using AirportApp.Data.Services;
using AirportApp.WinForms.Common;
using AirportApp.WinForms.Theme;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace AirportApp.WinForms.Modules;

/// <summary>Ana sayfa: özet kutucuklar + yaklaşan uçuşlar tablosu.</summary>
public class HomeModule : XtraUserControl
{
    private readonly FlowLayoutPanel _tiles;
    private readonly GridControl _grid;
    private readonly GridView _view;

    public HomeModule()
    {
        Dock = DockStyle.Fill;
        Padding = AppTheme.P(20, 12, 20, 12);

        var title = new LabelControl { Text = "Genel Bakış", Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.None, Height = AppTheme.S(52) };
        title.Appearance.Font = new Font("Segoe UI Semibold", 18f);
        title.Appearance.ForeColor = AppTheme.TextLight;

        _tiles = new FlowLayoutPanel { Dock = DockStyle.Top, Height = AppTheme.S(130), WrapContents = false };

        var gridTitle = new LabelControl { Text = "Yaklaşan Uçuşlar", Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.None, Height = AppTheme.S(40) };
        gridTitle.Appearance.Font = new Font("Segoe UI Semibold", 13f);
        gridTitle.Appearance.ForeColor = AppTheme.TextLight;

        _grid = new GridControl { Dock = DockStyle.Fill };
        _view = new GridView(_grid);
        _grid.MainView = _view;
        GridHelper.Configure(_view);
        _view.OptionsView.ShowGroupPanel = false;
        _view.OptionsFind.AlwaysVisible = false;
        _view.Columns.AddVisible("FlightNumber", "Uçuş");
        _view.Columns.AddVisible("Airline.Name", "Havayolu");                 // ilişkili tablodan alan
        _view.Columns.AddVisible("DepartureAirport.IataCode", "Nereden");
        _view.Columns.AddVisible("ArrivalAirport.IataCode", "Nereye");
        _view.Columns.AddVisible("DepartureTime", "Kalkış");
        _view.Columns.AddVisible("Gate", "Kapı");
        _view.Columns.AddVisible("Status", "Durum");

        // Dock sırası: Fill önce, Top olanlar tersten (en üstteki en son).
        Controls.Add(_grid);
        Controls.Add(gridTitle);
        Controls.Add(_tiles);
        Controls.Add(title);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode) return;
        try
        {
            var stats = DashboardService.GetStats();
            _tiles.Controls.Add(CreateTile("Bugünkü Uçuşlar", stats.TodayFlights));
            _tiles.Controls.Add(CreateTile("Bugün Uçacak Yolcu", stats.TodayPassengers));
            _tiles.Controls.Add(CreateTile("Rötarlı Uçuş", stats.DelayedFlights));
            _tiles.Controls.Add(CreateTile("Kayıtlı Yolcu", stats.TotalPassengers));
            _grid.DataSource = new FlightRepository().GetUpcoming(25);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(FindForm(), ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>Lacivert zeminli, mor büyük sayılı özet kutucuğu.</summary>
    private static Control CreateTile(string caption, int value)
    {
        var tile = new Panel
        {
            Size = AppTheme.S(240, 110),
            Margin = AppTheme.P(0, 0, 16, 0),
            BackColor = AppTheme.NavyLight,
            Padding = AppTheme.P(16, 12, 16, 12),
        };
        var number = new Label
        {
            Text = value.ToString("N0"),
            Dock = DockStyle.Top,
            Height = AppTheme.S(52),
            ForeColor = AppTheme.AccentLight,
            Font = new Font("Segoe UI Semibold", 26f),
        };
        var text = new Label
        {
            Text = caption,
            Dock = DockStyle.Top,
            Height = AppTheme.S(28),
            ForeColor = AppTheme.TextMuted,
            Font = new Font("Segoe UI", 10.5f),
        };
        // Top dock: sonra eklenen üstte durur, bu yüzden önce alt satır eklenir.
        tile.Controls.Add(text);
        tile.Controls.Add(number);
        return tile;
    }
}
