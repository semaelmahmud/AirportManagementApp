using AirportApp.WinForms.Localization;
using AirportApp.WinForms.Theme;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

namespace AirportApp.WinForms.Common;

/// <summary>Tüm tablolarda (GridControl) ortak kullanılan ayarlar.</summary>
public static class GridHelper
{
    public static void Configure(GridView view)
    {
        view.OptionsBehavior.Editable = false;                  // hücreler doğrudan düzenlenmez, form açılır
        view.OptionsView.ShowGroupPanel = true;                 // sütuna göre gruplama
        view.GroupPanelText = L.T("common.groupPanel");
        view.OptionsFind.AlwaysVisible = true;                  // üstte arama kutusu
        view.OptionsFind.FindNullPrompt = L.T("common.search");
        view.OptionsSelection.EnableAppearanceFocusedCell = false;
        view.OptionsDetail.EnableMasterViewMode = false;        // alt tablo (detay) gösterme
        view.OptionsView.ShowIndicator = false;
        view.RowHeight = AppTheme.S(30);
        view.CustomColumnDisplayText += OnCustomColumnDisplayText;
    }

    private const string MoneyTag = "money";

    /// <summary>Sütunu "para" olarak işaretler: TL değerleri seçili para biriminde gösterilir.</summary>
    public static void MarkAsMoney(GridColumn column) => column.Tag = MoneyTag;

    /// <summary>Hücredeki değerin ekranda nasıl yazılacağını belirler.</summary>
    private static void OnCustomColumnDisplayText(object sender, CustomColumnDisplayTextEventArgs e)
    {
        if (e.Column?.Tag is MoneyTag && e.Value is decimal amount)
        {
            e.DisplayText = Money.Format(amount);   // ₺ → seçili para birimi
            return;
        }
        switch (e.Value)
        {
            case Enum value:
                e.DisplayText = EnumText.Of(value);            // Scheduled → Planlandı
                break;
            case DateTime date:
                e.DisplayText = date.TimeOfDay == TimeSpan.Zero
                    ? date.ToString("dd.MM.yyyy")               // sadece tarih
                    : date.ToString("dd.MM.yyyy HH:mm");        // tarih + saat
                break;
        }
    }
}
