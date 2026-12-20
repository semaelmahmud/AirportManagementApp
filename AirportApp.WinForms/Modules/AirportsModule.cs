using AirportApp.Data.Repositories;
using AirportApp.Entities;
using AirportApp.WinForms.Editors;
using DevExpress.Data;
using DevExpress.XtraGrid.Views.Grid;

namespace AirportApp.WinForms.Modules;

/// <summary>Havalimanları ekranı. Tüm CRUD işlemleri CrudModule'den gelir.</summary>
public class AirportsModule : CrudModule<Airport>
{
    public AirportsModule() : base("Havalimanları", new Repository<Airport>()) { }

    protected override IEnumerable<(string Field, string Caption)> Columns => new[]
    {
        (nameof(Airport.IataCode), "Kod"),
        (nameof(Airport.Name), "Havalimanı"),
        (nameof(Airport.City), "Şehir"),
        (nameof(Airport.Country), "Ülke"),
        (nameof(Airport.Latitude), "Enlem"),
        (nameof(Airport.Longitude), "Boylam"),
    };

    protected override void CustomizeColumns(GridView view)
    {
        view.Columns[nameof(Airport.IataCode)].SortOrder = ColumnSortOrder.Ascending;   // koda göre sırala
    }

    protected override EditFormBase<Airport> CreateEditor(Airport entity, bool isNew) =>
        new AirportEditForm(entity, isNew);
}
