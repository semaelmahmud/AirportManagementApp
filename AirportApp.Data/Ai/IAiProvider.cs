namespace AirportApp.Data.Ai;

/// <summary>
/// Yapay zeka sağlayıcısı sözleşmesi. Claude (bulut), Ollama (yerel) veya çevrimdışı
/// mod bu arayüzü uygular; asistan hangisinin kullanıldığını bilmez (çok biçimlilik).
/// </summary>
public interface IAiProvider
{
    /// <summary>Ekranda görünecek ad. Örnek: "Claude (claude-haiku-5-5)".</summary>
    string Name { get; }

    /// <summary>Gerçek bir dil modeline mi bağlı? (Çevrimdışı modda false.)</summary>
    bool IsModel { get; }

    /// <summary>Sağlayıcıya şu an ulaşılabiliyor mu? (Örnek: Ollama kurulu ve çalışıyor mu?)</summary>
    Task<bool> IsAvailableAsync(CancellationToken cancellationToken);

    /// <summary>Sistem talimatı + kullanıcı mesajı gönderir, modelin cevabını döndürür.</summary>
    Task<string> AskAsync(string systemPrompt, string userMessage, CancellationToken cancellationToken);
}
