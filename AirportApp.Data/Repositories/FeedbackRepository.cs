using AirportApp.Entities;
using Microsoft.EntityFrameworkCore;

namespace AirportApp.Data.Repositories;

/// <summary>Geri bildirimler: yolcu bilgisiyle, en yenisi üstte.</summary>
public class FeedbackRepository : Repository<Feedback>
{
    protected override IQueryable<Feedback> Query(AirportDbContext db) =>
        base.Query(db).Include(f => f.Passenger);

    public override List<Feedback> GetAll()
    {
        using var db = new AirportDbContext();
        return Query(db).OrderByDescending(f => f.CreatedAt).ToList();
    }
}
