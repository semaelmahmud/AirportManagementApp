using AirportApp.Data.Repositories;
using AirportApp.Entities;
using AirportApp.WinForms.Editors;
using DevExpress.Data;
using DevExpress.XtraGrid.Views.Grid;

namespace AirportApp.WinForms.Modules;

/// <summary>Personel ekranı. Kayıtlar birime göre gruplanmış gelir.</summary>
public class EmployeesModule : CrudModule<Employee>
{
    public EmployeesModule() : base("Personel", new Repository<Employee>()) { }

    protected override IEnumerable<(string Field, string Caption)> Columns => new[]
    {
        (nameof(Employee.EmployeeNumber), "Sicil No"),
        (nameof(Employee.FirstName), "Ad"),
        (nameof(Employee.LastName), "Soyad"),
        (nameof(Employee.Department), "Birim"),
        (nameof(Employee.HireDate), "İşe Giriş"),
        (nameof(Employee.Email), "E-posta"),
        (nameof(Employee.Phone), "Telefon"),
    };

    protected override void CustomizeColumns(GridView view)
    {
        view.Columns[nameof(Employee.Department)].GroupIndex = 0;   // birime göre grupla
        view.OptionsBehavior.AutoExpandAllGroups = true;            // gruplar açık gelsin
        view.Columns[nameof(Employee.EmployeeNumber)].SortOrder = ColumnSortOrder.Ascending;
    }

    protected override EditFormBase<Employee> CreateEditor(Employee entity, bool isNew) =>
        new EmployeeEditForm(entity, isNew);
}
