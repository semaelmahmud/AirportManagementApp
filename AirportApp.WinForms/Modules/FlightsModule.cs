using AirportApp.Data.Repositories;
using AirportApp.Entities.Enums;
using AirportApp.Entities;
using AirportApp.WinForms.Common;
using AirportApp.WinForms.Editors;
using AirportApp.WinForms.Localization;
using AirportApp.WinForms.Theme;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraGrid.Views.Grid;

namespace AirportApp.WinForms.Modules;

/// <summary>Uçuşlar ekranı. FlightRepository havayolu ve havalimanı bilgilerini de getirir.</summary>
public class FlightsModule : CrudModule<Flight>
{
    public FlightsModule() : base(L.T("menu.flights"), new FlightRepository()) { }

    protected override IEnumerable<(string Field, string Caption)> Columns => new[]
    {
        (nameof(Flight.FlightNumber), L.T("col.flight")),
        ("Airline.Name", L.T("col.airline")),
        ("DepartureAirport.IataCode", L.T("col.from")),
        ("ArrivalAirport.IataCode", L.T("col.to")),
        (nameof(Flight.DepartureTime), L.T("col.departure")),
        (nameof(Flight.ArrivalTime), L.T("col.arrival")),
        (nameof(Flight.Gate), L.T("col.gate")),
        (nameof(Flight.Capacity), L.T("col.capacity")),
        (nameof(Flight.BasePrice), L.T("col.price")),
        (nameof(Flight.Status), L.T("col.status")),
    };

    protected override void CustomizeColumns(GridView view)
    {
        view.Columns[nameof(Flight.DepartureTime)].SortOrder = ColumnSortOrder.Ascending;

        GridHelper.MarkAsMoney(view.Columns[nameof(Flight.BasePrice)]);   // seçili para biriminde göster

        // Varsayılan filtre: bugün ve sonrası. Tablonun altındaki filtre çubuğundan kaldırılabilir.
        view.ActiveFilterString = "[DepartureTime] >= LocalDateTimeToday()";

        // Durum sütununu renklendir: rötarlı/iptal kırmızı, biniş açık mor.
        view.RowCellStyle += (s, e) =>
        {
            if (e.Column.FieldName != nameof(Flight.Status) || e.CellValue is not FlightStatus status) return;
            if (status is FlightStatus.Delayed or FlightStatus.Cancelled)
                e.Appearance.ForeColor = AppTheme.Danger;
            else if (status == FlightStatus.Boarding)
                e.Appearance.ForeColor = AppTheme.AccentLight;
        };
    }

    protected override EditFormBase<Flight> CreateEditor(Flight entity, bool isNew) =>
        new FlightEditForm(entity, isNew);
}
