using AirportApp.Entities;
using Microsoft.EntityFrameworkCore;

namespace AirportApp.Data.Repositories;

/// <summary>Bagajlar: bilet, yolcu ve uçuş bilgileriyle birlikte.</summary>
public class BaggageRepository : Repository<Baggage>
{
    protected override IQueryable<Baggage> Query(AirportDbContext db) =>
        base.Query(db)
            .Include(b => b.Ticket).ThenInclude(t => t.Passenger)
            .Include(b => b.Ticket).ThenInclude(t => t.Flight).ThenInclude(f => f.DepartureAirport)
            .Include(b => b.Ticket).ThenInclude(t => t.Flight).ThenInclude(f => f.ArrivalAirport);

    /// <summary>Bir bilete ait bagajlar.</summary>
    public List<Baggage> GetByTicket(int ticketId)
    {
        using var db = new AirportDbContext();
        return Query(db).Where(b => b.TicketId == ticketId).ToList();
    }

    /// <summary>En yeni bagaj en üstte.</summary>
    public override List<Baggage> GetAll()
    {
        using var db = new AirportDbContext();
        return Query(db).OrderByDescending(b => b.CreatedAt).ToList();
    }
}
