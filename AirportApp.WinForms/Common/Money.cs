using AirportApp.Data.Services;

namespace AirportApp.WinForms.Common;

/// <summary>
/// Fiyatları ekranda seçili para biriminde gösterir. Veritabanında her şey TL'dir;
/// sadece görüntü çevrilir. Ödeme her zaman TL olarak alınır.
/// </summary>
public static class Money
{
    private static readonly Dictionary<string, string> Symbols = new()
    {
        ["TRY"] = "₺", ["USD"] = "$", ["EUR"] = "€", ["GBP"] = "£",
        ["CHF"] = "CHF ", ["JPY"] = "¥", ["SAR"] = "SAR ", ["RUB"] = "₽",
    };

    /// <summary>Seçili para birimi kodu.</summary>
    public static string Currency { get; private set; } = "TRY";

    public static void SetCurrency(string code) =>
        Currency = CurrencyService.Codes.Contains(code) ? code : "TRY";

    /// <summary>Açılır listede görünecek metin: "₺ TRY", "$ USD"...</summary>
    public static string Label(string code) => $"{Symbols[code].Trim()} {code}";

    /// <summary>TL tutarını seçili para biriminde yazar.</summary>
    public static string Format(decimal tryAmount)
    {
        decimal value = CurrencyService.Convert(tryAmount, Currency);
        return Currency switch
        {
            "TRY" => $"{value:#,##0} ₺",
            "JPY" => $"¥{value:#,##0}",                 // yende kuruş yok
            "RUB" => $"{value:#,##0} ₽",
            _ => $"{Symbols[Currency]}{value:#,##0.00}",
        };
    }

    /// <summary>Ödeme ekranları için: TL tutarı + seçili birimdeki yaklaşık karşılığı.</summary>
    public static string FormatWithTry(decimal tryAmount) =>
        Currency == "TRY" ? $"{tryAmount:#,##0.00} ₺" : $"{tryAmount:#,##0.00} ₺  (≈ {Format(tryAmount)})";
}
