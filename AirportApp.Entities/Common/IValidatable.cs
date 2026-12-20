namespace AirportApp.Entities.Common;

/// <summary>
/// Kendi verisini kontrol edebilen nesneler için sözleşme (interface).
/// Bu arayüzü uygulayan her sınıf, "verilerim doğru mu?" sorusuna cevap verebilir.
/// </summary>
public interface IValidatable
{
    /// <summary>Hata mesajlarının listesini döndürür. Liste boşsa nesne geçerlidir.</summary>
    IReadOnlyList<string> Validate();
}
