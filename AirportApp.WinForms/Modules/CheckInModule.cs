using AirportApp.Data.Repositories;
using AirportApp.Data.Services;
using AirportApp.Data;
using AirportApp.Entities.Enums;
using AirportApp.Entities.Rules;
using AirportApp.Entities;
using AirportApp.WinForms.Common;
using AirportApp.WinForms.Forms;
using AirportApp.WinForms.Localization;
using AirportApp.WinForms.Theme;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid;

namespace AirportApp.WinForms.Modules;

/// <summary>
/// Check-in masası: bilet/pasaport ile yolcuyu bul → check-in yap → bagaj kabul et.
/// </summary>
public class CheckInModule : XtraUserControl
{
    private readonly BaggageService _baggageService = new();
    private readonly BookingService _booking = new();
    private readonly BaggageRepository _baggageRepository = new();

    private readonly TextEdit _search = new();
    private readonly LabelControl _info = new();
    private readonly SimpleButton _payButton;
    private readonly SimpleButton _checkInButton;
    private readonly SpinEdit _weight = new();
    private readonly LabelControl _fee = new();
    private readonly SimpleButton _addBagButton;
    private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
    private readonly GridView _view;

    private Ticket? _ticket;   // ekranda gösterilen bilet

    public CheckInModule()
    {
        Dock = DockStyle.Fill;
        Padding = AppTheme.P(20, 12, 20, 12);

        var title = Title("Check-in ve Bagaj", 18f, 52);

        // 1) Arama satırı
        _search.Properties.NullValuePrompt = "Bilet no (13 hane) veya pasaport no";
        _search.Width = AppTheme.S(420);
        _search.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) Search(); };   // Enter ile ara
        var searchRow = Row(_search, AppTheme.AccentButton("Bul", (s, e) => Search()));

        // 2) Bilet bilgisi (HTML biçimli etiket)
        _info.AllowHtmlString = true;
        _info.AutoSizeMode = LabelAutoSizeMode.Vertical;
        _info.Dock = DockStyle.Top;
        _info.Padding = AppTheme.P(0, 14, 0, 10);
        _info.Appearance.Font = new Font("Segoe UI", 11f);
        _info.Text = "Yolcuyu bulmak için bilet veya pasaport numarasını yazıp Enter'a basın.";

        _payButton = AppTheme.Button("Ödeme Al", (s, e) => TakePayment());
        _checkInButton = AppTheme.AccentButton("Check-in Yap", (s, e) => RunTicketAction(_booking.CheckIn));
        var actionRow = Row(_checkInButton, _payButton);

        // 3) Bagaj kabul satırı
        var baggageTitle = Title("Bagajlar", 13f, 44);
        _weight.Properties.IsFloatValue = true;
        _weight.Properties.MinValue = 0;
        _weight.Properties.MaxValue = Baggage.MaxWeightKg;
        _weight.Properties.Increment = 0.5m;
        _weight.Value = 20;
        _weight.Width = AppTheme.S(140);
        _weight.EditValueChanged += (s, e) => UpdateFee();
        _addBagButton = AppTheme.AccentButton("Bagaj Ekle", (s, e) => AddBaggage());
        var weightLabel = new LabelControl { Text = "Ağırlık (kg):", Padding = AppTheme.P(0, 8, 6, 0) };
        _fee.Padding = AppTheme.P(12, 8, 0, 0);
        _fee.Appearance.ForeColor = AppTheme.AccentLight;
        var baggageRow = Row(weightLabel, _weight, _addBagButton, _fee);

        // 4) Bilete ait bagajlar tablosu
        _view = new GridView(_grid);
        _grid.MainView = _view;
        GridHelper.Configure(_view);
        _view.OptionsView.ShowGroupPanel = false;
        _view.OptionsFind.AlwaysVisible = false;
        _view.Columns.AddVisible(nameof(Baggage.TagNumber), L.T("col.tag"));
        var weight = _view.Columns.AddVisible(nameof(Baggage.WeightKg), L.T("col.weight"));
        weight.DisplayFormat.FormatType = FormatType.Numeric;
        weight.DisplayFormat.FormatString = "0.0 kg";
        _view.Columns.AddVisible(nameof(Baggage.Status), L.T("col.status"));
        _view.Columns.AddVisible(nameof(Baggage.CreatedAt), L.T("col.acceptedAt"));

        // Dock sırası: Fill önce, Top olanlar alttan yukarı doğru.
        Controls.Add(_grid);
        Controls.Add(baggageRow);
        Controls.Add(baggageTitle);
        Controls.Add(actionRow);
        Controls.Add(_info);
        Controls.Add(searchRow);
        Controls.Add(title);

        UpdateButtons();
        UpdateFee();
    }

    private static LabelControl Title(string text, float size, int height)
    {
        var label = new LabelControl { Text = text, Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.None, Height = AppTheme.S(height) };
        label.Appearance.Font = new Font("Segoe UI Semibold", size);
        label.Appearance.ForeColor = AppTheme.TextPrimary;
        return label;
    }

    /// <summary>Kontrolleri yan yana dizen satır.</summary>
    private static FlowLayoutPanel Row(params Control[] controls)
    {
        var row = new FlowLayoutPanel { Dock = DockStyle.Top, Height = AppTheme.S(46), WrapContents = false };
        foreach (var control in controls)
        {
            control.Margin = AppTheme.P(0, 0, 10, 0);
            row.Controls.Add(control);
        }
        return row;
    }

    private void Search()
    {
        try
        {
            _ticket = _baggageService.FindTicket(_search.Text);
            if (_ticket is null)
                XtraMessageBox.Show(FindForm(), "Bu numaraya ait aktif bilet bulunamadı.", "Check-in",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            ShowTicket();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(FindForm(), ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>Bileti ve bagajlarını ekrana yazar.</summary>
    private void ShowTicket()
    {
        if (_ticket is null)
        {
            _info.Text = "Yolcuyu bulmak için bilet veya pasaport numarasını yazıp Enter'a basın.";
            _grid.DataSource = null;
            UpdateButtons();
            return;
        }

        var t = _ticket;
        var f = t.Flight;
        // <b> kalın, <color> renk: DevExpress LabelControl basit HTML biçimlendirmeyi destekler.
        _info.Text =
            $"<b><size=+4>{t.Passenger.FullName}</size></b>   •   Pasaport {Masking.PassportFor(t.Passenger.PassportNumber)}<br>" +
            $"<b>{f.FlightNumber}</b>  {f.Airline.Name}   •   {f.DepartureAirport.City} ({f.DepartureAirport.IataCode}) → " +
            $"{f.ArrivalAirport.City} ({f.ArrivalAirport.IataCode})<br>" +
            $"Kalkış <b>{f.DepartureTime:dd.MM.yyyy HH:mm}</b>   •   Kapı <b>{f.Gate ?? "-"}</b>   •   " +
            $"Koltuk <b>{t.SeatNumber}</b> ({EnumText.Of(t.SeatClass)})<br>" +
            $"Bilet {t.TicketNumber}   •   Durum: <b><color=167,139,250>{EnumText.Of(t.Status)}</color></b>";

        _grid.DataSource = _baggageRepository.GetByTicket(t.Id);
        UpdateButtons();
    }

    /// <summary>Düğmeler sadece anlamlı olduklarında aktif.</summary>
    private void UpdateButtons()
    {
        _payButton.Enabled = _ticket?.Status == TicketStatus.Reserved;
        _checkInButton.Enabled = _ticket?.Status == TicketStatus.Paid;
        _addBagButton.Enabled = _ticket?.Status == TicketStatus.CheckedIn;
    }

    private void UpdateFee()
    {
        decimal fee = FareCalculator.ExcessBaggageFee(_weight.Value);
        _fee.Text = fee > 0
            ? $"Fazla bagaj ücreti: {Money.Format(fee)}"
            : $"Ücretsiz hak: {Baggage.FreeAllowanceKg:0} kg";
    }

    /// <summary>Bilete işlem uygular (ödeme, check-in) ve bileti yeniden okur.</summary>
    private void RunTicketAction(Action<int> action)
    {
        if (_ticket is null) return;
        try
        {
            action(_ticket.Id);
            _ticket = _baggageService.FindTicket(_ticket.TicketNumber);
            ShowTicket();
        }
        catch (BusinessRuleException ex)
        {
            XtraMessageBox.Show(FindForm(), ex.Message, "Check-in", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void TakePayment()
    {
        if (_ticket is null) return;
        if (PaymentForm.ShowFor(FindForm(), _ticket.Id, $"Bilet {_ticket.TicketNumber}  •  {_ticket.Passenger.FullName}", _ticket.Price))
        {
            _ticket = _baggageService.FindTicket(_ticket.TicketNumber);
            ShowTicket();
        }
    }

    private void AddBaggage()
    {
        if (_ticket is null) return;
        try
        {
            Baggage bag = _baggageService.AddBaggage(_ticket.Id, _weight.Value);
            ShowTicket();
            decimal fee = FareCalculator.ExcessBaggageFee(bag.WeightKg);
            string message = $"Bagaj kabul edildi. Etiket: {bag.TagNumber}";
            if (fee > 0) message += $"{Environment.NewLine}Fazla bagaj ücreti: {Money.Format(fee)}";
            XtraMessageBox.Show(FindForm(), message, "Bagaj", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (BusinessRuleException ex)
        {
            XtraMessageBox.Show(FindForm(), ex.Message, "Bagaj", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
