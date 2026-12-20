using AirportApp.Entities.Common;

namespace AirportApp.Data.Repositories;

/// <summary>
/// Her tablo için ortak CRUD işlemlerinin sözleşmesi (generic arayüz).
/// "where T : BaseEntity" kısıtı: T sadece BaseEntity'den türeyen bir sınıf olabilir.
/// </summary>
public interface IRepository<T> where T : BaseEntity
{
    List<T> GetAll();           // Listele (Read)
    T? GetById(int id);         // Tek kayıt getir (Read)
    void Add(T entity);         // Ekle (Create)
    void Update(T entity);      // Güncelle (Update)
    void Delete(int id);        // Sil (Delete)
}
