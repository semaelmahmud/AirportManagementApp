using AirportApp.WinForms.Theme;
using DevExpress.XtraEditors;

namespace AirportApp.WinForms.Forms;

/// <summary>Uzun bir metni (örnek: yapay zeka özeti) okunabilir bir pencerede gösterir.</summary>
public class TextViewerForm : XtraForm
{
    public TextViewerForm(string title, string text)
    {
        Text = title;
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        ClientSize = AppTheme.S(720, 560);

        var memo = new MemoEdit { Dock = DockStyle.Fill, Text = text.Replace("\n", Environment.NewLine) };
        memo.Properties.ReadOnly = true;
        memo.Properties.Appearance.Font = new Font("Segoe UI", 11f);
        memo.Properties.Appearance.Options.UseFont = true;

        var close = AppTheme.AccentButton("Kapat", (s, e) => Close());
        var bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = AppTheme.S(60), FlowDirection = FlowDirection.RightToLeft, Padding = AppTheme.P(10, 12, 10, 10) };
        bottom.Controls.Add(close);

        Controls.Add(memo);
        Controls.Add(bottom);
    }
}
