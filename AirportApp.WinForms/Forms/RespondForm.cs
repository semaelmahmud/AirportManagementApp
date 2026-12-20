using AirportApp.Data;
using AirportApp.Data.Services;
using AirportApp.Entities;
using AirportApp.WinForms.Common;
using AirportApp.WinForms.Theme;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;

namespace AirportApp.WinForms.Forms;

/// <summary>Geri bildirimi yanıtlama penceresi: mesajı gösterir, yanıt yazılır.</summary>
public class RespondForm : XtraForm
{
    private readonly FeedbackService _service = new();
    private readonly int _feedbackId;
    private readonly MemoEdit _response = new() { Height = AppTheme.S(160) };
    private readonly CheckEdit _resolve = new() { Text = "Çözüldü olarak işaretle", Checked = true };
    private readonly LabelControl _error = new() { AutoSizeMode = LabelAutoSizeMode.Vertical, Visible = false };

    public RespondForm(Feedback feedback)
    {
        _feedbackId = feedback.Id;
        Text = "Yanıtla";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = AppTheme.S(620, 560);

        var original = new LabelControl
        {
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            AllowHtmlString = true,
            Text = $"<b>{EnumText.Of(feedback.Type)}</b>  {feedback.Stars}   •   {feedback.SenderName}<br>" +
                   $"<b>{feedback.Subject}</b><br>{feedback.Message}",
        };
        _response.Text = feedback.Response ?? "";
        _response.Properties.MaxLength = 2000;
        _error.Appearance.ForeColor = AppTheme.Danger;

        var layout = new LayoutControl { Dock = DockStyle.Fill };
        AddRow(layout, original);
        layout.Root.AddItem("Yanıt", _response);
        AddRow(layout, _resolve);
        AddRow(layout, _error);

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = AppTheme.S(60), FlowDirection = FlowDirection.RightToLeft, Padding = AppTheme.P(10, 12, 10, 10) };
        var save = AppTheme.AccentButton("Gönder", (s, e) => Save());
        var cancel = AppTheme.Button("Vazgeç", (s, e) => DialogResult = DialogResult.Cancel);
        buttons.Controls.Add(save);
        buttons.Controls.Add(cancel);
        CancelButton = cancel;

        Controls.Add(layout);
        Controls.Add(buttons);
    }

    private static void AddRow(LayoutControl layout, Control control)
    {
        var item = layout.Root.AddItem("", control);
        item.TextVisible = false;
    }

    private void Save()
    {
        try
        {
            _service.Respond(_feedbackId, _response.Text, Session.Username, _resolve.Checked);
            DialogResult = DialogResult.OK;
        }
        catch (BusinessRuleException ex)
        {
            _error.Text = ex.Message;
            _error.Visible = true;
        }
    }
}
