namespace AirportApp.WinForms.Common;

/// <summary>
/// Kişisel verileri ekranda maskeler (KVKK veri minimizasyonu).
/// Yönetici bilgileri tam görür; personel sadece işini yapmaya yetecek kadarını görür.
/// Veritabanındaki değer değişmez, sadece gösterim değişir.
/// </summary>
public static class Masking
{
    /// <summary>Gösterimin maskelenmesi gerekiyor mu? (Yönetici değilse evet.)</summary>
    public static bool Enabled => !Session.IsAdmin;

    /// <summary>"U16685195" → "U16****95"</summary>
    public static string Passport(string? value)
    {
        if (string.IsNullOrEmpty(value) || value.Length <= 4) return new string('*', value?.Length ?? 0);
        return value[..3] + new string('*', value.Length - 5) + value[^2..];
    }

    /// <summary>"burak.arslan@example.com" → "bu***@example.com"</summary>
    public static string Email(string? value)
    {
        if (string.IsNullOrEmpty(value)) return string.Empty;
        int at = value.IndexOf('@');
        if (at <= 0) return "***";
        return value[..Math.Min(2, at)] + "***" + value[at..];
    }

    /// <summary>"+90 553 854 12 31" → "+90 553 *** ** 31" (ilk 7 ve son 2 karakter kalır, rakamlar yıldızlanır).</summary>
    public static string Phone(string? value)
    {
        if (string.IsNullOrEmpty(value)) return string.Empty;
        if (value.Length <= 9) return new string('*', value.Length);
        var chars = value.ToCharArray();
        for (int i = 7; i < chars.Length - 2; i++)
            if (char.IsDigit(chars[i])) chars[i] = '*';
        return new string(chars);
    }

    /// <summary>Yetkiye göre pasaportu tam ya da maskeli verir.</summary>
    public static string PassportFor(string? value) => Enabled ? Passport(value) : value ?? string.Empty;
}
