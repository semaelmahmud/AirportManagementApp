using System.ComponentModel;
using AirportApp.Data;
using AirportApp.Entities.Common;
using AirportApp.WinForms.Localization;
using AirportApp.WinForms.Theme;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;

namespace AirportApp.WinForms.Editors;

/// <summary>
/// Tüm "Ekle / Düzenle" pencerelerinin ortak atası (generic + abstract).
/// Kaydet/Vazgeç düğmeleri, hata gösterme ve kaydetme akışı burada bir kez yazılır;
/// alt sınıflar sadece kendi alanlarını tanımlar.
/// </summary>
public abstract class EditFormBase<T> : XtraForm where T : BaseEntity
{
    /// <summary>Düzenlenen kayıt.</summary>
    protected T Entity { get; }

    /// <summary>Kaydet'e basılınca çalışacak işlem (Repository.Add veya Repository.Update).</summary>
    /// <remarks>
    /// [DesignerSerializationVisibility(Hidden)]: bu özellik çalışma anında koddan verilir;
    /// Visual Studio'nun form tasarımcısı onu .Designer.cs dosyasına yazmaya çalışmasın.
    /// </remarks>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Action<T>? SaveAction { get; set; }

    private readonly LayoutControl _layout;
    private readonly LabelControl _errorLabel;

    protected EditFormBase(string title, T entity)
    {
        Entity = entity;
        Text = title;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = AppTheme.S(560, 420);

        // DevExpress LayoutControl: etiket + kutu çiftlerini otomatik hizalar.
        _layout = new LayoutControl { Dock = DockStyle.Fill };

        _errorLabel = new LabelControl
        {
            Dock = DockStyle.Bottom,
            Visible = false,
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Padding = AppTheme.P(14, 6, 14, 6),
        };
        _errorLabel.Appearance.ForeColor = AppTheme.Danger;

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = AppTheme.S(60),
            FlowDirection = FlowDirection.RightToLeft,
            Padding = AppTheme.P(10, 12, 10, 10),
        };
        var save = AppTheme.AccentButton(L.T("btn.save"), (s, e) => Save());
        var cancel = AppTheme.Button(L.T("btn.cancel"), (s, e) => DialogResult = DialogResult.Cancel);
        buttons.Controls.Add(save);
        buttons.Controls.Add(cancel);
        AcceptButton = save;     // Enter = Kaydet
        CancelButton = cancel;   // Esc = Vazgeç

        // Sıra önemli: önce Fill, sonra alttakiler eklenir.
        Controls.Add(_layout);
        Controls.Add(_errorLabel);
        Controls.Add(buttons);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        CreateFields();
        ReadFromEntity();
    }

    /// <summary>Alt sınıf: kutuları AddField ile forma ekler.</summary>
    protected abstract void CreateFields();

    /// <summary>Alt sınıf: kayıttaki değerleri kutulara yazar.</summary>
    protected abstract void ReadFromEntity();

    /// <summary>Alt sınıf: kutulardaki değerleri kayda yazar.</summary>
    protected abstract void WriteToEntity();

    /// <summary>Forma "etiket: kutu" satırı ekler.</summary>
    protected void AddField(string caption, Control control) => _layout.Root.AddItem(caption, control);

    private void Save()
    {
        try
        {
            WriteToEntity();

            // 1) Önce varlık sınıfının kendi kuralları (BaseEntity.Validate).
            var errors = Entity.Validate();
            if (errors.Count > 0)
            {
                ShowErrors(errors);
                return;
            }

            // 2) Sonra veritabanına kayıt. Hata olursa pencere açık kalır, kullanıcı düzeltir.
            SaveAction?.Invoke(Entity);
            DialogResult = DialogResult.OK;
        }
        catch (EntityValidationException ex)
        {
            ShowErrors(ex.Errors);
        }
        catch (DataOperationException ex)
        {
            ShowErrors(new[] { ex.Message });
        }
    }

    private void ShowErrors(IEnumerable<string> errors)
    {
        _errorLabel.Text = "• " + string.Join(Environment.NewLine + "• ", errors);
        _errorLabel.Visible = true;
    }
}
