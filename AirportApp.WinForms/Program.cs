using AirportApp.Data;
using AirportApp.Data.Seed;
using System.Globalization;
using AirportApp.WinForms.Theme;
using DevExpress.XtraEditors;
using Microsoft.EntityFrameworkCore;

namespace AirportApp.WinForms
{
    internal static class Program
    {
        /// <summary>Uygulamanın giriş noktası.</summary>
        [STAThread]
        static void Main()
        {
            // Uygulama dili Türkçe: tarihler "20 Aralık 2026", sayılar "1.250,50" biçiminde görünür.
            var turkish = new CultureInfo("tr-TR");
            CultureInfo.DefaultThreadCurrentCulture = turkish;
            CultureInfo.DefaultThreadCurrentUICulture = turkish;
            Thread.CurrentThread.CurrentCulture = turkish;
            Thread.CurrentThread.CurrentUICulture = turkish;

            ApplicationConfiguration.Initialize();
            AppTheme.Apply();   // DevExpress teması ve yazı tipi

            // Veritabanı hazır değilse uygulamayı açmanın anlamı yok.
            if (!PrepareDatabase()) return;

            Application.Run(new MainForm());
        }

        /// <summary>
        /// Eksik migration'ları uygular (veritabanı yoksa oluşturur),
        /// veritabanı boşsa örnek verileri ekler.
        /// </summary>
        private static bool PrepareDatabase()
        {
            try
            {
                using var db = new AirportDbContext();
                db.Database.Migrate();
                DataSeeder.Seed(db);
                return true;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    "Veritabanı hazırlanamadı:" + Environment.NewLine + Environment.NewLine + ex.Message,
                    "Airport Management", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
