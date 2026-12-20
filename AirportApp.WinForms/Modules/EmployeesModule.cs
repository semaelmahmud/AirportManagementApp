using AirportApp.Data.Repositories;
using AirportApp.Entities;
using AirportApp.WinForms.Editors;
using AirportApp.WinForms.Localization;
using DevExpress.Data;
using DevExpress.XtraGrid.Views.Grid;

namespace AirportApp.WinForms.Modules;

/// <summary>Personel ekranı. Kayıtlar birime göre gruplanmış gelir.</summary>
public class EmployeesModule : CrudModule<Employee>
{
    public EmployeesModule() : base(L.T("menu.employees"), new Repository<Employee>()) { }

    protected override IEnumerable<(string Field, string Caption)> Columns => new[]
    {
        (nameof(Employee.EmployeeNumber), L.T("col.employeeNo")),
        (nameof(Employee.FirstName), L.T("col.firstName")),
        (nameof(Employee.LastName), L.T("col.lastName")),
        (nameof(Employee.Department), L.T("col.department")),
        (nameof(Employee.HireDate), L.T("col.hireDate")),
        (nameof(Employee.Email), L.T("col.email")),
        (nameof(Employee.Phone), L.T("col.phone")),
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
