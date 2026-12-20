using AirportApp.Entities;
using AirportApp.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace AirportApp.Data.Services;

/// <summary>Satış raporunun bir satırı.</summary>
public record SalesRow(string Airline, string FlightNumber, string Route, DateTime Departure,
    string TicketNumber, string Passenger, string SeatClass, decimal Price, DateTime PurchasedAt);

/// <summary>Havayoluna göre gelir (grafik için).</summary>
public record AirlineRevenue(string Airline, decimal Revenue, int TicketCount);

/// <summary>Güne göre satış (grafik için).</summary>
public record DailySales(DateTime Day, int TicketCount, decimal Revenue);

/// <summary>Raporların verisini hazırlar.</summary>
public class ReportService
{
    /// <summary>E-bilet için bilet: yolcu, uçuş, havayolu, havalimanları ve ödeme bilgisiyle.</summary>
    public Ticket? GetTicketForPrint(int ticketId)
    {
        using var db = new AirportDbContext();
        return db.Tickets.AsNoTracking()
            .Include(t => t.Passenger)
            .Include(t => t.Payment)
            .Include(t => t.Flight).ThenInclude(f => f.Airline)
            .Include(t => t.Flight).ThenInclude(f => f.DepartureAirport)
            .Include(t => t.Flight).ThenInclude(f => f.ArrivalAirport)
            .FirstOrDefault(t => t.Id == ticketId);
    }

    /// <summary>Tarih aralığında satılan (ödenmiş) biletler. İptal ve rezerve biletler sayılmaz.</summary>
    public List<SalesRow> GetSales(DateTime from, DateTime to)
    {
        DateTime start = from.Date;
        DateTime end = to.Date.AddDays(1);   // "to" gününün sonuna kadar

        using var db = new AirportDbContext();
        return db.Tickets.AsNoTracking()
            .Where(t => t.PurchasedAt >= start && t.PurchasedAt < end)
            .Where(t => t.Status == TicketStatus.Paid || t.Status == TicketStatus.CheckedIn || t.Status == TicketStatus.Used)
            .OrderBy(t => t.Flight.Airline.Name).ThenBy(t => t.PurchasedAt)
            .Select(t => new SalesRow(
                t.Flight.Airline.Name,
                t.Flight.FlightNumber,
                t.Flight.DepartureAirport.IataCode + " → " + t.Flight.ArrivalAirport.IataCode,
                t.Flight.DepartureTime,
                t.TicketNumber,
                t.Passenger.FirstName + " " + t.Passenger.LastName,
                t.SeatClass == SeatClass.Business ? "Business" : "Ekonomi",
                t.Price,
                t.PurchasedAt))
            .ToList();
    }

    /// <summary>Satırları havayoluna göre toplar (LINQ GroupBy). En çok gelir en üstte.</summary>
    public static List<AirlineRevenue> RevenueByAirline(IEnumerable<SalesRow> rows) =>
        rows.GroupBy(r => r.Airline)
            .Select(g => new AirlineRevenue(g.Key, g.Sum(r => r.Price), g.Count()))
            .OrderByDescending(a => a.Revenue)
            .ToList();

    /// <summary>Satırları güne göre toplar.</summary>
    public static List<DailySales> SalesByDay(IEnumerable<SalesRow> rows) =>
        rows.GroupBy(r => r.PurchasedAt.Date)
            .Select(g => new DailySales(g.Key, g.Count(), g.Sum(r => r.Price)))
            .OrderBy(d => d.Day)
            .ToList();
}
