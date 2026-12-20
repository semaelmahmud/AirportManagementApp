using AirportApp.Entities.Common;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace AirportApp.Data.Repositories;

/// <summary>
/// IRepository'nin genel (generic) uygulaması. Tek bir sınıf, tüm tablolar için çalışır:
/// new Repository&lt;Airport&gt;(), new Repository&lt;Airline&gt;() ...
/// Her işlem kendi kısa ömürlü DbContext'ini açar ve "using" ile kapatır.
/// </summary>
public class Repository<T> : IRepository<T> where T : BaseEntity
{
    /// <summary>
    /// Sorgunun başlangıç noktası. "virtual": alt sınıflar ezip (override)
    /// ilişkili tabloları da ekleyebilir (bkz. FlightRepository).
    /// AsNoTracking: sadece okuma yaptığımız için EF değişiklik takibi yapmaz, daha hızlıdır.
    /// </summary>
    protected virtual IQueryable<T> Query(AirportDbContext db) => db.Set<T>().AsNoTracking();

    public virtual List<T> GetAll()
    {
        using var db = new AirportDbContext();
        return Query(db).ToList();
    }

    /// <summary>
    /// Düzenleme için tek kayıt. Bilerek ilişkili tabloları YÜKLEMEZ (Query yerine düz sorgu):
    /// böylece kaydederken EF, bağlı nesneleri (havayolu, havalimanı) yeni kayıt sanıp tekrar eklemez.
    /// </summary>
    public T? GetById(int id)
    {
        using var db = new AirportDbContext();
        return db.Set<T>().AsNoTracking().FirstOrDefault(e => e.Id == id);
    }

    public void Add(T entity)
    {
        using var db = new AirportDbContext();
        // Sadece bu kaydı "eklenecek" işaretle; bağlı nesneleri (navigation) tekrar eklemeye çalışma.
        db.Entry(entity).State = EntityState.Added;
        try
        {
            db.SaveChanges();
        }
        catch (DbUpdateException ex)
        {
            entity.Id = 0;   // kayıt eklenemedi; tekrar denenebilsin
            throw Translate(ex);
        }
        catch
        {
            entity.Id = 0;
            throw;
        }
    }

    public void Update(T entity)
    {
        using var db = new AirportDbContext();
        db.Entry(entity).State = EntityState.Modified;
        try { db.SaveChanges(); }
        catch (DbUpdateException ex) { throw Translate(ex); }
    }

    public void Delete(int id)
    {
        using var db = new AirportDbContext();
        var entity = db.Set<T>().Find(id);
        if (entity is null) return;   // zaten silinmiş
        db.Set<T>().Remove(entity);
        try { db.SaveChanges(); }
        catch (DbUpdateException ex) { throw Translate(ex); }
    }

    /// <summary>SQL Server hata numarasına göre anlaşılır bir mesaj üretir.</summary>
    protected static DataOperationException Translate(DbUpdateException ex) =>
        ex.InnerException is SqlException sql
            ? sql.Number switch
            {
                547 => new DataOperationException(
                    "Bu kayıt başka kayıtlarla ilişkili olduğu için işlem yapılamadı. " +
                    "(Örneğin uçuşu olan bir havalimanı silinemez.)", ex),
                2601 or 2627 => new DataOperationException(
                    "Aynı değere sahip başka bir kayıt zaten var. " +
                    "(Örneğin aynı IATA kodu ya da aynı pasaport numarası.)", ex),
                _ => new DataOperationException("Veritabanı işlemi başarısız: " + sql.Message, ex)
            }
            : new DataOperationException("Veritabanı işlemi başarısız: " + ex.Message, ex);
}
