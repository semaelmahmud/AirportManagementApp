namespace AirportApp.Entities.Rules;

/// <summary>Coğrafi hesaplamalar. "static": nesne oluşturmadan kullanılır.</summary>
public static class GeoCalculator
{
    private const double EarthRadiusKm = 6371.0;

    /// <summary>
    /// İki nokta arasındaki kuş uçuşu mesafe (km). Haversine formülü:
    /// Dünya'yı küre kabul ederek iki enlem/boylam arasındaki yay uzunluğunu bulur.
    /// </summary>
    public static double DistanceKm(double lat1, double lon1, double lat2, double lon2)
    {
        double dLat = ToRadians(lat2 - lat1);
        double dLon = ToRadians(lon2 - lon1);
        double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                   Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                   Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        return EarthRadiusKm * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    }

    /// <summary>İki havalimanı arası mesafe (km). Metot aşırı yükleme (overloading) örneği.</summary>
    public static double DistanceKm(Airport from, Airport to) =>
        DistanceKm(from.Latitude, from.Longitude, to.Latitude, to.Longitude);

    /// <summary>Tahmini uçuş süresi: ortalama 800 km/sa hız + 30 dk kalkış/iniş payı.</summary>
    public static TimeSpan EstimatedDuration(double km) =>
        TimeSpan.FromMinutes(Math.Round(km / 800.0 * 60.0 + 30.0));

    private static double ToRadians(double degrees) => degrees * Math.PI / 180.0;
}
