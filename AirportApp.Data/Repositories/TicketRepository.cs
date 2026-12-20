using AirportApp.Entities;
using Microsoft.EntityFrameworkCore;

namespace AirportApp.Data.Repositories;

/// <summary>Biletler: yolcu ve uçuş (havayolu + havalimanları) bilgileriyle birlikte.</summary>
public class TicketRepository : Repository<Ticket>
{
    protected override IQueryable<Ticket> Query(AirportDbContext db) =>
        base.Query(db)
            .Include(t => t.Passenger)
            .Include(t => t.Flight).ThenInclude(f => f.Airline)
            .Include(t => t.Flight).ThenInclude(f => f.DepartureAirport)
            .Include(t => t.Flight).ThenInclude(f => f.ArrivalAirport);

    /// <summary>En yeni satılan bilet en üstte.</summary>
    public override List<Ticket> GetAll()
    {
        using var db = new AirportDbContext();
        return Query(db).OrderByDescending(t => t.PurchasedAt).ToList();
    }
}
