using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace AirportApp.WinForms.Common;

/// <summary>DevExpress düzenleme kutularının ortak ayarları.</summary>
public static class EditorHelper
{
    /// <summary>
    /// Açılır seçim listesi (LookUpEdit). Ekranda displayMember görünür,
    /// arka planda valueMember (genellikle Id) saklanır.
    /// </summary>
    public static void SetupLookUp(LookUpEdit edit, object dataSource, string valueMember, string displayMember)
    {
        edit.Properties.DataSource = dataSource;
        edit.Properties.ValueMember = valueMember;
        edit.Properties.DisplayMember = displayMember;
        edit.Properties.Columns.Clear();
        edit.Properties.Columns.Add(new LookUpColumnInfo(displayMember, ""));
        edit.Properties.ShowHeader = false;
        edit.Properties.ShowFooter = false;
        edit.Properties.NullText = "Seçiniz...";
        edit.Properties.SearchMode = SearchMode.AutoFilter;   // yazarak arama
    }

    /// <summary>Enum için açılır liste (Türkçe metinlerle).</summary>
    public static void SetupEnum<TEnum>(LookUpEdit edit) where TEnum : struct, Enum =>
        SetupLookUp(edit, EnumText.Items<TEnum>(), nameof(EnumItem.Value), nameof(EnumItem.Text));

    /// <summary>Tarih kutusu. withTime: saat de girilebilir.</summary>
    public static void SetupDate(DateEdit edit, bool withTime)
    {
        string format = withTime ? "dd.MM.yyyy HH:mm" : "dd.MM.yyyy";
        edit.Properties.DisplayFormat.FormatType = FormatType.DateTime;
        edit.Properties.DisplayFormat.FormatString = format;
        edit.Properties.EditFormat.FormatType = FormatType.DateTime;
        edit.Properties.EditFormat.FormatString = format;
        edit.Properties.Mask.EditMask = format;
        edit.Properties.Mask.UseMaskAsDisplayFormat = true;
        if (withTime) edit.Properties.CalendarTimeEditing = DefaultBoolean.True;
    }
}
