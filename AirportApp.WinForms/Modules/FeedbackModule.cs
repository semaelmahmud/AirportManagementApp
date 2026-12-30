using AirportApp.Data.Ai;
using AirportApp.Data.Ml;
using AirportApp.Data.Repositories;
using AirportApp.Data.Services;
using AirportApp.Entities;
using AirportApp.Entities.Enums;
using AirportApp.WinForms.Common;
using AirportApp.WinForms.Editors;
using AirportApp.WinForms.Forms;
using AirportApp.WinForms.Localization;
using AirportApp.WinForms.Theme;
using DevExpress.Data;
using DevExpress.XtraGrid.Views.Base;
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

    private const string MlColumn = "MlSentiment";

    protected override void CustomizeColumns(GridView view)
    {
        view.Columns[nameof(Feedback.CreatedAt)].SortOrder = ColumnSortOrder.Descending;

        // Veritabanında olmayan, ML.NET'in her satır için hesapladığı sütun ("unbound column").
        var ml = view.Columns.AddVisible(MlColumn, "Duygu (ML)");
        ml.UnboundType = UnboundColumnType.String;
        ml.VisibleIndex = 2;
        view.CustomUnboundColumnData += OnMlColumnData;
        view.RowCellStyle += (s, e) =>
        {
            if (e.Column.FieldName == MlColumn && e.CellValue is string mood)
                e.Appearance.ForeColor = mood.StartsWith("✓") ? Color.FromArgb(76, 175, 80)        // olumlu yeşil
                                       : mood.StartsWith("✗") ? AppTheme.Danger : AppTheme.TextMuted;
            else if (e.Column.FieldName == nameof(Feedback.Stars))
                e.Appearance.ForeColor = AppTheme.GoldText;                       // yıldızlar altın
            else if (e.Column.FieldName == nameof(Feedback.Type) && e.CellValue is FeedbackType.Complaint)
                e.Appearance.ForeColor = AppTheme.Danger;                         // şikayet kırmızı
            else if (e.Column.FieldName == nameof(Feedback.Status) && e.CellValue is FeedbackStatus.New)
                e.Appearance.ForeColor = AppTheme.AccentLight;                    // yeni kayıt mor
        };
    }

    /// <summary>ML sütununun değeri: satırdaki geri bildirimin konusu + mesajı modele verilir.</summary>
    private static void OnMlColumnData(object sender, CustomColumnDataEventArgs e)
    {
        if (e.Column.FieldName != MlColumn || !e.IsGetData || e.Row is not Feedback feedback) return;
        var analysis = FeedbackAnalyzer.Instance.Analyze($"{feedback.Subject}. {feedback.Message}");
        string symbol = analysis.Sentiment switch { TrainingData.Positive => "✓", TrainingData.Negative => "✗", _ => "•" };
        e.Value = $"{symbol} {L.T("ml." + analysis.Sentiment)}  %{analysis.SentimentConfidence * 100:0}";
    }

    protected override IEnumerable<SimpleButton> ExtraButtons()
    {
        // Yetki: şikayet/öneri/değerlendirmelere sadece yönetici yanıt verir.
        if (Session.IsAdmin) yield return AppTheme.Button("Yanıtla", (s, e) => Respond());
        yield return AppTheme.Button("ML Modeli", (s, e) => ShowModelInfo());
        yield return AppTheme.Button("✦ Yapay Zeka ile Özetle", (s, e) => _ = SummarizeAsync());
    }

    protected override string SummaryText(List<Feedback> items)
    {
        var stats = FeedbackService.Stats(items);
        string average = stats.AverageRating is double avg ? $"★ {avg:0.0} / 5" : "★ -";
        int negative = items.Count(f => FeedbackAnalyzer.Instance.Analyze($"{f.Subject}. {f.Message}").Sentiment == TrainingData.Negative);
        return $"{L.T("common.records", items.Count)}   •   {average}   •   {stats.Complaints} şikayet   •   " +
               $"{stats.Suggestions} öneri   •   {stats.Open} açık kayıt   •   ML: {negative} olumsuz";
    }

    protected override EditFormBase<Feedback> CreateEditor(Feedback entity, bool isNew) =>
        new FeedbackEditForm(entity, isNew);

    /// <summary>ML.NET modellerinin nasıl eğitildiğini ve doğruluğunu gösterir (sunum ve rapor için).</summary>
    private void ShowModelInfo()
    {
        var analyzer = FeedbackAnalyzer.Instance;
        string text =
            "ML.NET (Microsoft.ML) — uygulama içinde çalışan makine öğrenmesi\n\n" +
            $"• Eğitim verisi: {analyzer.SampleCount} örnek geri bildirim cümlesi (AirportApp.Data/Ml/TrainingData.cs)\n" +
            "• Özellik çıkarımı: FeaturizeText (kelime ve harf grupları → sayı vektörü)\n" +
            "• Algoritma: SdcaMaximumEntropy (çok sınıflı sınıflandırma)\n\n" +
            $"1) Duygu analizi (Olumlu / Olumsuz / Nötr)\n   5 katlı çapraz doğrulama doğruluğu: %{analyzer.SentimentAccuracy * 100:0}\n\n" +
            $"2) Konu sınıflandırma (8 kategori)\n   5 katlı çapraz doğrulama doğruluğu: %{analyzer.CategoryAccuracy * 100:0}\n\n" +
            "Not: Eğitim verisi küçük olduğu için doğruluk sınırlıdır; daha fazla örnekle artar.\n" +
            "İnternet veya API anahtarı gerekmez; model her açılışta bilgisayarda eğitilir.";
        using var viewer = new TextViewerForm("ML.NET Modeli", text);
        viewer.ShowDialog(FindForm());
    }

    private void Respond()
    {
        if (!Session.IsAdmin) return;   // kod tarafında da kontrol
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
