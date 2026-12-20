using AirportApp.Data.Ai;
using AirportApp.Data.Repositories;
using AirportApp.Data.Services;
using AirportApp.Entities;
using AirportApp.Entities.Enums;
using AirportApp.WinForms.Editors;
using AirportApp.WinForms.Forms;
using AirportApp.WinForms.Localization;
using AirportApp.WinForms.Theme;
using DevExpress.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;

namespace AirportApp.WinForms.Modules;

/// <summary>
/// Değerlendirme, şikayet ve öneriler. CrudModule'den türer; ek olarak "Yanıtla" ve
/// "Yapay Zeka ile Özetle" düğmeleri ve ortalama puanlı özet satırı vardır.
/// </summary>
public class FeedbackModule : CrudModule<Feedback>
{
    public FeedbackModule() : base(L.T("menu.feedback"), new FeedbackRepository()) { }

    protected override IEnumerable<(string Field, string Caption)> Columns => new[]
    {
        (nameof(Feedback.Type), "Tür"),
        (nameof(Feedback.Stars), "Puan"),
        (nameof(Feedback.Category), "Kategori"),
        (nameof(Feedback.Subject), "Konu"),
        (nameof(Feedback.SenderName), L.T("col.passenger")),
        (nameof(Feedback.Status), L.T("col.status")),
        (nameof(Feedback.CreatedAt), "Tarih"),
    };

    protected override void CustomizeColumns(GridView view)
    {
        view.Columns[nameof(Feedback.CreatedAt)].SortOrder = ColumnSortOrder.Descending;
        view.RowCellStyle += (s, e) =>
        {
            if (e.Column.FieldName == nameof(Feedback.Stars))
                e.Appearance.ForeColor = AppTheme.GoldText;                       // yıldızlar altın
            else if (e.Column.FieldName == nameof(Feedback.Type) && e.CellValue is FeedbackType.Complaint)
                e.Appearance.ForeColor = AppTheme.Danger;                         // şikayet kırmızı
            else if (e.Column.FieldName == nameof(Feedback.Status) && e.CellValue is FeedbackStatus.New)
                e.Appearance.ForeColor = AppTheme.AccentLight;                    // yeni kayıt mor
        };
    }

    protected override IEnumerable<SimpleButton> ExtraButtons() => new[]
    {
        AppTheme.Button("Yanıtla", (s, e) => Respond()),
        AppTheme.Button("✦ Yapay Zeka ile Özetle", (s, e) => _ = SummarizeAsync()),
    };

    protected override string SummaryText(List<Feedback> items)
    {
        var stats = FeedbackService.Stats(items);
        string average = stats.AverageRating is double avg ? $"★ {avg:0.0} / 5" : "★ -";
        return $"{L.T("common.records", items.Count)}   •   {average}   •   {stats.Complaints} şikayet   •   " +
               $"{stats.Suggestions} öneri   •   {stats.Open} açık kayıt";
    }

    protected override EditFormBase<Feedback> CreateEditor(Feedback entity, bool isNew) =>
        new FeedbackEditForm(entity, isNew);

    private void Respond()
    {
        if (FocusedItem is not Feedback feedback) return;
        using var form = new RespondForm(feedback);
        if (form.ShowDialog(FindForm()) == DialogResult.OK) RefreshData();
    }

    /// <summary>Tüm geri bildirimleri yapay zekaya özetletir (async: pencere donmaz).</summary>
    private async Task SummarizeAsync()
    {
        try
        {
            UseWaitCursor = true;
            var items = Repository.GetAll();
            var assistant = new AssistantService();
            string summary = await assistant.SummarizeFeedbackAsync(items, L.Current.NativeName);
            using var viewer = new TextViewerForm($"Yapay zeka özeti — {assistant.ProviderName}", summary);
            viewer.ShowDialog(FindForm());
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }
}
