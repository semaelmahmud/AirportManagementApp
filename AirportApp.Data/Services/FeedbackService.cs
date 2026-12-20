using AirportApp.Entities;
using AirportApp.Entities.Enums;

namespace AirportApp.Data.Services;

/// <summary>Geri bildirim özeti: ortalama puan ve türlere göre sayılar.</summary>
public record FeedbackStats(double? AverageRating, int Reviews, int Complaints, int Suggestions, int Open);

/// <summary>Geri bildirimleri yanıtlama ve özetleme.</summary>
public class FeedbackService
{
    public void Respond(int feedbackId, string response, string? respondedBy, bool resolve)
    {
        using var db = new AirportDbContext();
        Feedback feedback = db.Feedbacks.Find(feedbackId) ?? throw new BusinessRuleException("Kayıt bulunamadı.");
        try { feedback.Respond(response, respondedBy, resolve); }
        catch (InvalidOperationException ex) { throw new BusinessRuleException(ex.Message, ex); }
        db.SaveChanges();
    }

    public static FeedbackStats Stats(IReadOnlyCollection<Feedback> items)
    {
        var ratings = items.Where(f => f.Rating.HasValue).Select(f => f.Rating!.Value).ToList();
        return new FeedbackStats(
            ratings.Count > 0 ? ratings.Average() : null,
            items.Count(f => f.Type == FeedbackType.Review),
            items.Count(f => f.Type == FeedbackType.Complaint),
            items.Count(f => f.Type == FeedbackType.Suggestion),
            items.Count(f => f.Status != FeedbackStatus.Resolved));
    }
}
