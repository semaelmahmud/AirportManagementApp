using AirportApp.Entities;
using AirportApp.Entities.Common;
using Microsoft.EntityFrameworkCore;

namespace AirportApp.Data;

/// <summary>
/// Veritabanı ile C# sınıfları arasındaki köprü (EF Core Code First).
/// Her DbSet bir tabloyu temsil eder.
/// </summary>
public class AirportDbContext : DbContext
{
    /// <summary>Formlardan "new AirportDbContext()" diye kullanmak için.</summary>
    public AirportDbContext() { }

    /// <summary>Ayarları dışarıdan vermek için (örneğin testlerde).</summary>
    public AirportDbContext(DbContextOptions<AirportDbContext> options) : base(options) { }

    public DbSet<Airport> Airports => Set<Airport>();
    public DbSet<Airline> Airlines => Set<Airline>();
    public DbSet<Flight> Flights => Set<Flight>();
    public DbSet<Passenger> Passengers => Set<Passenger>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<Baggage> Baggages => Set<Baggage>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Feedback> Feedbacks => Set<Feedback>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Ayar dışarıdan verilmediyse bağlantı dizesini appsettings.json'dan al.
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseSqlServer(AppConfig.ConnectionString);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configurations klasöründeki tüm IEntityTypeConfiguration<T> sınıflarını uygular.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AirportDbContext).Assembly);
    }

    // SaveChanges'i ezerek (override) her kayıttan önce doğrulama yapıyoruz.
    public override int SaveChanges()
    {
        PrepareChanges();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        PrepareChanges();
        return base.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Eklenen/değiştirilen her kaydı doğrular; değiştirilenlerin UpdatedAt alanını doldurur.
    /// Geçersiz kayıt varsa veritabanına hiçbir şey yazılmaz, hata fırlatılır.
    /// </summary>
    private void PrepareChanges()
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State is not (EntityState.Added or EntityState.Modified)) continue;

            if (entry.State == EntityState.Modified)
                entry.Entity.UpdatedAt = DateTime.Now;

            var errors = entry.Entity.Validate();
            if (errors.Count > 0)
                throw new EntityValidationException(entry.Entity, errors);
        }
    }
}
