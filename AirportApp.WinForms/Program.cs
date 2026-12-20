using AirportApp.Data.Seed;
using AirportApp.Data.Services;
using AirportApp.Data;
using AirportApp.WinForms.Common;
using AirportApp.WinForms.Forms;
using AirportApp.WinForms.Localization;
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
            ApplicationConfiguration.Initialize();

            // Kullanıcı tercihleri: dil (tarih/sayı biçimi de buna göre), para birimi, tema.
            UserPreferences.Load();
            L.SetLanguage(UserPreferences.Current.Language);
            Money.SetCurrency(UserPreferences.Current.Currency);
            AppTheme.Apply(UserPreferences.Current.DarkTheme);   // DevExpress teması ve yazı tipi

            // Açılış ekranı görünürken veritabanı arka planda hazırlanır.
            // Veritabanı hazır değilse uygulamayı açmanın anlamı yok.
            if (!PrepareDatabaseWithSplash()) return;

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
        /// Açılış ekranını gösterir; veritabanı işini ayrı bir iş parçacığında (Task) yapar.
        /// Böylece pencere donmaz ve animasyon akmaya devam eder.
        /// </summary>
        private static bool PrepareDatabaseWithSplash()
        {
            Exception? error = null;
            using (var splash = new SplashForm())
            {
                splash.Show();
                var started = DateTime.Now;
                var task = Task.Run(() =>
                {
                    try
                    {
                        using var db = new AirportDbContext();
                        db.Database.Migrate();
                        DataSeeder.Seed(db);
                        DataSeeder.SeedFeedback(db);
                        CurrencyService.Refresh();   // TCMB kurları (internet yoksa önbellek/yaklaşık)
                        _ = AirportApp.Data.Ml.FeedbackAnalyzer.Instance;   // ML.NET modellerini şimdi eğit
                    }
                    catch (Exception ex)
                    {
                        error = ex;
                    }
                });

                // İş bitene kadar (ve en az 1,5 sn) pencere olaylarını işlemeye devam et.
                while (!task.IsCompleted || DateTime.Now - started < TimeSpan.FromSeconds(1.5))
                {
                    Application.DoEvents();
                    Thread.Sleep(15);
                }
                splash.Close();
            }

            if (error is null) return true;
            XtraMessageBox.Show(
                "Veritabanı hazırlanamadı:" + Environment.NewLine + Environment.NewLine + error.Message,
                "Airport Management", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }
}
