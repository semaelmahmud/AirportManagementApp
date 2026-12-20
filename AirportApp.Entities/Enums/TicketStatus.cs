namespace AirportApp.Entities.Enums;

/// <summary>Bir biletin olabileceği durumlar.</summary>
public enum TicketStatus
{
    Reserved = 1,    // Rezerve edildi, henüz ödenmedi
    Paid = 2,        // Ödendi
    CheckedIn = 3,   // Check-in yapıldı
    Used = 4,        // Uçuş tamamlandı
    Cancelled = 5    // İptal edildi
}
