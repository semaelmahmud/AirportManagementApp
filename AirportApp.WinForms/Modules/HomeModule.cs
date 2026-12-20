using AirportApp.Data.Repositories;
using AirportApp.Data.Services;
using AirportApp.WinForms.Common;
using AirportApp.WinForms.Controls;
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
    private readonly DeparturesTicker _ticker = new() { Dock = DockStyle.Top };

    // Sayarak artan sayılar: (etiket, hedef değer). Zamanlayıcı her adımda biraz yaklaştırır.
    private readonly List<(Label Label, int Target)> _counters = new();
    private readonly System.Windows.Forms.Timer _countTimer = new() { Interval = 30 };
    private int _countStep;
    private const int CountSteps = 30;   // ≈ 0,9 saniye

    public HomeModule()
    {
        Dock = DockStyle.Fill;
        Padding = AppTheme.P(20, 12, 20, 12);

        // Hareketli karşılama alanı
        string name = Session.CurrentUser?.FullName ?? "";
        var hero = new AnimatedBanner($"Hoş geldin, {name}", $"{DateTime.Today:dd MMMM yyyy, dddd}  •  Genel Bakış")
        {
            Dock = DockStyle.Top,
            Height = AppTheme.S(140),
        };
        var spacer = new Panel { Dock = DockStyle.Top, Height = AppTheme.S(14) };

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
        Controls.Add(spacer);
        Controls.Add(_ticker);
        Controls.Add(hero);

        _countTimer.Tick += (s, e) => AnimateCounters();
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
            var upcoming = new FlightRepository().GetUpcoming(25);
            _grid.DataSource = upcoming;

            // Kayan bant: ilk 12 kalkış, tabela biçiminde
            _ticker.SetItems(upcoming.Take(12).Select(f =>
                $"{f.FlightNumber}  {f.DepartureAirport.City.ToUpper()} → {f.ArrivalAirport.City.ToUpper()}  " +
                $"{f.DepartureTime:HH:mm}  KAPI {f.Gate ?? "-"}  {EnumText.Of(f.Status).ToUpper()}"));

            _countTimer.Start();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(FindForm(), ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// Sayaç animasyonu: her adımda değer = hedef × ilerleme. İlerleme "ease-out" eğrisiyle
    /// hesaplanır (başta hızlı, sona doğru yavaş), böylece sayı yumuşakça durur.
    /// </summary>
    private void AnimateCounters()
    {
        _countStep++;
        double t = Math.Min(1.0, _countStep / (double)CountSteps);
        double eased = 1 - Math.Pow(1 - t, 3);
        foreach (var (label, target) in _counters)
            label.Text = ((int)Math.Round(target * eased)).ToString("N0");
        if (t >= 1.0) _countTimer.Stop();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _countTimer.Dispose();
        base.Dispose(disposing);
    }

    /// <summary>Lacivert zeminli, mor büyük sayılı özet kutucuğu.</summary>
    private Control CreateTile(string caption, int value)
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
            Text = "0",   // animasyon 0'dan başlar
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
        _counters.Add((number, value));
        return tile;
    }
}
