using AirportApp.Data;
using AirportApp.Data.Repositories;
using AirportApp.Data.Services;
using AirportApp.Entities;
using AirportApp.Entities.Enums;
using AirportApp.Entities.Rules;
using AirportApp.WinForms.Common;
using AirportApp.WinForms.Controls;
using AirportApp.WinForms.Editors;
using AirportApp.WinForms.Forms;
using AirportApp.WinForms.Reports;
using AirportApp.WinForms.Theme;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;

namespace AirportApp.WinForms.Modules;

/// <summary>
/// Bilet satış ekranı: solda uçuş/yolcu seçimi ve fiyat, sağda koltuk haritası.
/// Akış: 1) uçuş seç → 2) yolcu seç → 3) koltuk seç → 4) Bileti Kes.
/// </summary>
public class TicketSaleModule : XtraUserControl
{
    /// <summary>Açılır listedeki bir uçuş seçeneği.</summary>
    public record FlightOption(int Id, string Text, decimal BasePrice, int Capacity);

    /// <summary>Açılır listedeki bir yolcu seçeneği.</summary>
    public record PassengerOption(int Id, string Text);

    private readonly BookingService _booking = new();
    private List<FlightOption> _flights = new();

    private readonly LookUpEdit _flight = new();
    private readonly LookUpEdit _passenger = new();
    private readonly LabelControl _seatInfo = new();
    private readonly LabelControl _price = new();
    private readonly LabelControl _result = new();
    private readonly SeatMapControl _seatMap = new();

    public TicketSaleModule()
    {
        Dock = DockStyle.Fill;
        Padding = AppTheme.P(20, 12, 20, 12);

        var title = new LabelControl { Text = "Bilet Satışı", Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.None, Height = AppTheme.S(52) };
        title.Appearance.Font = new Font("Segoe UI Semibold", 18f);
        title.Appearance.ForeColor = AppTheme.TextPrimary;

        // --- Sol: seçimler (DevExpress LayoutControl) ---
        var left = new LayoutControl { Dock = DockStyle.Left, Width = AppTheme.S(560) };
        left.Root.AddItem("1. Uçuş", _flight);
        left.Root.AddItem("2. Yolcu", _passenger);
        AddWithoutCaption(left, AppTheme.Button("+ Yeni yolcu ekle", (s, e) => AddPassenger()));
        left.Root.AddItem("3. Koltuk", _seatInfo);
        left.Root.AddItem("Fiyat", _price);
        AddWithoutCaption(left, AppTheme.AccentButton("Bileti Kes ve Öde", (s, e) => Book()));
        AddWithoutCaption(left, _result);

        _seatInfo.Text = "Önce uçuş seçin";
        _price.Appearance.Font = new Font("Segoe UI Semibold", 20f);
        _price.Appearance.ForeColor = AppTheme.AccentLight;
        _price.Text = "-";
        _result.AutoSizeMode = LabelAutoSizeMode.Vertical;
        _result.Appearance.ForeColor = AppTheme.AccentLight;

        // --- Sağ: koltuk haritası (kaydırılabilir alan içinde) ---
        var right = new Panel { Dock = DockStyle.Fill, Padding = AppTheme.P(24, 0, 0, 0) };
        var legend = new LabelControl
        {
            Text = "Mor: Business (1-3. sıra)   •   Mavi: Ekonomi   •   ×: Dolu   •   Parlak mor: Seçili",
            Dock = DockStyle.Top,
            AutoSizeMode = LabelAutoSizeMode.None,
            Height = AppTheme.S(32),
        };
        legend.Appearance.ForeColor = AppTheme.TextMuted;
        var scroll = new XtraScrollableControl { Dock = DockStyle.Fill };
        scroll.Controls.Add(_seatMap);
        right.Controls.Add(scroll);
        right.Controls.Add(legend);

        Controls.Add(right);
        Controls.Add(left);
        Controls.Add(title);

        _flight.EditValueChanged += (s, e) => LoadSeatMap();
        _seatMap.SelectedSeatChanged += (s, e) => UpdateSeatAndPrice();
    }

    private static void AddWithoutCaption(LayoutControl layout, Control control)
    {
        var item = layout.Root.AddItem("", control);
        item.TextVisible = false;   // etiket gösterme
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode) return;
        try
        {
            LoadFlights();
            LoadPassengers();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void LoadFlights()
    {
        _flights = new FlightRepository().GetBookable()
            .Select(f => new FlightOption(
                f.Id,
                $"{f.FlightNumber}   {f.DepartureAirport.IataCode} → {f.ArrivalAirport.IataCode}   {f.DepartureTime:dd.MM HH:mm}   ({Money.Format(f.BasePrice)})",
                f.BasePrice,
                f.Capacity))
            .ToList();
        EditorHelper.SetupLookUp(_flight, _flights, nameof(FlightOption.Id), nameof(FlightOption.Text));
    }

    private void LoadPassengers(int? selectId = null)
    {
        var passengers = new Repository<Passenger>().GetAll()
            .OrderBy(p => p.FirstName).ThenBy(p => p.LastName)
            .Select(p => new PassengerOption(p.Id, $"{p.FullName}   ({Masking.PassportFor(p.PassportNumber)})"))
            .ToList();
        EditorHelper.SetupLookUp(_passenger, passengers, nameof(PassengerOption.Id), nameof(PassengerOption.Text));
        if (selectId.HasValue) _passenger.EditValue = selectId.Value;
    }

    /// <summary>Seçilen uçuşun koltuk haritasını doldurur.</summary>
    private void LoadSeatMap()
    {
        _result.Text = "";
        if (SelectedFlight is not FlightOption flight)
        {
            _seatMap.Clear();
            return;
        }
        try
        {
            _seatMap.ShowFlight(flight.Capacity, _booking.GetTakenSeats(flight.Id));
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private FlightOption? SelectedFlight =>
        _flight.EditValue is int id ? _flights.FirstOrDefault(f => f.Id == id) : null;

    /// <summary>Koltuk seçilince sınıfı ve fiyatı gösterir.</summary>
    private void UpdateSeatAndPrice()
    {
        if (SelectedFlight is not FlightOption flight)
        {
            _seatInfo.Text = "Önce uçuş seçin";
            _price.Text = "-";
            return;
        }
        if (_seatMap.SelectedSeat is not string seat)
        {
            _seatInfo.Text = "Sağdaki haritadan bir koltuk seçin";
            _price.Text = "-";
            return;
        }

        SeatClass seatClass = SeatLayout.ClassOf(seat);
        decimal price = FareCalculator.ForSeatClass(flight.BasePrice, seatClass);
        _seatInfo.Text = $"{seat}  •  {EnumText.Of(seatClass)}";
        _price.Text = Money.Format(price);
    }

    private void AddPassenger()
    {
        var passenger = new Passenger();
        using var form = new PassengerEditForm(passenger, isNew: true)
        {
            SaveAction = new Repository<Passenger>().Add
        };
        if (form.ShowDialog(FindForm()) == DialogResult.OK)
            LoadPassengers(selectId: passenger.Id);   // yeni yolcuyu seçili getir
    }

    private void Book()
    {
        if (SelectedFlight is not FlightOption flight) { Warn("Lütfen bir uçuş seçin."); return; }
        if (_passenger.EditValue is not int passengerId) { Warn("Lütfen bir yolcu seçin."); return; }
        if (_seatMap.SelectedSeat is not string seat) { Warn("Lütfen haritadan bir koltuk seçin."); return; }

        try
        {
            // 1) Bilet "Rezerve" olarak kesilir, koltuk tutulur.
            Ticket ticket = _booking.Book(flight.Id, passengerId, seat);
            LoadSeatMap();   // koltuk artık dolu görünsün (bu metot sonuç yazısını da temizler)

            // 2) Ödeme penceresi. Vazgeçilirse bilet rezerve kalır, ödeme sonra Biletler ekranından alınır.
            bool paid = PaymentForm.ShowFor(FindForm(), ticket.Id,
                $"Bilet {ticket.TicketNumber}  •  Koltuk {ticket.SeatNumber}", ticket.Price);
            _result.Text = paid
                ? $"✓ Bilet kesildi ve ödendi: {ticket.TicketNumber}  •  Koltuk {ticket.SeatNumber}  •  {ticket.Price:#,##0} ₺"
                : $"Bilet rezerve edildi (ödeme bekliyor): {ticket.TicketNumber}  •  Koltuk {ticket.SeatNumber}";

            // 3) Ödendiyse e-bileti göstermeyi teklif et.
            if (paid && XtraMessageBox.Show(FindForm(), "Ödeme alındı. E-bilet görüntülensin mi?", "Bilet Satışı",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                ReportViewer.ShowETicket(FindForm(), ticket.Id);
        }
        catch (BusinessRuleException ex)
        {
            Warn(ex.Message);
            LoadSeatMap();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void Warn(string message) =>
        XtraMessageBox.Show(FindForm(), message, "Bilet Satışı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private void ShowError(Exception ex) =>
        XtraMessageBox.Show(FindForm(), ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
}
