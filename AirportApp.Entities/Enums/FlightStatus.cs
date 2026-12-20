namespace AirportApp.Entities.Enums;

/// <summary>Bir uçuşun olabileceği durumlar.</summary>
public enum FlightStatus
{
    Scheduled = 1,   // Planlandı
    Boarding = 2,    // Biniş başladı
    Departed = 3,    // Kalktı
    Landed = 4,      // İndi
    Delayed = 5,     // Rötarlı
    Cancelled = 6    // İptal edildi
}
