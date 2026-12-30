using System.Text;
using System.Text.Json;

namespace AirportApp.Data.Ai;

/// <summary>
/// Ollama: bilgisayarda çalışan ücretsiz yerel dil modeli (internet ve anahtar gerekmez).
/// Kurulum: ollama.com → "ollama pull llama3.2". Varsayılan adres http://localhost:11434
/// </summary>
public class OllamaProvider : IAiProvider
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(120) };
    private readonly string _baseUrl;
    private readonly string _model;

    public OllamaProvider(string baseUrl, string model)
    {
        // Windows'ta "localhost" önce IPv6 (::1) adresini dener; Ollama sadece 127.0.0.1'i dinlediği için
        // bu deneme ~2 sn sürüp bağlantı kontrolünü zaman aşımına düşürüyordu. Doğrudan 127.0.0.1 kullanılır.
        _baseUrl = baseUrl.TrimEnd('/').Replace("://localhost", "://127.0.0.1");
        _model = model;
    }

    public string Name => $"Ollama ({_model})";
    public bool IsModel => true;

    /// <summary>Ollama'nın model listesini ister (en fazla 5 sn). Cevap geliyorsa Ollama çalışıyordur.</summary>
    public async Task<bool> IsAvailableAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(TimeSpan.FromSeconds(5));
            using var response = await Http.GetAsync($"{_baseUrl}/api/tags", timeout.Token);
            if (!response.IsSuccessStatusCode) return false;
            string json = await response.Content.ReadAsStringAsync(timeout.Token);
            return json.Contains(_model.Split(':')[0], StringComparison.OrdinalIgnoreCase);   // model indirilmiş mi?
        }
        catch
        {
            return false;   // Ollama kurulu değil / kapalı
        }
    }

    public async Task<string> AskAsync(string systemPrompt, string userMessage, CancellationToken cancellationToken)
    {
        var body = new
        {
            model = _model,
            stream = false,
            messages = new[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = userMessage },
            },
        };
        using var content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
        using var response = await Http.PostAsync($"{_baseUrl}/api/chat", content, cancellationToken);
        string json = await response.Content.ReadAsStringAsync(cancellationToken);
        if (!response.IsSuccessStatusCode)
            throw new BusinessRuleException($"Ollama hata verdi ({(int)response.StatusCode}). Model indirildi mi? (ollama pull {_model})");

        // Cevap: { "message": { "role": "assistant", "content": "..." } }
        using var document = JsonDocument.Parse(json);
        return document.RootElement.GetProperty("message").GetProperty("content").GetString()?.Trim() ?? "";
    }
}
