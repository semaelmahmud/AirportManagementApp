using AirportApp.Data.Security;
using AirportApp.Entities;
using AirportApp.Entities.Enums;

namespace AirportApp.Data.Services;

/// <summary>Kayıt olma ve giriş yapma.</summary>
public class AuthService
{
    public const int MaxFailedAttempts = 5;
    public static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(5);

    /// <summary>Veritabanında hiç kullanıcı var mı? (İlk açılışta yönetici oluşturmak için.)</summary>
    public bool HasAnyUser()
    {
        using var db = new AirportDbContext();
        return db.Users.Any();
    }

    public AppUser Register(string username, string fullName, string email,
        string password, string passwordAgain, UserRole role)
    {
        if (password != passwordAgain)
            throw new BusinessRuleException("Parolalar eşleşmiyor.");
        if (PasswordHasher.CheckStrength(password) is string weakness)
            throw new BusinessRuleException(weakness);

        var (hash, salt) = PasswordHasher.Hash(password);
        var user = new AppUser
        {
            Username = username,
            FullName = fullName.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            PasswordHash = hash,
            PasswordSalt = salt,
            Role = role,
        };

        using var db = new AirportDbContext();
        if (db.Users.Any(u => u.Username == user.Username))
            throw new BusinessRuleException("Bu kullanıcı adı zaten alınmış.");
        if (db.Users.Any(u => u.Email == user.Email))
            throw new BusinessRuleException("Bu e-posta adresiyle kayıtlı bir hesap var.");

        db.Users.Add(user);
        db.SaveChanges();   // kurallar (AppUser.Validate) burada da kontrol edilir
        return user;
    }

    /// <summary>
    /// Giriş. Hatalı denemeler sayılır; 5. hatada hesap 5 dakika kilitlenir.
    /// Güvenlik için "kullanıcı yok" ile "parola yanlış" aynı mesajı verir.
    /// </summary>
    public AppUser Login(string username, string password)
    {
        const string wrongCredentials = "Kullanıcı adı veya parola hatalı.";
        string key = username.Trim().ToLowerInvariant();

        using var db = new AirportDbContext();
        AppUser user = db.Users.FirstOrDefault(u => u.Username == key)
            ?? throw new BusinessRuleException(wrongCredentials);

        if (!user.IsActive)
            throw new BusinessRuleException("Bu hesap devre dışı bırakılmış. Yöneticinizle görüşün.");
        if (user.IsLockedOut)
            throw new BusinessRuleException($"Çok fazla hatalı deneme yapıldı. Hesap {user.LockoutEnd:HH:mm} saatine kadar kilitli.");

        if (!PasswordHasher.Verify(password, user.PasswordHash, user.PasswordSalt))
        {
            user.FailedLoginCount++;
            int remaining = MaxFailedAttempts - user.FailedLoginCount;
            if (remaining <= 0)
            {
                user.LockoutEnd = DateTime.Now + LockoutDuration;
                user.FailedLoginCount = 0;
            }
            db.SaveChanges();
            throw new BusinessRuleException(remaining > 0
                ? $"{wrongCredentials} (Kalan deneme: {remaining})"
                : $"Çok fazla hatalı deneme. Hesap {LockoutDuration.TotalMinutes:0} dakika kilitlendi.");
        }

        user.FailedLoginCount = 0;
        user.LockoutEnd = null;
        user.LastLoginAt = DateTime.Now;
        db.SaveChanges();
        return user;
    }
}
