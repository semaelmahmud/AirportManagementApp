using AirportApp.Data.Repositories;
using AirportApp.Entities;
using AirportApp.Entities.Enums;
using AirportApp.WinForms.Common;
using AirportApp.WinForms.Theme;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace AirportApp.WinForms.Editors;

/// <summary>Değerlendirme / şikayet / öneri kaydetme penceresi.</summary>
public class FeedbackEditForm : EditFormBase<Feedback>
{
    private static readonly string[] Categories =
        { "Check-in", "Bagaj", "Personel", "Rötar", "Güvenlik", "Temizlik", "Yeme-İçme", "Diğer" };

    /// <summary>Puan seçeneği: 5 → "★★★★★ (5)".</summary>
    public record RatingOption(int Value, string Text);

    private readonly LookUpEdit _type = new();
    private readonly LookUpEdit _rating = new();
    private readonly ComboBoxEdit _category = new();
    private readonly LookUpEdit _passenger = new();
    private readonly TextEdit _contactName = new();
    private readonly TextEdit _subject = new();
    private readonly MemoEdit _message = new() { Height = AppTheme.S(140) };

    public FeedbackEditForm(Feedback feedback, bool isNew)
        : base(isNew ? "Yeni Geri Bildirim" : "Geri Bildirimi Düzenle", feedback)
    {
        ClientSize = AppTheme.S(620, 640);
        EditorHelper.SetupEnum<FeedbackType>(_type);
        var ratings = Enumerable.Range(1, Feedback.MaxRating).Reverse()
            .Select(r => new RatingOption(r, $"{new string('★', r)}{new string('☆', Feedback.MaxRating - r)}  ({r})")).ToList();
        EditorHelper.SetupLookUp(_rating, ratings, nameof(RatingOption.Value), nameof(RatingOption.Text));
        _category.Properties.Items.AddRange(Categories);
        _category.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;

        var passengers = new Repository<Passenger>().GetAll().OrderBy(p => p.FirstName).ToList();
        EditorHelper.SetupLookUp(_passenger, passengers, nameof(Passenger.Id), nameof(Passenger.FullName));
        _passenger.Properties.NullText = "(kayıtlı değil)";
        _contactName.Properties.MaxLength = 100;
        _subject.Properties.MaxLength = 150;
        _message.Properties.MaxLength = 2000;

        // Değerlendirme değilse puan kutusu kapalı.
        _type.EditValueChanged += (s, e) => _rating.Enabled = _type.EditValue is FeedbackType.Review;
    }

    protected override void CreateFields()
    {
        AddField("Tür", _type);
        AddField("Puan", _rating);
        AddField("Kategori", _category);
        AddField("Yolcu", _passenger);
        AddField("Gönderen (kayıtsız)", _contactName);
        AddField("Konu", _subject);
        AddField("Mesaj", _message);
    }

    protected override void ReadFromEntity()
    {
        _type.EditValue = Entity.Type;
        _rating.EditValue = Entity.Rating;
        _category.Text = Entity.Category ?? "";
        _passenger.EditValue = Entity.PassengerId;
        _contactName.Text = Entity.ContactName ?? "";
        _subject.Text = Entity.Subject;
        _message.Text = Entity.Message;
        _rating.Enabled = Entity.Type == FeedbackType.Review;
    }

    protected override void WriteToEntity()
    {
        Entity.Type = _type.EditValue is FeedbackType type ? type : FeedbackType.Review;
        Entity.Rating = Entity.Type == FeedbackType.Review && _rating.EditValue is int rating ? rating : null;
        Entity.Category = string.IsNullOrWhiteSpace(_category.Text) ? null : _category.Text;
        Entity.PassengerId = _passenger.EditValue is int id ? id : null;
        Entity.ContactName = string.IsNullOrWhiteSpace(_contactName.Text) ? null : _contactName.Text.Trim();
        Entity.Subject = _subject.Text.Trim();
        Entity.Message = _message.Text.Trim();
    }
}
