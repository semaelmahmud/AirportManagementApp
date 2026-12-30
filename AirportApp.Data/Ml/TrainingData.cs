namespace AirportApp.Data.Ml;

/// <summary>
/// Modellerin eğitim verisi: elle yazılmış örnek geri bildirim cümleleri.
/// Her cümlenin duygusu (Olumlu/Olumsuz/Nötr) ve konusu (kategori) bellidir.
/// Model bu örneklerden kelime kalıplarını öğrenir ve yeni cümleleri sınıflandırır.
/// </summary>
public static class TrainingData
{
    public record Sample(string Text, string Sentiment, string Category);

    public const string Positive = "Olumlu";
    public const string Negative = "Olumsuz";
    public const string Neutral = "Nötr";

    public static readonly Sample[] Samples =
    {
        // Check-in
        new("Check-in işlemi çok hızlı ve sorunsuzdu", Positive, "Check-in"),
        new("Check-in kuyruğu bir saatten uzundu, çok yorulduk", Negative, "Check-in"),
        new("Check-in masaları sabah erken saatte açılıyor", Neutral, "Check-in"),
        new("Online check-in sistemi hata verdi, biniş kartımı alamadım", Negative, "Check-in"),
        new("Kiosklardan biniş kartı almak çok kolaydı", Positive, "Check-in"),
        new("Check-in için kaç saat önce gelmem gerektiğini sormak istiyorum", Neutral, "Check-in"),
        new("Check-in görevlisi işlemimi dakikalar içinde bitirdi", Positive, "Check-in"),
        new("Check-in bankosunda sadece bir görevli vardı, sıra hiç ilerlemedi", Negative, "Check-in"),
        new("Mobil check-in ile koltuğumu seçtim", Neutral, "Check-in"),
        // Bagaj
        new("Bagajım hasarlı geldi, tekerleği kırılmış", Negative, "Bagaj"),
        new("Bagajım bantta çok çabuk çıktı", Positive, "Bagaj"),
        new("Valizim kayboldu ve kimse bilgi vermiyor", Negative, "Bagaj"),
        new("Bagaj teslim alanı kalabalıktı ama düzenliydi", Neutral, "Bagaj"),
        new("Kayıp bagajım ertesi gün evime teslim edildi, teşekkürler", Positive, "Bagaj"),
        new("Fazla bagaj ücreti çok yüksekti", Negative, "Bagaj"),
        new("Bagaj hakkımın kaç kilo olduğunu öğrenmek istiyorum", Neutral, "Bagaj"),
        new("Bagaj takip sistemi sayesinde valizimin yerini gördüm", Positive, "Bagaj"),
        new("Bagajım yanlışlıkla başka bir şehre gönderilmiş", Negative, "Bagaj"),
        // Personel
        new("Personel çok kibar ve yardımseverdi", Positive, "Personel"),
        new("Görevli bana kaba davrandı ve bağırdı", Negative, "Personel"),
        new("Danışma masasındaki görevli sorularımı cevapladı", Neutral, "Personel"),
        new("Tekerlekli sandalye hizmeti veren ekip harikaydı", Positive, "Personel"),
        new("Personel İngilizce bilmiyordu, anlaşamadık", Negative, "Personel"),
        new("Görevliler çok güler yüzlüydü", Positive, "Personel"),
        new("Görevliler telefonla ilgileniyordu, bizimle hiç ilgilenmedi", Negative, "Personel"),
        new("Danışma personelinin çalışma saatlerini öğrenmek istiyorum", Neutral, "Personel"),
        new("Yaşlı annemle ilgilenen görevliye çok teşekkür ederim", Positive, "Personel"),
        // Rötar
        new("Uçuşum iki saat rötar yaptı ve bilgi verilmedi", Negative, "Rötar"),
        new("Rötar olmasına rağmen yemek kuponu verildi, teşekkürler", Positive, "Rötar"),
        new("Uçuş saatinin değişip değişmediğini sormak istiyorum", Neutral, "Rötar"),
        new("Uçağımız tam zamanında kalktı", Positive, "Rötar"),
        new("Rötar yüzünden aktarma uçuşumu kaçırdım", Negative, "Rötar"),
        new("Ekranlarda gecikme bilgisi güncellenmedi", Negative, "Rötar"),
        new("Kalkış saati yarım saat ileri alındı", Neutral, "Rötar"),
        new("Gecikme olunca mesajla bilgilendirildim, çok iyi", Positive, "Rötar"),
        new("Saatlerce kapıda bekletildik, uçak gelmedi", Negative, "Rötar"),
        // Güvenlik
        new("Güvenlik kontrolü çok uzun sürdü", Negative, "Güvenlik"),
        new("Güvenlik noktası hızlı ve düzenliydi", Positive, "Güvenlik"),
        new("Sıvı taşıma kurallarını öğrenmek istiyorum", Neutral, "Güvenlik"),
        new("Güvenlik görevlisi çantamı özensizce karıştırdı", Negative, "Güvenlik"),
        new("Güvenlikte x-ray sayısı artırılmış, hiç beklemedik", Positive, "Güvenlik"),
        new("Güvenlik kontrolünde ayakkabı çıkarmak gerekiyor mu", Neutral, "Güvenlik"),
        new("Güvenlik kuyruğunda bir saat bekledik", Negative, "Güvenlik"),
        new("Güvenlik ekibi çok profesyoneldi", Positive, "Güvenlik"),
        new("Pasaport kontrolünde yeni kapılar açılmış", Neutral, "Güvenlik"),
        // Temizlik
        new("Tuvaletler çok kirliydi", Negative, "Temizlik"),
        new("Terminal tertemizdi", Positive, "Temizlik"),
        new("Bekleme salonundaki koltuklar lekeliydi", Negative, "Temizlik"),
        new("Temizlik görevlileri sürekli dolaşıyordu, her yer pırıl pırıldı", Positive, "Temizlik"),
        new("Çöp kutuları taşmıştı", Negative, "Temizlik"),
        new("Tuvaletlerin yerini gösteren tabela göremedim", Neutral, "Temizlik"),
        new("Bebek bakım odası temiz ve ferahtı", Positive, "Temizlik"),
        new("Lavabolarda sabun ve kağıt havlu yoktu", Negative, "Temizlik"),
        new("Mescidin temizlik saatlerini öğrenmek istiyorum", Neutral, "Temizlik"),
        // Yeme-İçme
        new("Kafelerdeki fiyatlar çok pahalı", Negative, "Yeme-İçme"),
        new("Restoranlardaki yemekler çok lezzetliydi", Positive, "Yeme-İçme"),
        new("Bir şişe su için çok para ödedim", Negative, "Yeme-İçme"),
        new("Gece açık olan bir kafe var mı", Neutral, "Yeme-İçme"),
        new("Vegan yemek seçeneklerinin olması çok güzel", Positive, "Yeme-İçme"),
        new("Aldığım sandviç bayattı", Negative, "Yeme-İçme"),
        new("Kahve çok güzeldi, servis hızlıydı", Positive, "Yeme-İçme"),
        new("Yemek alanında oturacak yer yoktu", Negative, "Yeme-İçme"),
        new("Restoranların çalışma saatlerini sormak istiyorum", Neutral, "Yeme-İçme"),
        // Diğer
        new("Ücretsiz internet çok yavaştı", Negative, "Diğer"),
        new("Şarj istasyonları yeterliydi", Positive, "Diğer"),
        new("Otoparkın saatlik ücretini öğrenmek istiyorum", Neutral, "Diğer"),
        new("Havalimanına ulaşım çok kolaydı", Positive, "Diğer"),
        new("Tabelalar kafa karıştırıcıydı, kapımı bulamadım", Negative, "Diğer"),
        new("Duty free mağazasında çok güzel ürünler vardı", Positive, "Diğer"),
        new("Kayıp eşya bürosu nerede", Neutral, "Diğer"),
        new("Wi-Fi bağlantısı sürekli koptu", Negative, "Diğer"),
        new("Havalimanı genel olarak çok konforlu", Positive, "Diğer"),
        // Ek örnekler: olumsuzluk ekleri (-medi, -madı), birden fazla sorun içeren uzun cümleler
        new("Bagajım çok geç geldi ve kimse ilgilenmedi", Negative, "Bagaj"),
        new("Valizim kırık geldi, çok kötü bir deneyimdi", Negative, "Bagaj"),
        new("Bagajım saatlerce gelmedi ve görevliler yardım etmedi", Negative, "Bagaj"),
        new("Valizimin sapı kopmuş, hiç memnun kalmadım", Negative, "Bagaj"),
        new("Bagaj bandı bozuldu, bir saat bekledik", Negative, "Bagaj"),
        new("Bagajım sağlam ve zamanında geldi, çok memnunum", Positive, "Bagaj"),
        new("Bagaj teslimi çok hızlıydı, hiç beklemedik", Positive, "Bagaj"),
        new("Personel hiç yardımcı olmadı ve çok ilgisizdi", Negative, "Personel"),
        new("Görevli sorumu cevaplamadı ve beni başka yere gönderdi", Negative, "Personel"),
        new("Personel kaba ve sabırsızdı, çok kötü davrandılar", Negative, "Personel"),
        new("Görevli sorunumu hemen çözdü, çok memnun kaldım", Positive, "Personel"),
        new("Personel çok ilgiliydi ve her şeyi açıkladı", Positive, "Personel"),
        new("Uçuşum iptal edildi ve hiçbir açıklama yapılmadı", Negative, "Rötar"),
        new("Uçak çok geç kalktı, toplantımı kaçırdım", Negative, "Rötar"),
        new("Gecikme çok uzundu ve kimse bilgi vermedi", Negative, "Rötar"),
        new("Uçuşumuz erken indi, harika bir yolculuktu", Positive, "Rötar"),
        new("Check-in sistemi çalışmadı ve uçağı neredeyse kaçırdım", Negative, "Check-in"),
        new("Check-in çok yavaştı ve görevli ilgilenmedi", Negative, "Check-in"),
        new("Check-in işlemi beklediğimden çok daha kolaydı", Positive, "Check-in"),
        new("Güvenlik görevlisi çok kaba davrandı ve eşyalarımı dağıttı", Negative, "Güvenlik"),
        new("Güvenlikte çok bekledik ve sıra hiç ilerlemedi", Negative, "Güvenlik"),
        new("Tuvaletler berbattı ve hiç temizlenmemişti", Negative, "Temizlik"),
        new("Bekleme salonu kirli ve çok kötü kokuyordu", Negative, "Temizlik"),
        new("Yemekler soğuktu ve fiyatlar çok yüksekti", Negative, "Yeme-İçme"),
        new("Kafede sipariş ettiğim yemek hiç gelmedi", Negative, "Yeme-İçme"),
        new("İnternet hiç çalışmadı ve şarj prizleri bozuktu", Negative, "Diğer"),
        new("Her şey çok güzeldi, tekrar bu havalimanını tercih ederim", Positive, "Diğer"),
        new("Hiç memnun kalmadım, bir daha gelmem", Negative, "Diğer"),
    };
}
