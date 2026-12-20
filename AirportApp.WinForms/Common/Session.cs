using AirportApp.Entities;
using AirportApp.Entities.Enums;

namespace AirportApp.WinForms.Common;

/// <summary>Şu an giriş yapmış kullanıcı. Uygulama boyunca tek bir oturum vardır (static).</summary>
public static class Session
{
    public static AppUser? CurrentUser { get; private set; }

    public static bool IsAdmin => CurrentUser?.Role == UserRole.Admin;

    public static string? Username => CurrentUser?.Username;

    public static void Start(AppUser user) => CurrentUser = user;

    public static void End() => CurrentUser = null;
}
