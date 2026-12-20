using AirportApp.Data.Ai;
using AirportApp.WinForms.Localization;
using AirportApp.WinForms.Theme;
using DevExpress.XtraEditors;

namespace AirportApp.WinForms.Modules;

/// <summary>
/// Yapay zeka sohbet ekranı: mesaj balonları (kullanıcı sağda mor, asistan solda),
/// hazır soru düğmeleri ve yazı kutusu. Cevap beklenirken pencere donmaz (async/await).
/// </summary>
public class AssistantModule : XtraUserControl
{
    private readonly AssistantService _assistant = new();
    private readonly FlowLayoutPanel _messages = new()
    {
        Dock = DockStyle.Fill,
        FlowDirection = FlowDirection.TopDown,
        WrapContents = false,
        AutoScroll = true,
    };
    private readonly TextEdit _input = new();
    private readonly SimpleButton _send;
    private bool _busy;

    private static readonly string[] Suggestions =
    {
        "Bugün kaç uçuş var?",
        "Yarın Ankara'ya uçuş var mı?",
        "Rötarlı uçuşlar hangileri?",
        "Bagaj hakkı ne kadar?",
    };

    private readonly LabelControl _mode;

    /// <param name="compact">true: Yardım panelinde kullanılır, büyük başlık gösterilmez.</param>
    public AssistantModule(bool compact = false)
    {
        Dock = DockStyle.Fill;
        Padding = AppTheme.P(20, 12, 20, 12);

        var title = new LabelControl { Text = L.T("menu.assistant"), Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.None, Height = AppTheme.S(48) };
        title.Appearance.Font = new Font("Georgia", 18f, FontStyle.Bold);
        title.Appearance.ForeColor = AppTheme.TextPrimary;

        _mode = new LabelControl
        {
            Text = _assistant.UsesModel ? $"✦ {_assistant.ProviderName}: bağlantı kontrol ediliyor..." : OfflineText,
            Dock = DockStyle.Top,
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Padding = AppTheme.P(0, 0, 0, 10),
        };
        _mode.Appearance.ForeColor = AppTheme.GoldText;
        var mode = _mode;

        // Hazır sorular
        var chips = new FlowLayoutPanel { Dock = DockStyle.Top, Height = AppTheme.S(48), WrapContents = false };
        foreach (string suggestion in Suggestions)
        {
            var chip = AppTheme.Button(suggestion, (s, e) => _ = SendAsync(suggestion));
            chip.Width = TextRenderer.MeasureText(suggestion, chip.Font).Width + AppTheme.S(30);
            chips.Controls.Add(chip);
        }

        // Alt: yazı kutusu + Gönder
        _input.Properties.NullValuePrompt = "Sorunuzu yazın ve Enter'a basın...";
        _input.Dock = DockStyle.Fill;
        _input.KeyDown += (s, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            _ = SendAsync(_input.Text);
        };
        _send = AppTheme.AccentButton("Gönder ➤", (s, e) => _ = SendAsync(_input.Text));
        _send.Dock = DockStyle.Right;
        var inputRow = new Panel { Dock = DockStyle.Bottom, Height = AppTheme.S(50), Padding = AppTheme.P(0, 8, 0, 0) };
        inputRow.Controls.Add(_input);
        inputRow.Controls.Add(_send);

        _messages.Resize += (s, e) => ResizeBubbles();

        Controls.Add(_messages);
        Controls.Add(inputRow);
        Controls.Add(chips);
        Controls.Add(mode);
        if (!compact) Controls.Add(title);

        AddBubble("Merhaba! Uçuşlar, bagaj ve check-in kuralları veya günün özeti hakkında soru sorabilirsiniz.", fromUser: false);
    }

    private const string OfflineText =
        "✦ Çevrimdışı mod: kurallara dayalı cevaplar. Serbest sorular için Ollama'yı kurun veya Claude API anahtarı ekleyin.";

    /// <summary>Ekran açılınca modelin gerçekten çalışıp çalışmadığını kontrol eder ve durumu yazar.</summary>
    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode || !_assistant.UsesModel) return;

        bool available = await _assistant.IsModelAvailableAsync();
        if (IsDisposed) return;
        _mode.Text = available
            ? $"✦ Bağlı: {_assistant.ProviderName}   •   Yolcu adı, pasaport ve kart bilgisi modele gönderilmez."
            : $"⚠ {_assistant.ProviderName} ayarlı ama çalışmıyor (kurulu değil veya kapalı). " +
              "Sorular çevrimdışı modda cevaplanacak.";
        _mode.Appearance.ForeColor = available ? AppTheme.GoldText : AppTheme.Danger;
    }

    /// <summary>Soruyu gönderir; cevap gelene kadar "yazıyor..." balonu gösterir.</summary>
    private async Task SendAsync(string text)
    {
        string question = text.Trim();
        if (question.Length == 0 || _busy) return;

        _busy = true;
        _send.Enabled = false;
        _input.Text = string.Empty;
        AddBubble(question, fromUser: true);
        var typing = AddBubble("✦ yazıyor...", fromUser: false);

        try
        {
            string answer = await _assistant.AskAsync(question, L.Current.NativeName);
            typing.Text = string.IsNullOrWhiteSpace(answer) ? "(boş cevap)" : answer;
        }
        catch (Exception ex)
        {
            typing.Text = "⚠ " + ex.Message;
        }
        finally
        {
            _busy = false;
            _send.Enabled = true;
            ResizeBubbles();
            _messages.ScrollControlIntoView(typing);
            _input.Focus();
        }
    }

    /// <summary>Mesaj balonu ekler. Kullanıcı: sağda mor; asistan: solda, altın kenarlı.</summary>
    private Label AddBubble(string text, bool fromUser)
    {
        var bubble = new Label
        {
            Text = text,
            AutoSize = true,
            Padding = AppTheme.P(14, 10, 14, 10),
            Font = new Font("Segoe UI", 10.5f),
            ForeColor = fromUser ? Color.White : AppTheme.TextPrimary,
            BackColor = fromUser ? AppTheme.Accent : AppTheme.Surface,
            Tag = fromUser,
        };
        if (!fromUser)
            bubble.Paint += (s, e) =>
            {
                using var pen = new Pen(AppTheme.Gold, AppTheme.S(3));
                e.Graphics.DrawLine(pen, 0, 0, 0, bubble.Height);   // solda altın çizgi
            };
        _messages.Controls.Add(bubble);
        ResizeBubble(bubble);
        _messages.ScrollControlIntoView(bubble);
        return bubble;
    }

    private void ResizeBubbles()
    {
        foreach (Label bubble in _messages.Controls.OfType<Label>()) ResizeBubble(bubble);
    }

    /// <summary>Balon en fazla alanın %70'i genişliğinde; kullanıcı balonu sağa yaslanır.</summary>
    private void ResizeBubble(Label bubble)
    {
        int max = Math.Max(AppTheme.S(200), (int)(_messages.ClientSize.Width * 0.7));
        bubble.MaximumSize = new Size(max, 0);
        bool fromUser = bubble.Tag is true;
        int left = fromUser ? Math.Max(0, _messages.ClientSize.Width - bubble.PreferredSize.Width - AppTheme.S(24)) : 0;
        bubble.Margin = new Padding(left, AppTheme.S(6), 0, AppTheme.S(6));
    }
}
