using AirportApp.Data.Repositories;
using AirportApp.Entities;
using AirportApp.WinForms.Common;
using AirportApp.WinForms.Editors;
using AirportApp.WinForms.Localization;
using DevExpress.Data;
using DevExpress.XtraGrid.Views.Grid;

namespace AirportApp.WinForms.Modules;

/// <summary>Yolcular ekranı.</summary>
public class PassengersModule : CrudModule<Passenger>
{
    public PassengersModule() : base(L.T("menu.passengers"), new Repository<Passenger>()) { }

    protected override IEnumerable<(string Field, string Caption)> Columns => new[]
    {
        (nameof(Passenger.FirstName), L.T("col.firstName")),
        (nameof(Passenger.LastName), L.T("col.lastName")),
        (nameof(Passenger.PassportNumber), L.T("col.passport")),
        (nameof(Passenger.Nationality), L.T("col.nationality")),
        (nameof(Passenger.BirthDate), L.T("col.birthDate")),
        (nameof(Passenger.Age), L.T("col.age")),              // hesaplanan özellik, veritabanında yok
        (nameof(Passenger.Email), L.T("col.email")),
        (nameof(Passenger.Phone), L.T("col.phone")),
    };

    protected override void CustomizeColumns(GridView view)
    {
        view.Columns[nameof(Passenger.LastName)].SortOrder = ColumnSortOrder.Ascending;

        // Personel girişinde pasaport, e-posta ve telefon maskeli görünür (yönetici tam görür).
        if (Masking.Enabled)
        {
            view.CustomColumnDisplayText += (s, e) =>
            {
                if (e.Value is not string text) return;
                e.DisplayText = e.Column.FieldName switch
                {
                    nameof(Passenger.PassportNumber) => Masking.Passport(text),
                    nameof(Passenger.Email) => Masking.Email(text),
                    nameof(Passenger.Phone) => Masking.Phone(text),
                    _ => e.DisplayText,
                };
            };
        }
    }

    // Düzenleme formu bilgileri tam gösterdiği için mevcut yolcuyu düzenleme/silme sadece yöneticide.
    // Personel yeni yolcu ekleyebilir.
    protected override bool AllowEdit => Session.IsAdmin;
    protected override bool AllowDelete => Session.IsAdmin;

    protected override EditFormBase<Passenger> CreateEditor(Passenger entity, bool isNew) =>
        new PassengerEditForm(entity, isNew);
}
