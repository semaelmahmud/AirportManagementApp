using AirportApp.Data.Repositories;
using AirportApp.Data.Services;
using AirportApp.Entities;
using AirportApp.WinForms.Common;
using AirportApp.WinForms.Controls;
using AirportApp.WinForms.Localization;
using AirportApp.WinForms.Theme;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace AirportApp.WinForms.Modules;

/// <summary>
/// Ana sayfa: hareketli vitrin (HeroBanner), kayan kalkış bandı, sayarak artan özet kutucukları
/// ve yaklaşan uçuşlar tablosu. Vitrindeki düğmeler ilgili ekranlara götürür.
/// </summary>
public class HomeModule : XtraUserControl
{
    private readonly Action<string> _navigate;
    private readonly XtraScrollableControl _scroll = new() { Dock = DockStyle.Fill };
    private readonly Panel _stack = new() { Location = Point.Empty };   // tüm içerik; kaydırılabilir alanın içinde
    private readonly FlowLayoutPanel _tiles;
    private readonly DeparturesTicker _ticker = new() { Dock = DockStyle.Top };
    private readonly GridControl _grid;
    private readonly GridView _view;

    // Sayarak artan sayılar: (etiket, hedef değer).
    private readonly List<(Label Label, int Target)> _counters = new();
    private readonly System.Windows.Forms.Timer _countTimer = new() { Interval = 30 };
    private int _countStep;
    private const int CountSteps = 30;   // ≈ 0,9 saniye

    public HomeModule(Action<string> navigate)
    {
        _navigate = navigate;
        Dock = DockStyle.Fill;

        _tiles = new FlowLayoutPanel { Dock = DockStyle.Top, Height = AppTheme.S(140), WrapContents = false, Padding = AppTheme.P(24, 16, 24, 0) };

        _grid = new GridControl { Dock = DockStyle.Top, Height = AppTheme.S(460) };
        _view = new GridView(_grid);
        _grid.MainView = _view;
        GridHelper.Configure(_view);
        _view.OptionsView.ShowGroupPanel = false;
        _view.OptionsFind.AlwaysVisible = false;
        _view.Columns.AddVisible("FlightNumber", L.T("col.flight"));
        _view.Columns.AddVisible("Airline.Name", L.T("col.airline"));
        _view.Columns.AddVisible("DepartureAirport.City", L.T("col.from"));
        _view.Columns.AddVisible("ArrivalAirport.City", L.T("col.to"));
        _view.Columns.AddVisible("DepartureTime", L.T("col.departure"));
        _view.Columns.AddVisible("Gate", L.T("col.gate"));
        GridHelper.MarkAsMoney(_view.Columns.AddVisible("BasePrice", L.T("col.price")));
        _view.Columns.AddVisible("Status", L.T("col.status"));

        _countTimer.Tick += (s, e) => AnimateCounters();
        _scroll.Controls.Add(_stack);
        Controls.Add(_scroll);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode) return;
        try
        {
            var stats = DashboardService.GetStats();
            var upcoming = new FlightRepository().GetUpcoming(25);
            int destinations = new Repository<Airport>().GetAll().Count;
            Flight? next = upcoming.FirstOrDefault();
            string nextText = next is null ? "-"
                : $"{next.FlightNumber} · {next.ArrivalAirport.City}  {next.DepartureTime:HH:mm}";

            var hero = new HeroBanner(() => _navigate("ticketSale"), () => _navigate("checkin"), nextText, destinations)
            {
                Dock = DockStyle.Top,
                Height = AppTheme.S(380),
            };

            _tiles.Controls.Add(CreateTile(L.T("tile.todayFlights"), stats.TodayFlights));
            _tiles.Controls.Add(CreateTile(L.T("tile.todayPassengers"), stats.TodayPassengers));
            _tiles.Controls.Add(CreateTile(L.T("tile.delayed"), stats.DelayedFlights));
            _tiles.Controls.Add(CreateTile(L.T("tile.passengers"), stats.TotalPassengers));

            _ticker.SetItems(upcoming.Take(12).Select(f =>
                $"{f.FlightNumber}  {f.DepartureAirport.City.ToUpper()} → {f.ArrivalAirport.City.ToUpper()}  " +
                $"{f.DepartureTime:HH:mm}  {L.T("ticker.gate")} {f.Gate ?? "-"}  {EnumText.Of(f.Status).ToUpper()}"));
            _grid.DataSource = upcoming;

            var gridTitle = new LabelControl
            {
                Text = L.T("home.upcoming"),
                Dock = DockStyle.Top,
                AutoSizeMode = LabelAutoSizeMode.None,
                Height = AppTheme.S(56),
                Padding = AppTheme.P(24, 18, 0, 0),
            };
            gridTitle.Appearance.Font = new Font("Georgia", 15f, FontStyle.Bold);
            gridTitle.Appearance.ForeColor = AppTheme.TextPrimary;

            // Yukarıdan aşağı sıralama: Top dock'ta son eklenen en üstte durur, bu yüzden tersten eklenir.
            var gridHolder = new Panel { Dock = DockStyle.Top, Height = _grid.Height + AppTheme.S(24), Padding = AppTheme.P(24, 0, 24, 24) };
            gridHolder.Controls.Add(_grid);
            _stack.Controls.Add(gridHolder);
            _stack.Controls.Add(gridTitle);
            _stack.Controls.Add(_tiles);
            _stack.Controls.Add(_ticker);
            _stack.Controls.Add(hero);
            // Yükseklik = parçaların toplamı; içerik pencereden uzunsa kaydırma çubuğu çıkar.
            _stack.Height = _stack.Controls.Cast<Control>().Sum(c => c.Height);
            _stack.Width = _scroll.ClientSize.Width;

            _countTimer.Start();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(FindForm(), ex.Message, L.T("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        // İçerik genişliği pencereye uysun; yükseklik içeriğe göre (kaydırma çubuğu gerekirse çıkar).
        _stack.Width = Math.Max(0, _scroll.ClientSize.Width);
    }

    /// <summary>Sayaç animasyonu: başta hızlı, sona doğru yavaşlayan ("ease-out") artış.</summary>
    private void AnimateCounters()
    {
        _countStep++;
        double t = Math.Min(1.0, _countStep / (double)CountSteps);
        double eased = 1 - Math.Pow(1 - t, 3);
        foreach (var (label, target) in _counters)
            label.Text = ((int)Math.Round(target * eased)).ToString("N0");
        if (t >= 1.0) _countTimer.Stop();
    }

    /// <summary>Özet kutucuğu: tema zemininde, altın renkli büyük sayı, solda altın çizgi.</summary>
    private Control CreateTile(string caption, int value)
    {
        var tile = new Panel
        {
            Size = AppTheme.S(260, 112),
            Margin = AppTheme.P(0, 0, 16, 0),
            BackColor = AppTheme.Surface,
            Padding = AppTheme.P(20, 12, 16, 12),
        };
        var accentBar = new Panel { Dock = DockStyle.Left, Width = AppTheme.S(4), BackColor = AppTheme.Gold };
        var number = new Label
        {
            Text = "0",   // animasyon 0'dan başlar
            Dock = DockStyle.Top,
            Height = AppTheme.S(52),
            ForeColor = AppTheme.GoldText,
            Font = new Font("Georgia", 24f, FontStyle.Bold),
        };
        var text = new Label
        {
            Text = caption,
            Dock = DockStyle.Top,
            Height = AppTheme.S(28),
            ForeColor = AppTheme.TextMuted,
            Font = new Font("Segoe UI", 10.5f),
        };
        tile.Controls.Add(text);
        tile.Controls.Add(number);
        tile.Controls.Add(accentBar);
        _counters.Add((number, value));
        return tile;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _countTimer.Dispose();
        base.Dispose(disposing);
    }
}
