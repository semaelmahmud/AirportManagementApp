using AirportApp.Data.Repositories;
using AirportApp.Entities;
using AirportApp.WinForms.Editors;
using AirportApp.WinForms.Localization;
using DevExpress.Data;
using DevExpress.XtraGrid.Views.Grid;

namespace AirportApp.WinForms.Modules;

/// <summary>Havalimanları ekranı. Tüm CRUD işlemleri CrudModule'den gelir.</summary>
public class AirportsModule : CrudModule<Airport>
{
    public AirportsModule() : base(L.T("menu.airports"), new Repository<Airport>()) { }

    protected override IEnumerable<(string Field, string Caption)> Columns => new[]
    {
        (nameof(Airport.IataCode), L.T("col.code")),
        (nameof(Airport.Name), L.T("col.airport")),
        (nameof(Airport.City), L.T("col.city")),
        (nameof(Airport.Country), L.T("col.country")),
        (nameof(Airport.Latitude), L.T("col.lat")),
        (nameof(Airport.Longitude), L.T("col.lon")),
    };

    protected override void CustomizeColumns(GridView view)
    {
        view.Columns[nameof(Airport.IataCode)].SortOrder = ColumnSortOrder.Ascending;   // koda göre sırala
    }

    protected override EditFormBase<Airport> CreateEditor(Airport entity, bool isNew) =>
        new AirportEditForm(entity, isNew);
}
