namespace AirportApp.Data;

/// <summary>
/// Veritabanı işlemi başarısız olduğunda fırlatılan, kullanıcıya gösterilebilir hata.
/// SQL Server'ın teknik mesajlarını anlaşılır Türkçe cümlelere çevirir.
/// </summary>
public class DataOperationException : Exception
{
    public DataOperationException(string message, Exception? inner = null) : base(message, inner) { }
}
