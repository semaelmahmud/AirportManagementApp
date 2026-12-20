using System.IO;
using System.Text.Json;

namespace AirportApp.WinForms.Common;

/// <summary>
/// Kullanıcının seçtiği dil, para birimi ve tema. Bilgisayarda
/// %AppData%\AirportApp\preferences.json dosyasında saklanır (repoya girmez).
/// </summary>
public class UserPreferences
{
    public string Language { get; set; } = "tr";
    public string Currency { get; set; } = "TRY";
    public bool DarkTheme { get; set; } = true;

    private static string FilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "AirportApp", "preferences.json");

    /// <summary>Uygulama boyunca kullanılan tek tercih nesnesi.</summary>
    public static UserPreferences Current { get; private set; } = new();

    public static void Load()
    {
        try
        {
            if (File.Exists(FilePath))
                Current = JsonSerializer.Deserialize<UserPreferences>(File.ReadAllText(FilePath)) ?? new();
        }
        catch
        {
            Current = new();   // dosya bozuksa varsayılanlarla devam
        }
    }

    public static void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(Current, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch { /* kaydedilemezse uygulama yine çalışır */ }
    }
}
