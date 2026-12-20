using AirportApp.Data.Repositories;
using AirportApp.Entities;
using AirportApp.WinForms.Editors;
using DevExpress.Data;
using DevExpress.XtraGrid.Views.Grid;

namespace AirportApp.WinForms.Modules;

/// <summary>Havayolları ekranı.</summary>
public class AirlinesModule : CrudModule<Airline>
{
    public AirlinesModule() : base("Havayolları", new Repository<Airline>()) { }

    protected override IEnumerable<(string Field, string Caption)> Columns => new[]
    {
        (nameof(Airline.IataCode), "Kod"),
        (nameof(Airline.Name), "Havayolu"),
        (nameof(Airline.Country), "Ülke"),
        (nameof(Airline.TicketPrefix), "Bilet Ön Eki"),
    };

    protected override void CustomizeColumns(GridView view)
    {
        view.Columns[nameof(Airline.Name)].SortOrder = ColumnSortOrder.Ascending;
    }

    protected override EditFormBase<Airline> CreateEditor(Airline entity, bool isNew) =>
        new AirlineEditForm(entity, isNew);
}
