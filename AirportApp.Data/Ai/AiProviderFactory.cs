namespace AirportApp.Data.Ai;

/// <summary>
/// appsettings.json'daki "Ai" ayarlarına göre sağlayıcı seçer (Factory deseni):
///   "Ai": { "Provider": "Claude" | "Ollama" | "Offline", "ApiKey": "...", "Model": "...", "OllamaUrl": "...", "OllamaModel": "..." }
/// Claude seçili ama anahtar yoksa çevrimdışı moda düşer.
/// </summary>
public static class AiProviderFactory
{
    public static IAiProvider Create()
    {
        string provider = AppConfig.Get("Ai:Provider") ?? "Offline";
        switch (provider.ToLowerInvariant())
        {
            case "claude":
                string? key = AppConfig.Get("Ai:ApiKey");
                if (string.IsNullOrWhiteSpace(key)) return new OfflineProvider();
                return new ClaudeProvider(key, AppConfig.Get("Ai:Model") ?? "claude-haiku-5-5");
            case "ollama":
                return new OllamaProvider(AppConfig.Get("Ai:OllamaUrl") ?? "http://localhost:11434",
                                          AppConfig.Get("Ai:OllamaModel") ?? "llama3.2");
            default:
                return new OfflineProvider();
        }
    }
}
