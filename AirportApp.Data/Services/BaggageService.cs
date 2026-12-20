using AirportApp.Entities;
using AirportApp.Entities.Enums;
using AirportApp.Entities.Rules;
using Microsoft.EntityFrameworkCore;

namespace AirportApp.Data.Services;

/// <summary>Check-in masası ve bagaj takibi için iş mantığı.</summary>
public class BaggageService
{
    /// <summary>Bir bilete en fazla kaç bagaj verilebilir.</summary>
    public const int MaxBagsPerTicket = 2;

    private readonly Random _random = new();

    /// <summary>
    /// Bilet numarası veya pasaport numarasıyla bilet arar.
    /// Pasaportla aranınca yolcunun en yakın tarihli (bugün ve sonrası) bileti gelir.
    /// </summary>
    public Ticket? FindTicket(string query)
    {
        string key = query.Replace(" ", "").ToUpperInvariant();
        if (key.Length == 0) return null;

        using var db = new AirportDbContext();
        DateTime today = DateTime.Today;
        return db.Tickets.AsNoTracking()
            .Include(t => t.Passenger)
            .Include(t => t.Flight).ThenInclude(f => f.Airline)
            .Include(t => t.Flight).ThenInclude(f => f.DepartureAirport)
            .Include(t => t.Flight).ThenInclude(f => f.ArrivalAirport)
            .Where(t => t.TicketNumber == key || t.Passenger.PassportNumber == key)
            .Where(t => t.Status != TicketStatus.Cancelled)
            .OrderBy(t => t.Flight.DepartureTime < today ? 1 : 0)   // önce gelecekteki uçuşlar
            .ThenBy(t => t.Flight.DepartureTime)
            .FirstOrDefault();
    }

    /// <summary>Bagaj kabul eder: check-in yapılmış olmalı, en fazla 2 bagaj, en fazla 32 kg.</summary>
    public Baggage AddBaggage(int ticketId, decimal weightKg)
    {
        using var db = new AirportDbContext();
        Ticket ticket = db.Tickets.Include(t => t.Flight).ThenInclude(f => f.Airline)
                            .FirstOrDefault(t => t.Id == ticketId)
            ?? throw new BusinessRuleException("Bilet bulunamadı.");

        if (ticket.Status != TicketStatus.CheckedIn)
            throw new BusinessRuleException("Bagaj kabulü için önce check-in yapılmalı.");
        if (weightKg <= 0 || weightKg > Baggage.MaxWeightKg)
            throw new BusinessRuleException($"Bagaj ağırlığı 0 ile {Baggage.MaxWeightKg} kg arasında olmalı.");
        if (db.Baggages.Count(b => b.TicketId == ticketId) >= MaxBagsPerTicket)
            throw new BusinessRuleException($"Bir bilete en fazla {MaxBagsPerTicket} bagaj verilebilir.");

        string tag;
        do tag = CodeGenerator.BaggageTag(ticket.Flight.Airline.IataCode, _random);
        while (db.Baggages.Any(b => b.TagNumber == tag));

        var baggage = new Baggage { TicketId = ticketId, TagNumber = tag, WeightKg = weightKg };
        db.Baggages.Add(baggage);
        db.SaveChanges();
        return baggage;
    }

    /// <summary>
    /// Bagajı bir sonraki aşamaya geçirir:
    /// Teslim alındı → Uçağa yüklendi → Varışta → Teslim edildi.
    /// </summary>
    public void Advance(int baggageId)
    {
        using var db = new AirportDbContext();
        Baggage baggage = db.Baggages.Find(baggageId) ?? throw new BusinessRuleException("Bagaj bulunamadı.");
        baggage.Status = baggage.Status switch
        {
            BaggageStatus.CheckedIn => BaggageStatus.Loaded,
            BaggageStatus.Loaded => BaggageStatus.Arrived,
            BaggageStatus.Arrived => BaggageStatus.Delivered,
            BaggageStatus.Lost => BaggageStatus.Arrived,   // kayıp bagaj bulundu
            _ => throw new BusinessRuleException("Bagaj zaten yolcuya teslim edilmiş.")
        };
        db.SaveChanges();
    }

    /// <summary>Bagajı kayıp olarak işaretler.</summary>
    public void MarkLost(int baggageId)
    {
        using var db = new AirportDbContext();
        Baggage baggage = db.Baggages.Find(baggageId) ?? throw new BusinessRuleException("Bagaj bulunamadı.");
        if (baggage.Status == BaggageStatus.Delivered)
            throw new BusinessRuleException("Teslim edilmiş bagaj kayıp olarak işaretlenemez.");
        baggage.Status = BaggageStatus.Lost;
        db.SaveChanges();
    }
}
