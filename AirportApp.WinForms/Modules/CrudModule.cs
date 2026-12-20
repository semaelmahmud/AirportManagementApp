using AirportApp.Data;
using AirportApp.Data.Repositories;
using AirportApp.Entities.Common;
using AirportApp.WinForms.Common;
using AirportApp.WinForms.Editors;
using AirportApp.WinForms.Theme;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace AirportApp.WinForms.Modules;

/// <summary>
/// Tüm CRUD (Ekle-Listele-Düzenle-Sil) ekranlarının ortak atası.
/// Generic (T) + abstract: tablo, düğmeler ve akış bir kez yazılır; her ekran
/// (Havalimanları, Havayolları...) sadece sütunlarını ve düzenleme penceresini belirtir.
/// "where T : BaseEntity, new()": T bir varlık olmalı ve "new T()" ile oluşturulabilmeli.
/// </summary>
public abstract class CrudModule<T> : XtraUserControl where T : BaseEntity, new()
{
    protected readonly IRepository<T> Repository;
    protected readonly GridControl Grid;
    protected readonly GridView View;
    private readonly LabelControl _countLabel;

    protected CrudModule(string title, IRepository<T> repository)
    {
        Repository = repository;
        Dock = DockStyle.Fill;
        Padding = AppTheme.P(20, 12, 20, 12);

        // --- DevExpress tablo ---
        Grid = new GridControl { Dock = DockStyle.Fill };
        View = new GridView(Grid);
        Grid.MainView = View;
        GridHelper.Configure(View);
        View.DoubleClick += (s, e) =>
        {
            // Çift tıklanan yer bir satırsa o kaydı düzenle.
            var hit = View.CalcHitInfo(Grid.PointToClient(MousePosition));
            if (hit.InRow) EditSelected();
        };

        // --- Üst kısım: başlık + düğmeler ---
        var header = new Panel { Dock = DockStyle.Top, Height = AppTheme.S(64) };
        var titleLabel = new LabelControl { Text = title, Dock = DockStyle.Left, AutoSizeMode = LabelAutoSizeMode.Horizontal };
        titleLabel.Appearance.Font = new Font("Segoe UI Semibold", 18f);
        titleLabel.Appearance.ForeColor = AppTheme.TextLight;

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            WrapContents = false,
            FlowDirection = FlowDirection.RightToLeft,   // ilk eklenen en sağda
            Padding = AppTheme.P(0, 12, 0, 0),
        };
        buttons.Controls.Add(AppTheme.AccentButton("+ Yeni", (s, e) => AddNew()));
        buttons.Controls.Add(AppTheme.Button("Düzenle", (s, e) => EditSelected()));
        buttons.Controls.Add(AppTheme.Button("Sil", (s, e) => DeleteSelected()));
        buttons.Controls.Add(AppTheme.Button("Yenile", (s, e) => RefreshData()));
        header.Controls.Add(titleLabel);
        header.Controls.Add(buttons);

        // --- Alt kısım: kayıt sayısı ---
        _countLabel = new LabelControl { Dock = DockStyle.Bottom, Padding = AppTheme.P(2, 8, 0, 0) };
        _countLabel.Appearance.ForeColor = AppTheme.TextMuted;

        Controls.Add(Grid);
        Controls.Add(header);
        Controls.Add(_countLabel);
    }

    /// <summary>Tabloda gösterilecek sütunlar: (özellik adı, başlık).</summary>
    protected abstract IEnumerable<(string Field, string Caption)> Columns { get; }

    /// <summary>Kayıt için düzenleme penceresini oluşturur.</summary>
    protected abstract EditFormBase<T> CreateEditor(T entity, bool isNew);

    /// <summary>İsteğe bağlı: sütun genişliği, sıralama, biçim gibi ayarlar.</summary>
    protected virtual void CustomizeColumns(GridView view) { }

    /// <summary>Tablonun verisi. Varsayılan: tüm kayıtlar.</summary>
    protected virtual List<T> LoadItems() => Repository.GetAll();

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!DesignMode) RefreshData();
    }

    /// <summary>Verileri veritabanından yeniden okur.</summary>
    public void RefreshData()
    {
        try
        {
            if (View.Columns.Count == 0)   // sütunlar sadece ilk seferde oluşturulur
            {
                foreach (var (field, caption) in Columns)
                    View.Columns.AddVisible(field, caption);
                CustomizeColumns(View);
            }

            var items = LoadItems();
            Grid.DataSource = items;
            _countLabel.Text = $"{items.Count} kayıt";
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private T? SelectedItem => View.GetFocusedRow() as T;

    private void AddNew()
    {
        var entity = new T();
        using var editor = CreateEditor(entity, isNew: true);
        editor.SaveAction = Repository.Add;
        if (editor.ShowDialog(FindForm()) == DialogResult.OK)
            RefreshData();
    }

    private void EditSelected()
    {
        if (SelectedItem is not T selected) return;
        try
        {
            // Kaydı veritabanından taze oku: Vazgeç'e basılırsa tablodaki satır bozulmaz.
            var entity = Repository.GetById(selected.Id);
            if (entity is null)
            {
                RefreshData();   // kayıt başka biri tarafından silinmiş
                return;
            }
            using var editor = CreateEditor(entity, isNew: false);
            editor.SaveAction = Repository.Update;
            if (editor.ShowDialog(FindForm()) == DialogResult.OK)
                RefreshData();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void DeleteSelected()
    {
        if (SelectedItem is not T selected) return;

        var answer = XtraMessageBox.Show(FindForm(),
            $"\"{selected.DisplayName}\" kaydı silinsin mi?",
            "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes) return;

        try
        {
            Repository.Delete(selected.Id);
            RefreshData();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    /// <summary>Hata türüne göre anlaşılır mesaj gösterir.</summary>
    protected void ShowError(Exception ex)
    {
        string message = ex switch
        {
            EntityValidationException v => string.Join(Environment.NewLine, v.Errors),
            DataOperationException d => d.Message,
            _ => "Beklenmeyen bir hata oluştu:" + Environment.NewLine + ex.Message
        };
        XtraMessageBox.Show(FindForm(), message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
