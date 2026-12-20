using AirportApp.Entities.Enums;

namespace AirportApp.Entities.Rules;

/// <summary>
/// Uçak koltuk düzeni kuralları: her sırada A–F arası 6 koltuk vardır
/// (A-B-C | koridor | D-E-F). İlk 3 sıra Business, gerisi Ekonomi.
/// </summary>
public static class SeatLayout
{
    public const string Letters = "ABCDEF";
    public const int SeatsPerRow = 6;
    public const int BusinessRows = 3;

    /// <summary>Kapasiteye göre sıra sayısı. Örnek: 180 koltuk → 30 sıra.</summary>
    public static int RowCount(int capacity) => (capacity + SeatsPerRow - 1) / SeatsPerRow;

    /// <summary>Koltuğun sıra numarası. Örnek: "12C" → 12.</summary>
    public static int RowOf(string seat) => int.Parse(seat[..^1]);

    /// <summary>Koltuğun sınıfı: ilk 3 sıra Business.</summary>
    public static SeatClass ClassOf(string seat) =>
        RowOf(seat) <= BusinessRows ? SeatClass.Business : SeatClass.Economy;
}
