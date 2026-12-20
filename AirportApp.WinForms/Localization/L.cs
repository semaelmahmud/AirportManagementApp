using System.Globalization;

namespace AirportApp.WinForms.Localization;

/// <summary>
/// Çeviri sistemi. Her metin bir anahtarla (örnek "menu.home") ve 10 dildeki karşılığıyla saklanır.
/// Kullanım: L.T("menu.home") → "Ana Sayfa" / "Home" / "الرئيسية" ...
/// Çeviriler C# kodunda durur (Strings*.cs); ek dosya gerekmez.
/// </summary>
public static partial class L
{
    /// <summary>Desteklenen diller. Çeviri dizilerindeki sıra da budur.</summary>
    public static readonly Language[] Languages =
    {
        new("tr", "Türkçe", "tr-TR", false),
        new("en", "English", "en-GB", false),
        new("ar", "العربية", "ar-AE", true),     // sağdan sola yazılır
        new("es", "Español", "es-ES", false),
        new("it", "Italiano", "it-IT", false),
        new("fr", "Français", "fr-FR", false),
        new("ru", "Русский", "ru-RU", false),
        new("de", "Deutsch", "de-DE", false),
        new("nl", "Nederlands", "nl-NL", false),
        new("ko", "한국어", "ko-KR", false),
    };

    private static readonly Dictionary<string, string[]> Texts = new();

    static L()
    {
        AddCommonTexts();
        AddMenuTexts();
        AddHomeTexts();
        AddColumnTexts();
        AddEnumTexts();
    }

    /// <summary>Şu anki dil.</summary>
    public static Language Current { get; private set; } = Languages[0];

    private static int CurrentIndex => Array.IndexOf(Languages, Current);

    /// <summary>
    /// Dili değiştirir. Kültür de değişir: tarihler ve sayılar o dilin biçiminde yazılır.
    /// </summary>
    public static void SetLanguage(string code)
    {
        Current = Languages.FirstOrDefault(l => l.Code == code) ?? Languages[0];
        var culture = new CultureInfo(Current.Culture);
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        Thread.CurrentThread.CurrentCulture = culture;
        Thread.CurrentThread.CurrentUICulture = culture;
    }

    /// <summary>Anahtarın şu anki dildeki karşılığı. Yoksa İngilizcesi, o da yoksa anahtarın kendisi.</summary>
    public static string T(string key)
    {
        if (!Texts.TryGetValue(key, out string[]? values)) return key;
        int index = CurrentIndex;
        if (index < values.Length && !string.IsNullOrEmpty(values[index])) return values[index];
        return values.Length > 1 ? values[1] : values[0];
    }

    /// <summary>Yer tutuculu metin: L.T("common.records", 17) → "17 kayıt".</summary>
    public static string T(string key, params object[] args) => string.Format(T(key), args);

    /// <summary>Bu anahtar için çeviri var mı?</summary>
    public static bool Has(string key) => Texts.ContainsKey(key);

    /// <summary>Bir anahtarı 10 dildeki karşılığıyla kaydeder (sıra: tr, en, ar, es, it, fr, ru, de, nl, ko).</summary>
    private static void Add(string key, params string[] values) => Texts[key] = values;
}
