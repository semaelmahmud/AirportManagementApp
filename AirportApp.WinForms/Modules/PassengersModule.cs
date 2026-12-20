using AirportApp.Data.Repositories;
using AirportApp.Entities;
using AirportApp.WinForms.Editors;
using DevExpress.Data;
using DevExpress.XtraGrid.Views.Grid;

namespace AirportApp.WinForms.Modules;

/// <summary>Yolcular ekranı.</summary>
public class PassengersModule : CrudModule<Passenger>
{
    public PassengersModule() : base("Yolcular", new Repository<Passenger>()) { }

    protected override IEnumerable<(string Field, string Caption)> Columns => new[]
    {
        (nameof(Passenger.FirstName), "Ad"),
        (nameof(Passenger.LastName), "Soyad"),
        (nameof(Passenger.PassportNumber), "Pasaport"),
        (nameof(Passenger.Nationality), "Uyruk"),
        (nameof(Passenger.BirthDate), "Doğum Tarihi"),
        (nameof(Passenger.Age), "Yaş"),              // hesaplanan özellik, veritabanında yok
        (nameof(Passenger.Email), "E-posta"),
        (nameof(Passenger.Phone), "Telefon"),
    };

    protected override void CustomizeColumns(GridView view)
    {
        view.Columns[nameof(Passenger.LastName)].SortOrder = ColumnSortOrder.Ascending;
    }

    protected override EditFormBase<Passenger> CreateEditor(Passenger entity, bool isNew) =>
        new PassengerEditForm(entity, isNew);
}
