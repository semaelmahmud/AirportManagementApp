using AirportApp.WinForms.Theme;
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
        view.GroupPanelText = "Gruplamak için bir sütun başlığını buraya sürükleyin";
        view.OptionsFind.AlwaysVisible = true;                  // üstte arama kutusu
        view.OptionsFind.FindNullPrompt = "Ara...";
        view.OptionsSelection.EnableAppearanceFocusedCell = false;
        view.OptionsDetail.EnableMasterViewMode = false;        // alt tablo (detay) gösterme
        view.OptionsView.ShowIndicator = false;
        view.RowHeight = AppTheme.S(30);
        view.CustomColumnDisplayText += OnCustomColumnDisplayText;
    }

    /// <summary>Hücredeki değerin ekranda nasıl yazılacağını belirler.</summary>
    private static void OnCustomColumnDisplayText(object sender, CustomColumnDisplayTextEventArgs e)
    {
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
