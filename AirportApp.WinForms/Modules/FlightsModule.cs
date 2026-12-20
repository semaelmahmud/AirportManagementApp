using AirportApp.Data.Repositories;
using AirportApp.Entities;
using AirportApp.Entities.Enums;
using AirportApp.WinForms.Editors;
using AirportApp.WinForms.Theme;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraGrid.Views.Grid;

namespace AirportApp.WinForms.Modules;

/// <summary>Uçuşlar ekranı. FlightRepository havayolu ve havalimanı bilgilerini de getirir.</summary>
public class FlightsModule : CrudModule<Flight>
{
    public FlightsModule() : base("Uçuşlar", new FlightRepository()) { }

    protected override IEnumerable<(string Field, string Caption)> Columns => new[]
    {
        (nameof(Flight.FlightNumber), "Uçuş"),
        ("Airline.Name", "Havayolu"),
        ("DepartureAirport.IataCode", "Nereden"),
        ("ArrivalAirport.IataCode", "Nereye"),
        (nameof(Flight.DepartureTime), "Kalkış"),
        (nameof(Flight.ArrivalTime), "Varış"),
        (nameof(Flight.Gate), "Kapı"),
        (nameof(Flight.Capacity), "Kapasite"),
        (nameof(Flight.BasePrice), "Fiyat"),
        (nameof(Flight.Status), "Durum"),
    };

    protected override void CustomizeColumns(GridView view)
    {
        view.Columns[nameof(Flight.DepartureTime)].SortOrder = ColumnSortOrder.Ascending;

        var price = view.Columns[nameof(Flight.BasePrice)];
        price.DisplayFormat.FormatType = FormatType.Numeric;
        price.DisplayFormat.FormatString = "#,##0 ₺";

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
