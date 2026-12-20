using AirportApp.Data.Repositories;
using AirportApp.Data.Services;
using AirportApp.Data;
using AirportApp.Entities.Enums;
using AirportApp.Entities;
using AirportApp.WinForms.Common;
using AirportApp.WinForms.Forms;
using AirportApp.WinForms.Localization;
using AirportApp.WinForms.Reports;
using AirportApp.WinForms.Theme;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid;

namespace AirportApp.WinForms.Modules;

/// <summary>
/// Satılan biletlerin listesi. Bilet düzenlenmez; durumu değiştirilir:
/// Ödeme Al (Rezerve → Ödendi), Check-in (Ödendi → Check-in), İptal Et.
/// </summary>
public class TicketsModule : XtraUserControl
{
    private readonly TicketRepository _repository = new();
    private readonly BookingService _booking = new();
    private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
    private readonly GridView _view;
    private readonly LabelControl _countLabel = new() { Dock = DockStyle.Bottom };

    public TicketsModule()
    {
        Dock = DockStyle.Fill;
        Padding = AppTheme.P(20, 12, 20, 12);

        _view = new GridView(_grid);
        _grid.MainView = _view;
        GridHelper.Configure(_view);
        AddColumns();

        var header = new Panel { Dock = DockStyle.Top, Height = AppTheme.S(64) };
        var title = new LabelControl { Text = "Biletler", Dock = DockStyle.Left, AutoSizeMode = LabelAutoSizeMode.Horizontal };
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
        buttons.Controls.Add(AppTheme.AccentButton("E-Bilet", (s, e) => ShowETicket()));
        buttons.Controls.Add(AppTheme.Button("Check-in", (s, e) => Change(_booking.CheckIn, "Check-in yapılsın mı?")));
        buttons.Controls.Add(AppTheme.Button("Ödeme Al", (s, e) => TakePayment()));
        buttons.Controls.Add(AppTheme.Button("İptal Et", (s, e) => Change(_booking.Cancel, "Bilet iptal edilsin mi? Koltuk boşa çıkar.")));
        buttons.Controls.Add(AppTheme.Button("Yenile", (s, e) => RefreshData()));
        header.Controls.Add(title);
        header.Controls.Add(buttons);

        _countLabel.Appearance.ForeColor = AppTheme.TextMuted;
        _countLabel.Padding = AppTheme.P(2, 8, 0, 0);

        Controls.Add(_grid);
        Controls.Add(header);
        Controls.Add(_countLabel);
    }

    private void AddColumns()
    {
        _view.Columns.AddVisible(nameof(Ticket.TicketNumber), L.T("col.ticketNo"));
        _view.Columns.AddVisible("Passenger.FullName", L.T("col.passenger"));
        _view.Columns.AddVisible("Flight.FlightNumber", L.T("col.flight"));
        _view.Columns.AddVisible("Flight.DepartureAirport.IataCode", L.T("col.from"));
        _view.Columns.AddVisible("Flight.ArrivalAirport.IataCode", L.T("col.to"));
        _view.Columns.AddVisible("Flight.DepartureTime", L.T("col.departure"));
        _view.Columns.AddVisible(nameof(Ticket.SeatNumber), L.T("col.seat"));
        _view.Columns.AddVisible(nameof(Ticket.SeatClass), L.T("col.class"));
        var price = _view.Columns.AddVisible(nameof(Ticket.Price), L.T("col.price"));
        GridHelper.MarkAsMoney(price);   // seçili para biriminde göster
        _view.Columns.AddVisible(nameof(Ticket.Status), L.T("col.status"));
        _view.Columns.AddVisible(nameof(Ticket.PurchasedAt), L.T("col.purchasedAt"));

        // Durum renkleri: iptal kırmızı, check-in açık mor, rezerve (ödenmemiş) soluk.
        _view.RowCellStyle += (s, e) =>
        {
            if (e.Column.FieldName != nameof(Ticket.Status) || e.CellValue is not TicketStatus status) return;
            e.Appearance.ForeColor = status switch
            {
                TicketStatus.Cancelled => AppTheme.Danger,
                TicketStatus.CheckedIn => AppTheme.AccentLight,
                TicketStatus.Reserved => AppTheme.TextMuted,
                _ => e.Appearance.ForeColor
            };
        };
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
            var tickets = _repository.GetAll();
            _grid.DataSource = tickets;
            _countLabel.Text = $"{tickets.Count} bilet";
        }
        catch (Exception ex)
        {
            Show(ex.Message, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// Seçili bilete bir işlem uygular. "action" parametresi bir metottur (Action&lt;int&gt;):
    /// _booking.CheckIn veya _booking.Cancel geçilir.
    /// </summary>
    private void Change(Action<int> action, string question)
    {
        if (_view.GetFocusedRow() is not Ticket ticket) return;
        var answer = XtraMessageBox.Show(FindForm(), $"{ticket.TicketNumber} - {ticket.Passenger.FullName}{Environment.NewLine}{question}",
            "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes) return;

        try
        {
            action(ticket.Id);
            int row = _view.FocusedRowHandle;
            RefreshData();
            _view.FocusedRowHandle = row;   // aynı satırda kal
        }
        catch (BusinessRuleException ex)
        {
            Show(ex.Message, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            Show(ex.Message, MessageBoxIcon.Error);
        }
    }

    /// <summary>Seçili biletin e-biletini (PDF'e aktarılabilir) gösterir.</summary>
    private void ShowETicket()
    {
        if (_view.GetFocusedRow() is Ticket ticket)
            ReportViewer.ShowETicket(FindForm(), ticket.Id);
    }

    /// <summary>Seçili biletin ödemesini ödeme penceresiyle alır.</summary>
    private void TakePayment()
    {
        if (_view.GetFocusedRow() is not Ticket ticket) return;
        if (ticket.Status != TicketStatus.Reserved)
        {
            Show("Sadece rezerve (ödeme bekleyen) biletlerin ödemesi alınabilir.", MessageBoxIcon.Information);
            return;
        }
        int row = _view.FocusedRowHandle;
        if (PaymentForm.ShowFor(FindForm(), ticket.Id, $"Bilet {ticket.TicketNumber}  •  {ticket.Passenger.FullName}", ticket.Price))
        {
            RefreshData();
            _view.FocusedRowHandle = row;
        }
    }

    private void Show(string message, MessageBoxIcon icon) =>
        XtraMessageBox.Show(FindForm(), message, "Biletler", MessageBoxButtons.OK, icon);
}
