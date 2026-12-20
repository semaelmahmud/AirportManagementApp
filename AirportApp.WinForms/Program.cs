using AirportApp.Data;
using AirportApp.Data.Seed;
using AirportApp.Data.Services;
using AirportApp.WinForms.Common;
using AirportApp.WinForms.Forms;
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

            // İlk açılış: hiç kullanıcı yoksa yönetici hesabı oluşturulur.
            // (Koda hazır bir parola yazmıyoruz; föy kuralı: parolalar koda/repoya girmez.)
            if (!EnsureAdministrator()) return;

            // Giriş döngüsü: "Çıkış Yap" denirse tekrar giriş ekranı gelir.
            while (true)
            {
                using var login = new LoginForm();
                if (login.ShowDialog() != DialogResult.OK || login.User is null) return;

                Session.Start(login.User);
                using var main = new MainForm();
                Application.Run(main);
                Session.End();

                if (!main.LogoutRequested) return;   // pencere kapatıldıysa uygulamadan çık
            }
        }

        private static bool EnsureAdministrator()
        {
            if (new AuthService().HasAnyUser()) return true;

            XtraMessageBox.Show(
                "Hoş geldiniz! Uygulama ilk kez açılıyor." + Environment.NewLine +
                "Lütfen yönetici (admin) hesabını oluşturun.",
                "İlk Kurulum", MessageBoxButtons.OK, MessageBoxIcon.Information);

            using var form = new RegisterForm(firstAdmin: true);
            return form.ShowDialog() == DialogResult.OK;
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
