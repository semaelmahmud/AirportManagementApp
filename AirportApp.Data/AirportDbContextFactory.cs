using Microsoft.EntityFrameworkCore.Design;

namespace AirportApp.Data;

/// <summary>
/// Sadece "dotnet ef" komutları (migration) için kullanılır.
/// EF araçlarına AirportDbContext'i nasıl oluşturacağını söyler;
/// bağlantı dizesi yine appsettings.json'dan okunur (OnConfiguring).
/// </summary>
public class AirportDbContextFactory : IDesignTimeDbContextFactory<AirportDbContext>
{
    public AirportDbContext CreateDbContext(string[] args) => new AirportDbContext();
}
