using AirportApp.Data.Services;
using DevExpress.XtraEditors;
using DevExpress.XtraReports.UI;

namespace AirportApp.WinForms.Reports;

/// <summary>Raporları önizleme penceresinde açar veya PDF olarak kaydeder.</summary>
public static class ReportViewer
{
    /// <summary>
    /// Raporu DevExpress önizleme penceresinde gösterir. Bu pencerede yazdırma,
    /// PDF/Excel/Word'e aktarma düğmeleri hazır gelir.
    /// </summary>
    public static void Preview(XtraReport report)
    {
        using var tool = new ReportPrintTool(report);
        tool.ShowPreviewDialog();
    }

    /// <summary>Bir biletin e-biletini önizler.</summary>
    public static void ShowETicket(IWin32Window? owner, int ticketId)
    {
        var ticket = new ReportService().GetTicketForPrint(ticketId);
        if (ticket is null)
        {
            XtraMessageBox.Show(owner, "Bilet bulunamadı.", "E-Bilet", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        using var report = new ETicketReport(ticket);
        Preview(report);
    }

    /// <summary>Raporu kullanıcının seçtiği yere PDF olarak kaydeder.</summary>
    public static void SavePdf(IWin32Window? owner, XtraReport report, string suggestedName)
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "PDF dosyası (*.pdf)|*.pdf",
            FileName = suggestedName + ".pdf",
        };
        if (dialog.ShowDialog(owner) != DialogResult.OK) return;

        report.ExportToPdf(dialog.FileName);
        XtraMessageBox.Show(owner, "PDF kaydedildi:" + Environment.NewLine + dialog.FileName, "PDF",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
