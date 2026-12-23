# ✈ Airport Management — Havalimanı Yönetim Sistemi

Nesne Tabanlı Programlama dersi dönem projesi. Bir havalimanının günlük operasyonunu yöneten, **C# / Windows Forms / DevExpress** ile yazılmış masaüstü uygulaması: uçuşlar, bilet satışı ve koltuk seçimi, ödeme, check-in, bagaj takibi, yolcu ve personel kayıtları, raporlar, müşteri geri bildirimleri ve yapay zeka desteği.

> **Ders:** YMH219 – Nesne Tabanlı Programlama  
> **Geliştirici:** Sema ELMAHMUD (250541618)  
> **Fakülte / Bölüm:** Fırat Üniversitesi, Teknoloji Fakültesi, Yazılım Mühendisliği  
> **Proje Yürütücüleri:** Dr. Öğr. Üyesi V. Cem BAYDOĞAN, Arş. Gör. Beyzanur DURMUŞ  
> **GitHub Deposu:** https://github.com/semaelmahmud/AirportManagementApp

---

## 📄 Rapor Föyü / Proje Final Raporu

> Projenin resmi final raporu (PDF): **[docs/AirportManagement-Rapor.pdf](docs/AirportManagement-Rapor.pdf)**  
> *(Word sürümü: [docs/AirportManagement-Rapor.docx](docs/AirportManagement-Rapor.docx))*

Fırat Üniversitesi Teknoloji Fakültesi Yazılım Mühendisliği Bölümü **YMH219** rapor şablonu temel alınarak hazırlanan final raporu; kapak, önsöz, özet, içindekiler, GANTT diyagramı, 5 UML diyagramı (kullanım durumu, sınıf, aktivite, sıralama, iletişim), mimari ve OOP eşleştirmesi, gerçek uygulama ekran görüntüleri, ER diyagramı ve tablo şemaları, ML.NET sonuçları, kabul testleri, eksiklik analizi, setup.exe kurulum ve teslim adımları, sonuç (artılar, eksiler, karşılaşılan zorluklar ve çözümleri), kaynaklar ve yapay zekâ kullanım beyanını içerir.

---

## İçindekiler
1. [Özellikler](#özellikler)
2. [Kullanılan teknolojiler](#kullanılan-teknolojiler)
3. [Kurulum ve çalıştırma](#kurulum-ve-çalıştırma)
4. [Mimari](#mimari)
5. [Veritabanı tasarımı](#veritabanı-tasarımı)
6. [OOP kavramlarının kullanımı](#oop-kavramlarının-kullanımı)
7. [Yapay zeka](#yapay-zeka)
8. [Güvenlik](#güvenlik)
9. [Proje yapısı](#proje-yapısı)
10. [Yapay zeka araçlarının geliştirmede kullanımı](#yapay-zeka-araçlarının-geliştirmede-kullanımı)

---

## Özellikler

| Alan | Özellikler |
|---|---|
| **Tanımlar** | Havalimanları ve havayolları için ekle / listele / düzenle / sil (CRUD). 17 gerçek havalimanı (IATA kodu ve koordinatlarıyla), 8 gerçek havayolu (gerçek bilet ön ekleriyle). |
| **Uçuşlar** | Uçuş CRUD, açılır listelerden havayolu/havalimanı seçimi, iki havalimanı arası mesafeyi (Haversine formülü) ve fiyatı otomatik hesaplama, durum renklendirme. |
| **Bilet satışı** | Kendi çizdiğimiz koltuk haritası (Business 1-3. sıra, Ekonomi), koltuk sınıfına göre fiyat, 13 haneli gerçek formatta bilet numarası. |
| **Ödeme** | Kart veya nakit. Kart numarası Luhn algoritmasıyla doğrulanır; **yalnızca son 4 hane saklanır, CVV hiç saklanmaz**. Ödeme sağlayıcısı arayüz üzerinden değiştirilebilir (şu an simülasyon). |
| **Check-in ve bagaj** | Bilet / pasaport numarasıyla yolcu bulma, check-in (kalkışa 24 saatten az kala), bagaj kabulü (23 kg ücretsiz, en fazla 32 kg, fazla bagaj ücreti), bagaj takip (Teslim alındı → Yüklendi → Varışta → Teslim edildi / Kayıp). |
| **Kişiler** | Yolcu ve personel CRUD; personel birimlere göre gruplu. |
| **Raporlar** | DevExpress Reporting ile **QR kodlu PDF e-bilet** ve havayoluna göre gruplu **satış raporu**; DevExpress Charts ile gelir ve günlük satış grafikleri. |
| **Müşteri ilişkileri** | Değerlendirme (1-5 ★), şikayet ve öneri kaydı, yanıtlama; **ML.NET ile duygu analizi ve konu sınıflandırma**; yapay zeka ile özetleme. |
| **Yapay zeka asistanı** | Her ekrandaki "✦ Yardım" düğmesiyle açılan sohbet paneli; veritabanındaki gerçek uçuşlara dayanarak cevap verir. |
| **Kullanıcılar** | Giriş / kayıt, roller (Yönetici, Personel), parola hash'leme, hatalı denemede hesap kilitleme. |
| **Arayüz** | Açık / koyu tema, 10 dil (TR, EN, AR (sağdan sola), ES, IT, FR, RU, DE, NL, KO), TCMB kurlarıyla 8 para birimi, animasyonlu açılış ekranı ve ana sayfa. |

## Kullanılan teknolojiler

| Teknoloji | Sürüm | Kullanım |
|---|---|---|
| **C#** | .NET 10 | Tüm uygulama (yalnızca C#) |
| **Visual Studio** | 2026 | Geliştirme ortamı |
| **Windows Forms** | .NET 10 | Masaüstü arayüz |
| **DevExpress WinForms** | 26.1.7 | GridControl, AccordionControl, LayoutControl, editörler, TransitionManager, temalar |
| **DevExpress Reporting / Charts** | 26.1.7 | PDF e-bilet, satış raporu, grafikler |
| **SQL Server LocalDB** | — | Veritabanı |
| **Entity Framework Core** | 10.0.16 | Code First, migration'lar, ilişkiler |
| **ML.NET** (Microsoft.ML) | 5.0.1 | Duygu analizi ve konu sınıflandırma (uygulama içinde) |
| **Ollama / Anthropic Claude** (isteğe bağlı) | — | Sohbet asistanı için dil modeli (HttpClient ile) |
| **Git / GitHub** | — | Sürüm kontrolü |

## Kurulum ve çalıştırma

### Gerekenler
- Windows 10/11
- Visual Studio 2026 (".NET masaüstü geliştirme" iş yükü) veya .NET 10 SDK
- SQL Server LocalDB (Visual Studio ile birlikte gelir)
- DevExpress 26.1 (deneme veya lisanslı sürüm; NuGet paketleri DevExpress kurulumuyla gelen yerel kaynaktan alınır)

### Adımlar
1. Repoyu klonlayın:
   ```powershell
   git clone https://github.com/semaelmahmud/AirportManagementApp.git
   cd AirportManagementApp
   ```
2. Ayar dosyasını oluşturun: `AirportApp.WinForms\appsettings.example.json` dosyasını **aynı klasöre** `appsettings.json` adıyla kopyalayın ve `SUNUCU_ADI` yerine kendi SQL Server adınızı yazın. LocalDB için:
   ```json
   "AirportDb": "Server=(localdb)\\MSSQLLocalDB;Database=AirportAppDb;Trusted_Connection=True;TrustServerCertificate=True"
   ```
   > `appsettings.json` repoya yüklenmez (`.gitignore`). Bağlantı dizesi ve anahtarlar yalnızca bu dosyada durur.
3. Çalıştırın:
   ```powershell
   dotnet run --project AirportApp.WinForms
   ```
   veya Visual Studio'da `AirportApp.slnx` dosyasını açıp **F5**.
4. **İlk açılışta:**
   - Veritabanı ve tablolar otomatik oluşturulur (EF Core migration'ları) ve örnek veriler eklenir.
   - **İlk Kurulum** penceresi açılır: yönetici hesabını siz oluşturursunuz (koda hazır parola yazılmamıştır).
   - Sonraki personel hesapları giriş ekranındaki **Kayıt ol** bağlantısıyla açılır.

### Yapay zeka ayarları (isteğe bağlı)
ML.NET özellikleri **hiçbir ayar gerektirmez**. Sohbet asistanının gerçek bir dil modeli kullanması için `appsettings.json` içindeki `"Ai"` bölümü:

| `Provider` | Ne gerekir |
|---|---|
| `Offline` | Hiçbir şey. Kurallara dayalı cevaplar. |
| `Ollama` | [ollama.com](https://ollama.com) kurulumu ve `ollama pull llama3.2` (ücretsiz, yerel). |
| `Claude` | Anthropic API anahtarı (`ApiKey`). Anahtar yalnızca `appsettings.json`'a yazılır. |

## Mimari

Katmanlı mimari: **arayüz → iş mantığı / veri erişimi → varlıklar**. Bağımlılıklar tek yönlüdür; alt katman üst katmanı tanımaz.

```
┌───────────────────────────────────────────────┐
│ AirportApp.WinForms   (Arayüz)                │  Formlar, DevExpress ekranları, raporlar,
│                                               │  tema, çeviriler, kendi çizdiğimiz kontroller
└──────────────────────┬────────────────────────┘
                       ▼
┌───────────────────────────────────────────────┐
│ AirportApp.Data       (İş mantığı + veri)     │  DbContext, repository'ler, servisler
│                                               │  (bilet, ödeme, bagaj, giriş, rapor),
│                                               │  yapay zeka (ML.NET, Ollama, Claude)
└──────────────────────┬────────────────────────┘
                       ▼
┌───────────────────────────────────────────────┐
│ AirportApp.Entities   (Varlıklar + kurallar)  │  Varlık sınıfları, enum'lar, doğrulama,
│                                               │  iş kuralları (mesafe, fiyat, koltuk, kart)
└───────────────────────────────────────────────┘
```

Kullanılan tasarım desenleri: **Repository** (`IRepository<T>`), **Template Method** (`BaseEntity.Validate`, `CrudModule<T>`, `EditFormBase<T>`), **Factory** (`PaymentGatewayFactory`, `AiProviderFactory`), **Strategy** (`IPaymentGateway`, `IAiProvider`), **Singleton** (`FeedbackAnalyzer`).

## Veritabanı tasarımı

10 tablo, EF Core Code First ile oluşturulur. Migration'lar: `InitialCreate`, `UsersAndPayments`, `Feedback`.

```mermaid
erDiagram
    AIRLINES ||--o{ FLIGHTS : "işletir"
    AIRPORTS ||--o{ FLIGHTS : "kalkış"
    AIRPORTS ||--o{ FLIGHTS : "varış"
    FLIGHTS ||--o{ TICKETS : "içerir"
    PASSENGERS ||--o{ TICKETS : "satın alır"
    TICKETS ||--o{ BAGGAGES : "taşır"
    TICKETS ||--o| PAYMENTS : "ödenir"
    PASSENGERS |o--o{ FEEDBACKS : "gönderir"

    AIRPORTS {
        int Id PK
        string IataCode UK
        string Name
        string City
        string Country
        float Latitude
        float Longitude
    }
    AIRLINES {
        int Id PK
        string IataCode UK
        string Name
        string Country
        string TicketPrefix
    }
    FLIGHTS {
        int Id PK
        string FlightNumber
        int AirlineId FK
        int DepartureAirportId FK
        int ArrivalAirportId FK
        datetime DepartureTime
        datetime ArrivalTime
        string Gate
        int Capacity
        decimal BasePrice
        int Status
    }
    PASSENGERS {
        int Id PK
        string FirstName
        string LastName
        string PassportNumber UK
        string Nationality
        date BirthDate
        string Email
        string Phone
    }
    EMPLOYEES {
        int Id PK
        string EmployeeNumber UK
        string FirstName
        string LastName
        string Department
        date HireDate
    }
    TICKETS {
        int Id PK
        string TicketNumber UK
        int FlightId FK
        int PassengerId FK
        string SeatNumber
        int SeatClass
        decimal Price
        int Status
        datetime PurchasedAt
    }
    BAGGAGES {
        int Id PK
        string TagNumber UK
        int TicketId FK
        decimal WeightKg
        int Status
    }
    PAYMENTS {
        int Id PK
        int TicketId FK
        decimal Amount
        int Method
        string MaskedCardNumber
        string CardBrand
        string ReferenceNumber UK
        datetime PaidAt
    }
    USERS {
        int Id PK
        string Username UK
        string FullName
        string Email UK
        string PasswordHash
        string PasswordSalt
        int Role
        int FailedLoginCount
        datetime LockoutEnd
    }
    FEEDBACKS {
        int Id PK
        int Type
        int Rating
        string Category
        string Subject
        string Message
        int PassengerId FK
        int Status
        string Response
    }
```

Önemli kurallar:
- Aynı uçuşta aynı koltuk iki kez satılamaz: `(FlightId, SeatNumber)` üzerinde, iptal edilen biletleri hariç tutan **filtreli benzersiz indeks**.
- Bileti olan uçuş/yolcu silinemez (`Restrict`); bilet silinirse bagajları da silinir (`Cascade`).
- Para alanları `decimal(18,2)`; tüm kayıtlar kaydedilmeden önce `Validate()` ile doğrulanır.

## OOP kavramlarının kullanımı

| Kavram | Nerede |
|---|---|
| **Sınıf / nesne** | Tüm varlıklar (`Airport`, `Flight`, `Ticket`…), servisler, formlar |
| **Kapsülleme** | `private` alanlar + kontrollü `set` (ör. `IataCode` otomatik büyük harf); `Ticket.Status` dışarıdan değiştirilemez, yalnızca `MarkAsPaid()`, `CheckIn()`, `Cancel()` metotlarıyla değişir |
| **Kalıtım** | `Passenger : Person : BaseEntity`, `Employee : Person`; `FlightRepository : Repository<Flight>`; `AirportsModule : CrudModule<Airport>`; `SeatMapControl : Control` |
| **Soyut sınıf** | `BaseEntity`, `Person`, `CrudModule<T>`, `EditFormBase<T>`, `AuthFormBase` |
| **Arayüz** | `IValidatable`, `IRepository<T>`, `IPaymentGateway`, `IAiProvider`, `IEntityTypeConfiguration<T>` |
| **Çok biçimlilik** | `DisplayName`, `Role`, `AddValidationErrors` her alt sınıfta farklı (`override`); `IPaymentGateway` ve `IAiProvider` farklı uygulamalarla aynı şekilde kullanılır |
| **Generic yapılar** | `Repository<T>`, `CrudModule<T>`, `EditFormBase<T>`, `List<T>`, `Dictionary<TKey, TValue>` |
| **Koleksiyonlar / LINQ** | Raporlarda `GroupBy`, `Sum`, `Average`; filtreleme ve sıralama |
| **Hata yönetimi** | `try/catch`; kendi hata sınıflarımız `EntityValidationException`, `DataOperationException`, `BusinessRuleException` |
| **Olaylar (event) / delegeler** | `SeatMapControl.SelectedSeatChanged`, `Action<T>` / `Func<T>` parametreleri |

## Yapay zeka

1. **ML.NET (uygulama içinde, kurulum gerektirmez)** — `AirportApp.Data/Ml`
   - Geri bildirimlerin **duygu analizi** (Olumlu / Olumsuz / Nötr) ve **konu sınıflandırması** (8 kategori).
   - `FeaturizeText` + `SdcaMaximumEntropy`; 72 örnek cümleyle her açılışta eğitilir, doğruluk **5 katlı çapraz doğrulama** ile ölçülür (Değerlendirme ekranı → "ML Modeli").
2. **Sohbet asistanı** — `AirportApp.Data/Ai`
   - Soruyla ilgili uçuşları ve kuralları veritabanından alıp dil modeline bağlam olarak verir; model bu bilgilere dayanarak cevaplar.
   - Sağlayıcılar `IAiProvider` arayüzüyle değiştirilebilir: **Ollama** (yerel), **Claude** (bulut, HttpClient), **çevrimdışı** (kurallara dayalı).
   - Geri bildirimleri **özetleme** (yönetime aksiyon önerileriyle).
   - **Gizlilik:** Dil modeline yolcu adı, pasaport veya kart bilgisi gönderilmez.

## Güvenlik

- **Gizli bilgiler repoda yok:** bağlantı dizesi ve API anahtarları yalnızca `.gitignore`'daki `appsettings.json` dosyasında; repoda boş şablon (`appsettings.example.json`) var.
- **Parolalar:** PBKDF2 (SHA-256, 100.000 tekrar) + kullanıcıya özel salt; sabit süreli karşılaştırma. 5 hatalı denemede hesap 5 dakika kilitlenir.
- **Kart bilgisi:** yalnızca maskelenmiş numara (`**** **** **** 1111`) saklanır; CVV saklanmaz, pencere kapanınca bellekten temizlenir.
- **Koda gömülü parola yok:** yönetici hesabı ilk açılışta kullanıcı tarafından oluşturulur.

## Proje yapısı

```
AirportApp.slnx
├── AirportApp.Entities/     Varlıklar, enum'lar, iş kuralları (Rules/)
├── AirportApp.Data/         DbContext, Configurations/, Migrations/, Repositories/,
│                            Services/, Payments/, Security/, Ai/, Ml/, Seed/
└── AirportApp.WinForms/     MainForm, Modules/ (ekranlar), Editors/ (formlar), Forms/,
                             Controls/ (kendi kontrollerimiz), Reports/, Theme/,
                             Localization/ (10 dil), Common/
```

## Yapay zeka araçlarının geliştirmede kullanımı

Föyün akademik dürüstlük maddesi gereği: Bu projenin geliştirilmesinde **Anthropic Claude** yapay zeka asistanından yardım alınmıştır (kod yazımı, tasarım ve hata ayıklama). Kod adım adım birlikte geliştirilmiş, her adım çalıştırılıp test edilmiş ve commit geçmişinde süreç içinde kaydedilmiştir. Ayrıntılar yazılı raporda yer almaktadır.

---

> **Not:** Uygulamadaki yolcu, personel ve geri bildirim kayıtları **hayalidir** (örnek veri). Havalimanı/havayolu kodları ve koordinatları gerçektir. E-bilet bir ders projesi çıktısıdır, gerçek seyahat belgesi değildir. DevExpress bileşenleri ayrı lisansa tabidir ve repoya dahil değildir.
