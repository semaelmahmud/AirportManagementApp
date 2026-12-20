using AirportApp.Data;
using AirportApp.Data.Seed;
using Microsoft.EntityFrameworkCore;

namespace AirportApp.WinForms
{
    internal static class Program
    {
        /// <summary>Uygulamanın giriş noktası.</summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Veritabanı hazır değilse uygulamayı açmanın anlamı yok.
            if (!PrepareDatabase()) return;

            Application.Run(new Form1());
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
                MessageBox.Show(
                    "Veritabanı hazırlanamadı:" + Environment.NewLine + Environment.NewLine + ex.Message,
                    "Airport Management", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
