using Microsoft.Extensions.Configuration;

namespace AirportApp.Data;

/// <summary>
/// Uygulama ayarlarını okur. Bağlantı dizesi ve API anahtarları KODDA DEĞİL,
/// appsettings.json dosyasındadır. Bu dosya .gitignore ile repodan hariç tutulur
/// (föy kuralı: parola, anahtar ve bağlantı dizesi repoya yüklenmez).
/// </summary>
public static class AppConfig
{
    public const string FileName = "appsettings.json";

    // Lazy: ayarlar ilk kullanıldıkları anda bir kez okunur, sonra bellekte tutulur.
    private static readonly Lazy<IConfigurationRoot> _configuration = new(Build);

    private static IConfigurationRoot Build() => new ConfigurationBuilder()
        // 1) Çalışma klasöründeki dosya (EF migration komutları burayı kullanır)
        .AddJsonFile(Path.Combine(Directory.GetCurrentDirectory(), FileName), optional: true)
        // 2) Programın .exe dosyasının yanındaki dosya (uygulama çalışırken)
        .AddJsonFile(Path.Combine(AppContext.BaseDirectory, FileName), optional: true)
        // 3) İstenirse ortam değişkeni: AIRPORTAPP_ConnectionStrings__AirportDb
        .AddEnvironmentVariables(prefix: "AIRPORTAPP_")
        .Build();

    /// <summary>Bir ayarı okur. Örnek: AppConfig.Get("Ai:ApiKey"). Yoksa null döner.</summary>
    public static string? Get(string key) => _configuration.Value[key];

    /// <summary>Veritabanı bağlantı dizesi. Bulunamazsa açıklayıcı bir hata fırlatır.</summary>
    public static string ConnectionString
    {
        get
        {
            string? value = _configuration.Value.GetConnectionString("AirportDb");
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidOperationException(
                    "Bağlantı dizesi bulunamadı. AirportApp.WinForms klasöründeki " +
                    "appsettings.example.json dosyasını appsettings.json adıyla kopyalayıp düzenleyin.");
            return value;
        }
    }
}
