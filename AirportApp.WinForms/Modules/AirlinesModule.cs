using AirportApp.Data.Repositories;
using AirportApp.Entities;
using AirportApp.WinForms.Editors;
using AirportApp.WinForms.Localization;
using DevExpress.Data;
using DevExpress.XtraGrid.Views.Grid;

namespace AirportApp.WinForms.Modules;

/// <summary>Havayolları ekranı.</summary>
public class AirlinesModule : CrudModule<Airline>
{
    public AirlinesModule() : base(L.T("menu.airlines"), new Repository<Airline>()) { }

    protected override IEnumerable<(string Field, string Caption)> Columns => new[]
    {
        (nameof(Airline.IataCode), L.T("col.code")),
        (nameof(Airline.Name), L.T("col.airline")),
        (nameof(Airline.Country), L.T("col.country")),
        (nameof(Airline.TicketPrefix), L.T("col.ticketPrefix")),
    };

    protected override void CustomizeColumns(GridView view)
    {
        view.Columns[nameof(Airline.Name)].SortOrder = ColumnSortOrder.Ascending;
    }

    protected override EditFormBase<Airline> CreateEditor(Airline entity, bool isNew) =>
        new AirlineEditForm(entity, isNew);
}
