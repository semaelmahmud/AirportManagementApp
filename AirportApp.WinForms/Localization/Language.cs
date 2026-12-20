namespace AirportApp.WinForms.Localization;

/// <summary>Bir dil: kod, kendi dilindeki adı, kültür (tarih/sayı biçimi) ve yazı yönü.</summary>
public record Language(string Code, string NativeName, string Culture, bool IsRightToLeft)
{
    /// <summary>Açılır listede görünecek metin.</summary>
    public override string ToString() => NativeName;
}
