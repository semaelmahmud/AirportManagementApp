using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace AirportApp.Data.Ai;

/// <summary>
/// Anthropic Claude Messages API'si (HttpClient ile). API anahtarı appsettings.json'daki
/// "Ai:ApiKey" ayarından gelir; dosya .gitignore'da olduğu için repoya girmez.
/// </summary>
public class ClaudeProvider : IAiProvider
{
    private const string Endpoint = "https://api.anthropic.com/v1/messages";
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(60) };

    private readonly string _apiKey;
    private readonly string _model;

    public ClaudeProvider(string apiKey, string model)
    {
        _apiKey = apiKey;
        _model = model;
    }

    public string Name => $"Claude ({_model})";
    public bool IsModel => true;

    /// <summary>Anahtar varsa kullanılabilir kabul edilir (gereksiz ücretli istek atmamak için deneme yapılmaz).</summary>
    public Task<bool> IsAvailableAsync(CancellationToken cancellationToken) =>
        Task.FromResult(!string.IsNullOrWhiteSpace(_apiKey));

    public async Task<string> AskAsync(string systemPrompt, string userMessage, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, Endpoint);
        request.Headers.Add("x-api-key", _apiKey);
        request.Headers.Add("anthropic-version", "2023-06-01");
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        var body = new
        {
            model = _model,
            max_tokens = 900,
            system = systemPrompt,
            messages = new[] { new { role = "user", content = userMessage } },
        };
        request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

        using var response = await Http.SendAsync(request, cancellationToken);
        string json = await response.Content.ReadAsStringAsync(cancellationToken);
        if (!response.IsSuccessStatusCode)
            throw new BusinessRuleException(
                $"Yapay zeka servisi hata verdi ({(int)response.StatusCode}). API anahtarını ve model adını kontrol edin.");

        // Cevap: { "content": [ { "type": "text", "text": "..." } ] }
        using var document = JsonDocument.Parse(json);
        var texts = document.RootElement.GetProperty("content").EnumerateArray()
            .Where(block => block.GetProperty("type").GetString() == "text")
            .Select(block => block.GetProperty("text").GetString());
        return string.Concat(texts).Trim();
    }
}
