namespace AirportApp.Entities.Rules;

/// <summary>
/// Kart bilgisi kontrolleri. Gerçek bankaya bağlanmaz; sadece bilginin
/// biçim olarak doğru olup olmadığını kontrol eder.
/// </summary>
public static class CardValidator
{
    /// <summary>Boşluk ve tireleri atıp sadece rakamları bırakır.</summary>
    public static string Digits(string cardNumber) => new(cardNumber.Where(char.IsDigit).ToArray());

    /// <summary>
    /// Luhn algoritması: kart numaralarındaki son hane bir "kontrol hanesi"dir.
    /// Sağdan itibaren her ikinci hane 2 ile çarpılır (9'dan büyükse 9 çıkarılır),
    /// tüm haneler toplanır; toplam 10'a tam bölünüyorsa numara geçerlidir.
    /// Örnek geçerli test kartı: 4111 1111 1111 1111
    /// </summary>
    public static bool IsLuhnValid(string cardNumber)
    {
        string digits = Digits(cardNumber);
        if (digits.Length is < 13 or > 19) return false;

        int sum = 0;
        bool doubleIt = false;
        for (int i = digits.Length - 1; i >= 0; i--)
        {
            int d = digits[i] - '0';
            if (doubleIt)
            {
                d *= 2;
                if (d > 9) d -= 9;
            }
            sum += d;
            doubleIt = !doubleIt;
        }
        return sum % 10 == 0;
    }

    /// <summary>Kartın ilk hanelerine göre markası.</summary>
    public static string Brand(string cardNumber)
    {
        string d = Digits(cardNumber);
        if (d.StartsWith("4")) return "Visa";
        if (d.Length >= 2 && int.TryParse(d[..2], out int two) && two is >= 51 and <= 55) return "Mastercard";
        if (d.Length >= 4 && int.TryParse(d[..4], out int four) && four is >= 2221 and <= 2720) return "Mastercard";
        if (d.StartsWith("34") || d.StartsWith("37")) return "American Express";
        if (d.StartsWith("9792")) return "Troy";
        return "Bilinmeyen";
    }

    /// <summary>Sadece son 4 hane görünür: **** **** **** 1111</summary>
    public static string Mask(string cardNumber)
    {
        string d = Digits(cardNumber);
        return d.Length < 4 ? "****" : "**** **** **** " + d[^4..];
    }

    /// <summary>Son kullanma tarihi geçmemiş mi? (Kart, belirtilen ayın sonuna kadar geçerlidir.)</summary>
    public static bool IsExpiryValid(int month, int year, DateTime today)
    {
        if (month is < 1 or > 12) return false;
        if (year < 100) year += 2000;   // "29" → 2029
        var lastValidDay = new DateTime(year, month, 1).AddMonths(1).AddDays(-1);
        return lastValidDay >= today.Date && year <= today.Year + 20;
    }

    /// <summary>CVV: Amex için 4, diğerleri için 3 rakam.</summary>
    public static bool IsCvvValid(string cvv, string brand) =>
        cvv.All(char.IsDigit) && cvv.Length == (brand == "American Express" ? 4 : 3);
}
