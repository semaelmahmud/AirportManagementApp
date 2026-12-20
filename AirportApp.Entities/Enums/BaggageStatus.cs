namespace AirportApp.Entities.Enums;

/// <summary>Bir bagajın olabileceği durumlar.</summary>
public enum BaggageStatus
{
    CheckedIn = 1,   // Teslim alındı
    Loaded = 2,      // Uçağa yüklendi
    Arrived = 3,     // Varış noktasında
    Delivered = 4,   // Yolcuya teslim edildi
    Lost = 5         // Kayıp
}
