using AirportApp.Entities.Enums;

namespace AirportApp.Data.Services;

/// <summary>Ana sayfadaki özet kutucukların verisi. "record": sadece veri taşır.</summary>
public record DashboardStats(int TodayFlights, int DelayedFlights, int TodayPassengers, int TotalPassengers);

/// <summary>Ana sayfa için özet bilgileri hesaplar.</summary>
public static class DashboardService
{
    public static DashboardStats GetStats()
    {
        using var db = new AirportDbContext();
        DateTime today = DateTime.Today;
        DateTime tomorrow = today.AddDays(1);

        int todayFlights = db.Flights.Count(f => f.DepartureTime >= today && f.DepartureTime < tomorrow);
        int delayed = db.Flights.Count(f => f.Status == FlightStatus.Delayed && f.DepartureTime >= today);
        int todayPassengers = db.Tickets.Count(t =>
            t.Flight.DepartureTime >= today && t.Flight.DepartureTime < tomorrow &&
            t.Status != TicketStatus.Cancelled);
        int totalPassengers = db.Passengers.Count();

        return new DashboardStats(todayFlights, delayed, todayPassengers, totalPassengers);
    }
}
