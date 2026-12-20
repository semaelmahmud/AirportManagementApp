namespace AirportApp.Entities.Enums;

/// <summary>Kullanıcı rolü.</summary>
public enum UserRole
{
    Admin = 1,   // Yönetici: her şeyi yapabilir, kullanıcıları yönetir
    Staff = 2    // Personel: günlük operasyon (bilet, check-in, bagaj)
}
