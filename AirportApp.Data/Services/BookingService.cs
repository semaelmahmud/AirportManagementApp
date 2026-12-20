using AirportApp.Entities;
using AirportApp.Entities.Enums;
using AirportApp.Entities.Rules;
using Microsoft.EntityFrameworkCore;

namespace AirportApp.Data.Services;

/// <summary>
/// Bilet satışı ve bilet durum işlemleri (iş mantığı katmanı).
/// Formlar veritabanına doğrudan dokunmaz; bu servisi çağırır.
/// </summary>
public class BookingService
{
    private readonly Random _random = new();

    /// <summary>Uçuştaki dolu koltuklar (iptal edilen biletlerin koltukları boş sayılır).</summary>
    public HashSet<string> GetTakenSeats(int flightId)
    {
        using var db = new AirportDbContext();
        return db.Tickets
            .Where(t => t.FlightId == flightId && t.Status != TicketStatus.Cancelled)
            .Select(t => t.SeatNumber)
            .ToHashSet();
    }

    /// <summary>
    /// Bilet keser. Tüm kurallar burada kontrol edilir; bir kural bozulursa
    /// BusinessRuleException fırlatılır ve hiçbir şey kaydedilmez.
    /// </summary>
    public Ticket Book(int flightId, int passengerId, string seatNumber, bool payNow)
    {
        using var db = new AirportDbContext();
        using var transaction = db.Database.BeginTransaction();

        Flight flight = db.Flights.Include(f => f.Airline).FirstOrDefault(f => f.Id == flightId)
            ?? throw new BusinessRuleException("Uçuş bulunamadı.");

        bool bookable = flight.Status is FlightStatus.Scheduled or FlightStatus.Delayed or FlightStatus.Boarding;
        if (!bookable || flight.DepartureTime <= DateTime.Now)
            throw new BusinessRuleException("Bu uçuş için artık bilet satılamaz.");

        if (!db.Passengers.Any(p => p.Id == passengerId))
            throw new BusinessRuleException("Yolcu bulunamadı.");

        var activeTickets = db.Tickets.Where(t => t.FlightId == flightId && t.Status != TicketStatus.Cancelled);
        if (activeTickets.Count() >= flight.Capacity)
            throw new BusinessRuleException("Uçuş dolu, boş koltuk kalmadı.");
        if (activeTickets.Any(t => t.SeatNumber == seatNumber))
            throw new BusinessRuleException($"{seatNumber} numaralı koltuk dolu. Başka bir koltuk seçin.");
        if (activeTickets.Any(t => t.PassengerId == passengerId))
            throw new BusinessRuleException("Bu yolcunun bu uçuşta zaten bir bileti var.");

        // Benzersiz bilet numarası üret.
        string number;
        do number = CodeGenerator.TicketNumber(flight.Airline.TicketPrefix, _random);
        while (db.Tickets.Any(t => t.TicketNumber == number));

        SeatClass seatClass = SeatLayout.ClassOf(seatNumber);
        var ticket = new Ticket
        {
            TicketNumber = number,
            FlightId = flightId,
            PassengerId = passengerId,
            SeatNumber = seatNumber,
            SeatClass = seatClass,
            Price = FareCalculator.ForSeatClass(flight.BasePrice, seatClass),
            PurchasedAt = DateTime.Now,
        };
        if (payNow) ticket.MarkAsPaid();

        db.Tickets.Add(ticket);
        try
        {
            db.SaveChanges();
        }
        catch (DbUpdateException ex)
        {
            // Aynı anda başka biri aynı koltuğu aldıysa benzersiz indeks hatası gelir.
            throw new BusinessRuleException("Koltuk az önce başka bir yolcuya satıldı. Lütfen başka koltuk seçin.", ex);
        }
        transaction.Commit();
        return ticket;
    }

    // Durum değişiklikleri. Kurallar Ticket sınıfının içinde (MarkAsPaid, CheckIn, Cancel);
    // burada sadece kaydı bulup ilgili metodu çağırıyoruz. Action<Ticket>: metodu parametre olarak geçmek.
    public void Pay(int ticketId) => ChangeTicket(ticketId, t => t.MarkAsPaid());
    public void Cancel(int ticketId) => ChangeTicket(ticketId, t => t.Cancel());

    /// <summary>Check-in kalkıştan en erken kaç saat önce açılır.</summary>
    public static readonly TimeSpan CheckInOpensBefore = TimeSpan.FromHours(24);

    /// <summary>
    /// Check-in: bilet ödenmiş olmalı (Ticket.CheckIn kuralı) ve kalkışa 24 saatten az kalmış olmalı.
    /// </summary>
    public void CheckIn(int ticketId)
    {
        using var db = new AirportDbContext();
        Ticket ticket = db.Tickets.Include(t => t.Flight).FirstOrDefault(t => t.Id == ticketId)
            ?? throw new BusinessRuleException("Bilet bulunamadı.");

        TimeSpan untilDeparture = ticket.Flight.DepartureTime - DateTime.Now;
        if (untilDeparture <= TimeSpan.Zero)
            throw new BusinessRuleException("Uçuş kalkmış, check-in yapılamaz.");
        if (untilDeparture > CheckInOpensBefore)
            throw new BusinessRuleException(
                $"Check-in kalkıştan 24 saat önce açılır. (Kalkış: {ticket.Flight.DepartureTime:dd.MM.yyyy HH:mm})");

        try { ticket.CheckIn(); }
        catch (InvalidOperationException ex) { throw new BusinessRuleException(ex.Message, ex); }
        db.SaveChanges();
    }

    private static void ChangeTicket(int ticketId, Action<Ticket> change)
    {
        using var db = new AirportDbContext();
        Ticket ticket = db.Tickets.Find(ticketId) ?? throw new BusinessRuleException("Bilet bulunamadı.");
        try
        {
            change(ticket);
        }
        catch (InvalidOperationException ex)
        {
            throw new BusinessRuleException(ex.Message, ex);   // Ticket'ın kural mesajını kullanıcıya ilet
        }
        db.SaveChanges();
    }
}
