using System.Drawing.Drawing2D;
using AirportApp.Data.Services;
using AirportApp.WinForms.Common;
using AirportApp.WinForms.Controls;
using AirportApp.WinForms.Localization;
using AirportApp.WinForms.Modules;
using AirportApp.WinForms.Theme;
using DevExpress.Utils.Animation;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace AirportApp.WinForms;

/// <summary>
/// Ana pencere: üstte lacivert başlık (logo, dil, para birimi, tema, kullanıcı, çıkış),
/// solda DevExpress AccordionControl menüsü, ortada seçilen ekran (modül).
/// Dil veya tema değişince arayüz baştan kurulur (BuildUi), açık ekran korunur.
/// </summary>
public class MainForm : XtraForm
{
    private readonly TransitionManager _transitions = new();   // ekranlar arası solma efekti
    private readonly Dictionary<string, Func<Control>> _factories;
    private readonly Dictionary<string, AccordionControlElement> _menuItems = new();
    private Panel _content = new();
    private AccordionControl _menu = new();
    private Control? _currentModule;                 // ortadaki ekran
    private HelpButton _helpButton = new("");        // sağ alttaki "✦ Yardım" düğmesi
    private Panel _assistantPanel = new();           // sağdan açılan sohbet paneli
    private string _currentKey = "home";

    /// <summary>Kullanıcı "Çıkış Yap"a bastıysa true: giriş ekranına dönülür.</summary>
    public bool LogoutRequested { get; private set; }

    public MainForm()
    {
        Text = "Airport Management";
        WindowState = FormWindowState.Maximized;
        MinimumSize = AppTheme.S(1100, 700);

        // Ekran anahtarı → o ekranı oluşturan fonksiyon (Func). Menü ve ana sayfa düğmeleri bunu kullanır.
        _factories = new()
        {
            ["home"] = () => new HomeModule(Navigate),
            ["airports"] = () => new AirportsModule(),
            ["airlines"] = () => new AirlinesModule(),
            ["flights"] = () => new FlightsModule(),
            ["ticketSale"] = () => new TicketSaleModule(),
            ["tickets"] = () => new TicketsModule(),
            ["checkin"] = () => new CheckInModule(),
            ["baggage"] = () => new BaggageModule(),
            ["reports"] = () => new ReportsModule(),
            ["passengers"] = () => new PassengersModule(),
            ["employees"] = () => new EmployeesModule(),
            ["feedback"] = () => new FeedbackModule(),
            ["assistant"] = () => new AssistantModule(),
        };

        BuildUi();
        Navigate("home");
    }

    /// <summary>Tüm arayüzü (başlık, menü, içerik alanı) seçili dil ve temayla kurar.</summary>
    private void BuildUi()
    {
        SuspendLayout();
        foreach (var control in Controls.Cast<Control>().ToList())
        {
            Controls.Remove(control);
            control.Dispose();
        }
        _transitions.Transitions.Clear();
        _menuItems.Clear();

        // Arapça seçiliyse pencere sağdan sola düzenlenir.
        RightToLeft = L.Current.IsRightToLeft ? RightToLeft.Yes : RightToLeft.No;
        RightToLeftLayout = L.Current.IsRightToLeft;

        _content = new Panel { Dock = DockStyle.Fill };
        _currentModule = null;
        _menu = new AccordionControl { Dock = DockStyle.Left, Width = AppTheme.S(270) };
        BuildMenu();
        _transitions.Transitions.Add(new Transition { Control = _content, TransitionType = new FadeTransition() });

        // Sağ alttaki Yardım düğmesi içerik alanının üstünde durur; pencere büyüyünce yerini korur.
        _helpButton = new HelpButton(L.T("help.button"));
        _helpButton.Click += (s, e) => ToggleAssistant();
        _content.Controls.Add(_helpButton);
        _content.Resize += (s, e) => PlaceHelpButton();
        _assistantPanel = BuildAssistantPanel();

        Controls.Add(_content);
        Controls.Add(_assistantPanel);
        Controls.Add(_menu);
        Controls.Add(GradientLine());
        Controls.Add(BuildHeader());
        ResumeLayout();
    }

    /// <summary>Sohbet paneli: üstte başlık ve ✕, altında asistan ekranı. Başta gizli.</summary>
    private Panel BuildAssistantPanel()
    {
        var panel = new Panel { Dock = DockStyle.Right, Width = AppTheme.S(480), Visible = false };
        var bar = new Panel { Dock = DockStyle.Top, Height = AppTheme.S(44) };
        bar.Paint += (s, e) =>
        {
            using var brush = new LinearGradientBrush(bar.ClientRectangle.IsEmpty ? new Rectangle(0, 0, 1, 1) : bar.ClientRectangle,
                Color.FromArgb(59, 91, 236), Color.FromArgb(192, 38, 211), 0f);
            e.Graphics.FillRectangle(brush, bar.ClientRectangle);
            TextRenderer.DrawText(e.Graphics, "✦  " + L.T("menu.assistant"), new Font("Segoe UI Semibold", 11f),
                new Rectangle(AppTheme.S(14), 0, bar.Width, bar.Height), Color.White, TextFormatFlags.VerticalCenter);
        };
        var close = AppTheme.Button("✕", (s, e) => ToggleAssistant());
        close.Dock = DockStyle.Right;
        close.Width = AppTheme.S(48);
        bar.Controls.Add(close);

        // Asistan ekranı bir kez oluşturulur; ekran değişse de konuşma geçmişi korunur.
        panel.Controls.Add(new AssistantModule(compact: true) { Dock = DockStyle.Fill });
        panel.Controls.Add(bar);
        return panel;
    }

    /// <summary>Sohbet panelini açar/kapatır.</summary>
    private void ToggleAssistant()
    {
        _assistantPanel.Visible = !_assistantPanel.Visible;
        PlaceHelpButton();
    }

    /// <summary>Yardım düğmesini içerik alanının sağ alt köşesine yerleştirir ve en öne getirir.</summary>
    private void PlaceHelpButton()
    {
        _helpButton.Location = new Point(
            _content.ClientSize.Width - _helpButton.Width - AppTheme.S(28),
            _content.ClientSize.Height - _helpButton.Height - AppTheme.S(24));
        _helpButton.BringToFront();
    }

    /// <summary>Başlığın altında mordan altına geçen ince çizgi.</summary>
    private static Control GradientLine()
    {
        var line = new Panel { Dock = DockStyle.Top, Height = AppTheme.S(3) };
        line.Paint += (s, e) =>
        {
            if (line.Width < 2) return;
            using var brush = new LinearGradientBrush(line.ClientRectangle, AppTheme.Accent, AppTheme.Gold, 0f);
            e.Graphics.FillRectangle(brush, line.ClientRectangle);
        };
        return line;
    }

    /// <summary>Lacivert başlık: solda logo ve ad, sağda seçiciler, kullanıcı rozeti ve çıkış.</summary>
    private Control BuildHeader()
    {
        var header = new Panel { Dock = DockStyle.Top, Height = AppTheme.S(80), BackColor = AppTheme.Navy };
        header.Paint += (s, e) => PaintLogo(e.Graphics, header);

        var right = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            WrapContents = false,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = AppTheme.P(0, 14, 20, 0),
            BackColor = AppTheme.Navy,
        };

        var logout = AppTheme.Button(L.T("header.logout"), (s, e) => Logout());
        logout.Size = AppTheme.S(120, 52);
        right.Controls.Add(logout);
        if (Session.CurrentUser is { } user) right.Controls.Add(new UserChip(user) { Margin = AppTheme.P(8, 0, 0, 0) });
        right.Controls.Add(ThemeToggle());
        right.Controls.Add(CurrencySelector());
        right.Controls.Add(LanguageSelector());

        header.Controls.Add(right);
        return header;
    }

    /// <summary>Logo: mordan altına geçen yuvarlatılmış kare içinde uçak + serif uygulama adı.</summary>
    private static void PaintLogo(Graphics g, Control header)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        bool rtl = L.Current.IsRightToLeft;
        float box = AppTheme.S(52);
        float x = rtl ? header.Width - AppTheme.S(24) - box : AppTheme.S(24);
        float y = (header.Height - box) / 2;
        var rect = new RectangleF(x, y, box, box);

        using (var path = new GraphicsPath())
        {
            float d = AppTheme.S(14);
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            using var brush = new LinearGradientBrush(rect, AppTheme.Accent, Color.FromArgb(190, 70, 220), 45f);
            g.FillPath(brush, path);
        }
        AnimatedBanner.DrawPlane(g, new PointF(rect.X + box / 2, rect.Y + box / 2), -45f, box * 0.32f);

        using var titleFont = new Font("Georgia", 16f, FontStyle.Bold);
        using var tagFont = new Font("Segoe UI", 8f, FontStyle.Bold);
        using var titleBrush = new SolidBrush(Color.White);
        using var goldBrush = new SolidBrush(AppTheme.GoldLight);
        float textX = rtl ? x - AppTheme.S(300) : rect.Right + AppTheme.S(14);
        g.DrawString("Airport Management", titleFont, titleBrush, textX, y - AppTheme.S(2));
        g.DrawString("L U X U R Y   A I R   H U B", tagFont, goldBrush, textX + AppTheme.S(2), y + AppTheme.S(32));
    }

    /// <summary>Dil seçici: 10 dil, her biri kendi dilindeki adıyla.</summary>
    private Control LanguageSelector()
    {
        var combo = HeaderCombo(AppTheme.S(150));
        combo.Properties.Items.AddRange(L.Languages);
        combo.SelectedItem = L.Current;
        combo.ToolTip = L.T("header.language");
        combo.SelectedIndexChanged += (s, e) =>
        {
            if (combo.SelectedItem is not Language language || language == L.Current) return;
            L.SetLanguage(language.Code);
            UserPreferences.Current.Language = language.Code;
            UserPreferences.Save();
            // Olayın içindeyken kontrolü silmemek için yeniden kurulumu biraz sonraya bırak.
            BeginInvoke(() => { BuildUi(); Navigate(_currentKey); });
        };
        return combo;
    }

    /// <summary>Para birimi seçici. Fiyatlar seçilen birimde gösterilir (kaynak: TCMB).</summary>
    private Control CurrencySelector()
    {
        var combo = HeaderCombo(AppTheme.S(120));
        foreach (string code in CurrencyService.Codes)
            combo.Properties.Items.Add(new ComboBoxItem(Money.Label(code)) { });
        combo.SelectedIndex = Array.IndexOf(CurrencyService.Codes, Money.Currency);
        combo.ToolTip = CurrencyService.IsLive && CurrencyService.RatesDate is DateTime date
            ? L.T("header.ratesLive", date)
            : L.T("header.ratesApprox");
        combo.SelectedIndexChanged += (s, e) =>
        {
            string code = CurrencyService.Codes[Math.Max(0, combo.SelectedIndex)];
            if (code == Money.Currency) return;
            Money.SetCurrency(code);
            UserPreferences.Current.Currency = code;
            UserPreferences.Save();
            BeginInvoke(() => Navigate(_currentKey));   // açık ekranı yeni para birimiyle yeniden çiz
        };
        return combo;
    }

    /// <summary>Açık / koyu tema düğmesi.</summary>
    private Control ThemeToggle()
    {
        var button = AppTheme.Button(AppTheme.IsDark ? "☀" : "☾", (s, e) =>
        {
            bool dark = !AppTheme.IsDark;
            AppTheme.SetTheme(dark);
            UserPreferences.Current.DarkTheme = dark;
            UserPreferences.Save();
            BeginInvoke(() => { BuildUi(); Navigate(_currentKey); });
        });
        button.Size = AppTheme.S(52, 52);
        button.ToolTip = L.T(AppTheme.IsDark ? "header.toLight" : "header.toDark");
        button.Margin = AppTheme.P(8, 0, 0, 0);
        return button;
    }

    private static ComboBoxEdit HeaderCombo(int width)
    {
        var combo = new ComboBoxEdit { Width = width, Margin = AppTheme.P(8, 12, 0, 0) };
        combo.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;   // sadece listeden seçilir
        return combo;
    }

    /// <summary>Sol menü: gruplar ve öğeler (seçili dilde).</summary>
    private void BuildMenu()
    {
        var general = AddGroup("menu.general");
        AddItem(general, "menu.home", "home");

        var operations = AddGroup("menu.operations");
        AddItem(operations, "menu.flights", "flights");
        AddItem(operations, "menu.ticketSale", "ticketSale");
        AddItem(operations, "menu.tickets", "tickets");
        AddItem(operations, "menu.checkin", "checkin");
        AddItem(operations, "menu.baggage", "baggage");

        var people = AddGroup("menu.people");
        AddItem(people, "menu.passengers", "passengers");
        // Yetki: personel yönetimi, tanımlar ve raporlar sadece yöneticiye görünür.
        if (Session.IsAdmin) AddItem(people, "menu.employees", "employees");

        var customer = AddGroup("menu.customer");
        AddItem(customer, "menu.feedback", "feedback");
        AddItem(customer, "menu.assistant", "assistant");

        if (Session.IsAdmin)
        {
            var definitions = AddGroup("menu.definitions");
            AddItem(definitions, "menu.airports", "airports");
            AddItem(definitions, "menu.airlines", "airlines");

            var reports = AddGroup("menu.reports");
            AddItem(reports, "menu.salesCharts", "reports");
        }

        _menu.ElementClick += (s, e) =>
        {
            var entry = _menuItems.FirstOrDefault(pair => pair.Value == e.Element);
            if (entry.Key is not null) Navigate(entry.Key);
        };
    }

    private AccordionControlElement AddGroup(string textKey)
    {
        var group = new AccordionControlElement { Text = L.T(textKey), Style = ElementStyle.Group, Expanded = true };
        _menu.Elements.Add(group);
        return group;
    }

    private void AddItem(AccordionControlElement group, string textKey, string moduleKey)
    {
        var item = new AccordionControlElement { Text = L.T(textKey), Style = ElementStyle.Item };
        group.Elements.Add(item);
        _menuItems[moduleKey] = item;
    }

    /// <summary>Sadece yöneticinin açabileceği ekranlar.</summary>
    private static readonly HashSet<string> AdminOnlyKeys = new() { "employees", "airports", "airlines", "reports" };

    /// <summary>Anahtarı verilen ekranı açar ve menüde seçili gösterir.</summary>
    public void Navigate(string key)
    {
        if (!_factories.TryGetValue(key, out var create)) return;
        if (AdminOnlyKeys.Contains(key) && !Session.IsAdmin) return;   // menü dışından da açılamasın
        _currentKey = key;
        ShowModule(create());
        // Asistan ekranında Yardım düğmesi gereksiz ve "Gönder" düğmesinin üstüne geliyordu.
        _helpButton.Visible = key != "assistant";
        if (_menuItems.TryGetValue(key, out var item)) _menu.SelectedElement = item;
    }

    private void Logout()
    {
        var answer = XtraMessageBox.Show(this, L.T("header.logoutConfirm"), L.T("header.logout"),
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
            // Sadece eski ekranı kaldır; Yardım düğmesi yerinde kalsın.
            if (_currentModule is not null)
            {
                _content.Controls.Remove(_currentModule);
                _currentModule.Dispose();   // bellek sızıntısını önle
            }

            module.Dock = DockStyle.Fill;
            _content.Controls.Add(module);
            _currentModule = module;
            PlaceHelpButton();   // düğme yeni ekranın üstünde kalsın
        }
        finally
        {
            if (animate) _transitions.EndTransition();
        }
    }
}
