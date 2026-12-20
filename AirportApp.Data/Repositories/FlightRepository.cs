using AirportApp.Entities;
using AirportApp.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace AirportApp.Data.Repositories;

/// <summary>
/// Uçuşlara özel repository. Repository&lt;Flight&gt; sınıfından türer (kalıtım)
/// ve Query metodunu ezerek (override) havayolu ve havalimanı bilgilerini de yükler.
/// </summary>
public class FlightRepository : Repository<Flight>
{
    protected override IQueryable<Flight> Query(AirportDbContext db) =>
        base.Query(db)
            .Include(f => f.Airline)
            .Include(f => f.DepartureAirport)
            .Include(f => f.ArrivalAirport);

    /// <summary>Şu andan sonraki ilk "count" uçuş, kalkış saatine göre sıralı.</summary>
    public List<Flight> GetUpcoming(int count)
    {
        using var db = new AirportDbContext();
        DateTime now = DateTime.Now;
        return Query(db)
            .Where(f => f.DepartureTime >= now)
            .OrderBy(f => f.DepartureTime)
            .Take(count)
            .ToList();
    }

    /// <summary>Bilet satılabilecek uçuşlar: henüz kalkmamış, iptal edilmemiş.</summary>
    public List<Flight> GetBookable()
    {
        using var db = new AirportDbContext();
        DateTime now = DateTime.Now;
        return Query(db)
            .Where(f => f.DepartureTime > now &&
                        (f.Status == FlightStatus.Scheduled || f.Status == FlightStatus.Delayed || f.Status == FlightStatus.Boarding))
            .OrderBy(f => f.DepartureTime)
            .ToList();
    }
}
