using AirportApp.Entities.Common;
using AirportApp.Entities.Enums;

namespace AirportApp.Entities;

/// <summary>
/// Uygulamaya giriş yapan kullanıcı. Parola ASLA düz metin saklanmaz:
/// sadece PBKDF2 ile üretilmiş hash ve rastgele "salt" saklanır.
/// </summary>
public class AppUser : BaseEntity
{
    private string _username = string.Empty;

    /// <summary>Kullanıcı adı. Küçük harfe çevrilir; girişte büyük/küçük harf fark etmez.</summary>
    public string Username
    {
        get => _username;
        set => _username = Clean(value).ToLowerInvariant();
    }

    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    /// <summary>Parolanın hash'i (Base64).</summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>Her kullanıcıya özel rastgele değer (Base64). Aynı parolalar farklı hash üretir.</summary>
    public string PasswordSalt { get; set; } = string.Empty;

    public UserRole Role { get; set; } = UserRole.Staff;
    public bool IsActive { get; set; } = true;
    public DateTime? LastLoginAt { get; set; }

    /// <summary>Art arda hatalı giriş sayısı. Başarılı girişte sıfırlanır.</summary>
    public int FailedLoginCount { get; set; }

    /// <summary>Bu zamana kadar hesap kilitli (çok fazla hatalı denemeden sonra).</summary>
    public DateTime? LockoutEnd { get; set; }

    public bool IsLockedOut => LockoutEnd.HasValue && LockoutEnd.Value > DateTime.Now;

    public override string DisplayName => $"{FullName} ({Username})";

    protected override void AddValidationErrors(List<string> errors)
    {
        if (Username.Length < 3 || !Username.All(c => char.IsLetterOrDigit(c) || c is '.' or '_'))
            errors.Add("Kullanıcı adı en az 3 karakter olmalı; sadece harf, rakam, nokta ve alt çizgi içerebilir.");
        if (FullName.Trim().Length < 3) errors.Add("Ad soyad en az 3 karakter olmalıdır.");
        if (!Email.Contains('@') || !Email.Contains('.')) errors.Add("E-posta adresi geçersiz.");
        if (string.IsNullOrEmpty(PasswordHash) || string.IsNullOrEmpty(PasswordSalt))
            errors.Add("Parola belirlenmemiş.");
    }
}
