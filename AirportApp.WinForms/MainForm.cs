using AirportApp.WinForms.Common;
using AirportApp.WinForms.Modules;
using AirportApp.WinForms.Theme;
using DevExpress.Utils.Animation;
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

    // Ekran değişirken solarak geçiş (DevExpress TransitionManager).
    private readonly TransitionManager _transitions = new();

    // Menü öğesi → o öğeye tıklanınca açılacak ekranı oluşturan fonksiyon.
    private readonly Dictionary<AccordionControlElement, Func<Control>> _modules = new();

    /// <summary>Kullanıcı "Çıkış Yap"a bastıysa true: giriş ekranına dönülür.</summary>
    public bool LogoutRequested { get; private set; }

    public MainForm()
    {
        Text = "Airport Management";
        WindowState = FormWindowState.Maximized;
        MinimumSize = AppTheme.S(1100, 700);

        BuildMenu();
        _transitions.Transitions.Add(new Transition { Control = _content, TransitionType = new FadeTransition() });

        Controls.Add(_content);
        Controls.Add(_menu);
        Controls.Add(new Panel { Dock = DockStyle.Top, Height = AppTheme.S(3), BackColor = AppTheme.Accent });  // mor çizgi
        Controls.Add(BuildHeader(Logout));

        ShowModule(new HomeModule());
    }

    /// <summary>Lacivert başlık şeridi.</summary>
    private static Control BuildHeader(Action logout)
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
        var user = Session.CurrentUser;
        var info = new Label
        {
            Text = user is null
                ? DateTime.Today.ToString("dd MMMM yyyy, dddd")
                : $"{user.FullName}  •  {EnumText.Of(user.Role)}\n{DateTime.Today:dd MMMM yyyy, dddd}",
            Dock = DockStyle.Right,
            AutoSize = false,
            Width = AppTheme.S(360),
            TextAlign = ContentAlignment.MiddleRight,
            ForeColor = AppTheme.TextMuted,
            Font = new Font("Segoe UI", 10f),
        };
        var logoutPanel = new Panel { Dock = DockStyle.Right, Width = AppTheme.S(150), Padding = AppTheme.P(16, 14, 0, 14) };
        var logoutButton = AppTheme.Button("Çıkış Yap", (s, e) => logout());
        logoutButton.Dock = DockStyle.Fill;
        logoutPanel.Controls.Add(logoutButton);

        header.Controls.Add(title);
        header.Controls.Add(info);
        header.Controls.Add(logoutPanel);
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

        var reports = AddGroup("Raporlar");
        AddItem(reports, "Satış ve Grafikler", () => new ReportsModule());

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

    private void Logout()
    {
        var answer = XtraMessageBox.Show(this, "Oturum kapatılsın mı?", "Çıkış",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes) return;
        LogoutRequested = true;
        Close();
    }

    /// <summary>Ortadaki alanda verilen ekranı gösterir; öncekini kapatır.</summary>
    private void ShowModule(Control module)
    {
        // Pencere henüz ekranda değilse (ilk açılış) efekt uygulanmaz.
        bool animate = _content.IsHandleCreated;
        if (animate) _transitions.StartTransition(_content);
        try
        {
            ReplaceModule(module);
        }
        finally
        {
            if (animate) _transitions.EndTransition();
        }
    }

    private void ReplaceModule(Control module)
    {
        var old = _content.Controls.Cast<Control>().ToList();
        _content.Controls.Clear();
        foreach (var control in old) control.Dispose();   // bellek sızıntısını önle

        module.Dock = DockStyle.Fill;
        _content.Controls.Add(module);
    }
}
