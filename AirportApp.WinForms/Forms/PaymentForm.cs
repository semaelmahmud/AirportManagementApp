using AirportApp.Data;
using AirportApp.Data.Services;
using AirportApp.Entities;
using AirportApp.Entities.Enums;
using AirportApp.Entities.Rules;
using AirportApp.WinForms.Common;
using AirportApp.WinForms.Theme;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;

namespace AirportApp.WinForms.Forms;

/// <summary>
/// Ödeme penceresi: kart veya nakit. Kart bilgisi sadece bu pencere açıkken bellekte durur;
/// pencere kapanınca kutular temizlenir. Veritabanına sadece son 4 hane yazılır.
/// </summary>
public class PaymentForm : XtraForm
{
    private readonly PaymentService _payments = new();
    private readonly int _ticketId;

    private readonly RadioGroup _method = new();
    private readonly TextEdit _holder = new();
    private readonly TextEdit _number = new();
    private readonly LabelControl _brand = new();
    private readonly TextEdit _expiry = new();
    private readonly TextEdit _cvv = new();
    private readonly LabelControl _message = new() { AutoSizeMode = LabelAutoSizeMode.Vertical, Visible = false };
    private readonly SimpleButton _payButton;
    private bool _formatting;   // kart numarası biçimlenirken olayın kendini tekrar tetiklemesini engeller

    /// <summary>Başarılı ödeme kaydı.</summary>
    public Payment? Result { get; private set; }

    public PaymentForm(int ticketId, string description, decimal amount)
    {
        _ticketId = ticketId;
        Text = "Ödeme";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = AppTheme.S(560, 720);

        // Üst: tutar
        var header = new Panel { Dock = DockStyle.Top, Height = AppTheme.S(110), BackColor = AppTheme.Navy, Padding = AppTheme.P(24, 14, 24, 10) };
        var amountLabel = new Label
        {
            Text = $"{amount:#,##0.00} ₺", Dock = DockStyle.Top, Height = AppTheme.S(50),   // ödeme her zaman TL
            ForeColor = AppTheme.AccentLight, Font = new Font("Segoe UI Semibold", 22f),
        };
        var descriptionLabel = new Label
        {
            Text = Money.Currency == "TRY" ? description : $"{description}   •   ≈ {Money.Format(amount)}",
            Dock = DockStyle.Top, Height = AppTheme.S(30),
            ForeColor = AppTheme.TextMuted, Font = new Font("Segoe UI", 10f),
        };
        header.Controls.Add(descriptionLabel);
        header.Controls.Add(amountLabel);

        // Ödeme yöntemi
        _method.Properties.Items.Add(new RadioGroupItem(PaymentMethod.Card, "Kredi / Banka Kartı"));
        _method.Properties.Items.Add(new RadioGroupItem(PaymentMethod.Cash, "Nakit (gişe)"));
        _method.EditValue = PaymentMethod.Card;
        _method.Height = AppTheme.S(40);
        _method.EditValueChanged += (s, e) => UpdateCardFields();

        // Kart alanları
        _holder.Properties.MaxLength = 60;
        _holder.Properties.CharacterCasing = CharacterCasing.Upper;
        _holder.Properties.NullValuePrompt = "KARTTAKİ AD SOYAD";
        _number.Properties.MaxLength = 23;   // 19 rakam + boşluklar
        _number.Properties.NullValuePrompt = "0000 0000 0000 0000";
        _number.EditValueChanged += (s, e) => FormatCardNumber();
        _brand.Appearance.ForeColor = AppTheme.AccentLight;
        _expiry.Properties.MaxLength = 5;
        _expiry.Properties.NullValuePrompt = "AA/YY";
        _cvv.Properties.MaxLength = 4;
        _cvv.Properties.UseSystemPasswordChar = true;   // CVV ekranda görünmez
        _cvv.Properties.NullValuePrompt = "CVV";

        var note = new LabelControl
        {
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Text = $"Ödeme sağlayıcısı: {_payments.ProviderName}. Kart numarasının yalnızca son 4 hanesi " +
                   "kaydedilir, CVV hiçbir yerde saklanmaz. Test kartı: 4111 1111 1111 1111 (herhangi bir " +
                   "ileri tarih ve CVV). Ret senaryosu: 4000 0000 0000 0002.",
        };
        note.Appearance.ForeColor = AppTheme.TextMuted;
        _message.Appearance.ForeColor = AppTheme.Danger;

        _payButton = AppTheme.AccentButton("Ödemeyi Tamamla", (s, e) => Pay());
        var cancelButton = AppTheme.Button("Vazgeç", (s, e) => DialogResult = DialogResult.Cancel);
        AcceptButton = _payButton;
        CancelButton = cancelButton;

        var layout = new LayoutControl { Dock = DockStyle.Fill };
        AddRow(layout, _method);
        layout.Root.AddItem("Kart Sahibi", _holder);
        layout.Root.AddItem("Kart No", _number);
        AddRow(layout, _brand);
        layout.Root.AddItem("Son Kullanma", _expiry);
        layout.Root.AddItem("CVV", _cvv);
        AddRow(layout, note);
        AddRow(layout, _message);

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom, Height = AppTheme.S(60),
            FlowDirection = FlowDirection.RightToLeft, Padding = AppTheme.P(10, 12, 10, 10),
        };
        buttons.Controls.Add(_payButton);
        buttons.Controls.Add(cancelButton);

        Controls.Add(layout);
        Controls.Add(buttons);
        Controls.Add(new Panel { Dock = DockStyle.Top, Height = AppTheme.S(3), BackColor = AppTheme.Accent });
        Controls.Add(header);
    }

    /// <summary>Pencereyi açar; ödeme başarılıysa true döner.</summary>
    public static bool ShowFor(IWin32Window? owner, int ticketId, string description, decimal amount)
    {
        using var form = new PaymentForm(ticketId, description, amount);
        return form.ShowDialog(owner) == DialogResult.OK;
    }

    private static void AddRow(LayoutControl layout, Control control)
    {
        var item = layout.Root.AddItem("", control);
        item.TextVisible = false;
    }

    private bool IsCard => _method.EditValue is PaymentMethod.Card;

    private void UpdateCardFields()
    {
        foreach (var box in new[] { _holder, _number, _expiry, _cvv })
            box.Enabled = IsCard;
        _payButton.Text = IsCard ? "Ödemeyi Tamamla" : "Nakit Alındı";
    }

    /// <summary>Kart numarasını 4'lü gruplar halinde yazar ve markayı gösterir.</summary>
    private void FormatCardNumber()
    {
        if (_formatting) return;
        _formatting = true;

        string digits = CardValidator.Digits(_number.Text);
        if (digits.Length > 19) digits = digits[..19];
        string grouped = string.Join(" ", Enumerable.Range(0, (digits.Length + 3) / 4)
            .Select(i => digits.Substring(i * 4, Math.Min(4, digits.Length - i * 4))));
        if (grouped != _number.Text)
        {
            _number.Text = grouped;
            _number.SelectionStart = grouped.Length;   // imleç sona
        }
        _brand.Text = digits.Length >= 2 ? CardValidator.Brand(digits) : string.Empty;

        _formatting = false;
    }

    private void Pay()
    {
        _message.Visible = false;
        try
        {
            Cursor = Cursors.WaitCursor;
            if (IsCard)
            {
                if (!TryParseExpiry(_expiry.Text, out int month, out int year))
                {
                    ShowError("Son kullanma tarihini AA/YY biçiminde girin (örnek: 08/29).");
                    return;
                }
                var card = new CardInfo(_holder.Text, _number.Text, month, year, _cvv.Text);
                Result = _payments.PayByCard(_ticketId, card, Session.Username);
            }
            else
            {
                Result = _payments.PayCash(_ticketId, Session.Username);
            }
            DialogResult = DialogResult.OK;
        }
        catch (BusinessRuleException ex)
        {
            ShowError(ex.Message);
        }
        catch (EntityValidationException ex)
        {
            ShowError(string.Join(Environment.NewLine, ex.Errors));
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private static bool TryParseExpiry(string text, out int month, out int year)
    {
        month = year = 0;
        string[] parts = text.Split('/');
        return parts.Length == 2 && int.TryParse(parts[0], out month) && int.TryParse(parts[1], out year);
    }

    private void ShowError(string message)
    {
        _message.Text = message;
        _message.Visible = true;
    }

    /// <summary>Pencere kapanırken kart bilgisini bellekten/ekrandan temizle.</summary>
    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _number.Text = string.Empty;
        _cvv.Text = string.Empty;
        _expiry.Text = string.Empty;
        base.OnFormClosed(e);
    }
}
