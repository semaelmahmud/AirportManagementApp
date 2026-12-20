using AirportApp.WinForms.Modules;
using AirportApp.WinForms.Theme;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;

namespace AirportApp.WinForms;

/// <summary>
/// Ana pencere: üstte lacivert başlık, solda DevExpress AccordionControl menüsü,
/// ortada seçilen ekran (modül).
/// </summary>
public class MainForm : XtraForm
{
    private readonly Panel _content = new() { Dock = DockStyle.Fill };
    private readonly AccordionControl _menu = new() { Dock = DockStyle.Left, Width = AppTheme.S(250) };

    // Menü öğesi → o öğeye tıklanınca açılacak ekranı oluşturan fonksiyon.
    private readonly Dictionary<AccordionControlElement, Func<Control>> _modules = new();

    public MainForm()
    {
        Text = "Airport Management";
        WindowState = FormWindowState.Maximized;
        MinimumSize = AppTheme.S(1100, 700);

        BuildMenu();

        Controls.Add(_content);
        Controls.Add(_menu);
        Controls.Add(new Panel { Dock = DockStyle.Top, Height = AppTheme.S(3), BackColor = AppTheme.Accent });  // mor çizgi
        Controls.Add(BuildHeader());

        ShowModule(new HomeModule());
    }

    /// <summary>Lacivert başlık şeridi.</summary>
    private static Control BuildHeader()
    {
        var header = new Panel { Dock = DockStyle.Top, Height = AppTheme.S(64), BackColor = AppTheme.Navy, Padding = AppTheme.P(20, 0, 20, 0) };

        var title = new Label
        {
            Text = "✈  AIRPORT MANAGEMENT",
            Dock = DockStyle.Left,
            AutoSize = false,
            Width = AppTheme.S(560),
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = AppTheme.TextLight,
            Font = new Font("Segoe UI Semibold", 16f),
        };
        var date = new Label
        {
            Text = DateTime.Today.ToString("dd MMMM yyyy, dddd"),
            Dock = DockStyle.Right,
            AutoSize = false,
            Width = AppTheme.S(320),
            TextAlign = ContentAlignment.MiddleRight,
            ForeColor = AppTheme.TextMuted,
            Font = new Font("Segoe UI", 10.5f),
        };
        header.Controls.Add(title);
        header.Controls.Add(date);
        return header;
    }

    /// <summary>Sol menü: gruplar ve öğeler.</summary>
    private void BuildMenu()
    {
        var general = AddGroup("Genel");
        AddItem(general, "Ana Sayfa", () => new HomeModule());

        var definitions = AddGroup("Tanımlar");
        AddItem(definitions, "Havalimanları", () => new AirportsModule());
        AddItem(definitions, "Havayolları", () => new AirlinesModule());

        var operations = AddGroup("Operasyon");
        AddItem(operations, "Uçuşlar", () => new FlightsModule());
        AddItem(operations, "Bilet Satışı", () => new TicketSaleModule());
        AddItem(operations, "Biletler", () => new TicketsModule());
        AddItem(operations, "Check-in ve Bagaj", () => new CheckInModule());
        AddItem(operations, "Bagaj Takip", () => new BaggageModule());

        var people = AddGroup("Kişiler");
        AddItem(people, "Yolcular", () => new PassengersModule());
        AddItem(people, "Personel", () => new EmployeesModule());

        _menu.ElementClick += (s, e) =>
        {
            if (_modules.TryGetValue(e.Element, out var create))
                ShowModule(create());
        };
    }

    private AccordionControlElement AddGroup(string text)
    {
        var group = new AccordionControlElement { Text = text, Style = ElementStyle.Group, Expanded = true };
        _menu.Elements.Add(group);
        return group;
    }

    private void AddItem(AccordionControlElement group, string text, Func<Control> create)
    {
        var item = new AccordionControlElement { Text = text, Style = ElementStyle.Item };
        group.Elements.Add(item);
        _modules[item] = create;
    }

    /// <summary>Ortadaki alanda verilen ekranı gösterir; öncekini kapatır.</summary>
    private void ShowModule(Control module)
    {
        var old = _content.Controls.Cast<Control>().ToList();
        _content.Controls.Clear();
        foreach (var control in old) control.Dispose();   // bellek sızıntısını önle

        module.Dock = DockStyle.Fill;
        _content.Controls.Add(module);
    }
}
