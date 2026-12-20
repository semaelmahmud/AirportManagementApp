namespace AirportApp.Data.Ai;

/// <summary>
/// Çevrimdışı mod: dil modeli yok. AssistantService bu durumda soruyu kendi kurallarıyla
/// (anahtar kelime + veritabanı sorgusu) cevaplar. Uygulama anahtarsız da çalışsın diye var.
/// </summary>
public class OfflineProvider : IAiProvider
{
    public string Name => "Çevrimdışı mod";
    public bool IsModel => false;

    public Task<bool> IsAvailableAsync(CancellationToken cancellationToken) => Task.FromResult(false);

    public Task<string> AskAsync(string systemPrompt, string userMessage, CancellationToken cancellationToken) =>
        Task.FromResult(string.Empty);
}
