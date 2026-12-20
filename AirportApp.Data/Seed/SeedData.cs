using AirportApp.Entities;

namespace AirportApp.Data.Seed;

/// <summary>
/// Gerçek dünyaya dayalı örnek veriler: havalimanı kodları ve koordinatları,
/// havayolu kodları ve bilet ön ekleri gerçektir. Yolcu ve personel kayıtları hayalidir.
/// </summary>
public static class SeedData
{
    private const string Turkey = "Türkiye";

    public static List<Airport> Airports() => new()
    {
        Make("IST", "İstanbul Havalimanı", "İstanbul", Turkey, 41.2753, 28.7519),
        Make("SAW", "Sabiha Gökçen Uluslararası Havalimanı", "İstanbul", Turkey, 40.8986, 29.3092),
        Make("ESB", "Ankara Esenboğa Havalimanı", "Ankara", Turkey, 40.1281, 32.9951),
        Make("ADB", "İzmir Adnan Menderes Havalimanı", "İzmir", Turkey, 38.2924, 27.1570),
        Make("AYT", "Antalya Havalimanı", "Antalya", Turkey, 36.8987, 30.8005),
        Make("TZX", "Trabzon Havalimanı", "Trabzon", Turkey, 40.9951, 39.7897),
        Make("GZT", "Gaziantep Havalimanı", "Gaziantep", Turkey, 36.9472, 37.4787),
        Make("DLM", "Dalaman Havalimanı", "Muğla", Turkey, 36.7131, 28.7925),
        Make("LHR", "London Heathrow Havalimanı", "Londra", "Birleşik Krallık", 51.4700, -0.4543),
        Make("CDG", "Paris Charles de Gaulle Havalimanı", "Paris", "Fransa", 49.0097, 2.5479),
        Make("FRA", "Frankfurt Havalimanı", "Frankfurt", "Almanya", 50.0379, 8.5622),
        Make("AMS", "Amsterdam Schiphol Havalimanı", "Amsterdam", "Hollanda", 52.3105, 4.7683),
        Make("FCO", "Roma Fiumicino Havalimanı", "Roma", "İtalya", 41.8003, 12.2389),
        Make("GYD", "Bakü Haydar Aliyev Uluslararası Havalimanı", "Bakü", "Azerbaycan", 40.4675, 50.0467),
        Make("DXB", "Dubai Uluslararası Havalimanı", "Dubai", "Birleşik Arap Emirlikleri", 25.2532, 55.3657),
        Make("JFK", "New York John F. Kennedy Havalimanı", "New York", "ABD", 40.6413, -73.7781),
        Make("ICN", "Seul Incheon Uluslararası Havalimanı", "Seul", "Güney Kore", 37.4602, 126.4407),
    };

    public static List<Airline> Airlines() => new()
    {
        new() { IataCode = "TK", Name = "Türk Hava Yolları", Country = Turkey, TicketPrefix = "235" },
        new() { IataCode = "PC", Name = "Pegasus Hava Yolları", Country = Turkey, TicketPrefix = "624" },
        new() { IataCode = "VF", Name = "AJet", Country = Turkey, TicketPrefix = "235" },
        new() { IataCode = "XQ", Name = "SunExpress", Country = Turkey, TicketPrefix = "564" },
        new() { IataCode = "LH", Name = "Lufthansa", Country = "Almanya", TicketPrefix = "220" },
        new() { IataCode = "KL", Name = "KLM", Country = "Hollanda", TicketPrefix = "074" },
        new() { IataCode = "BA", Name = "British Airways", Country = "Birleşik Krallık", TicketPrefix = "125" },
        new() { IataCode = "EK", Name = "Emirates", Country = "Birleşik Arap Emirlikleri", TicketPrefix = "176" },
    };

    /// <summary>Düşük maliyetli havayolları: fiyatları daha düşük hesaplanır.</summary>
    public static readonly HashSet<string> LowCostAirlines = new() { "PC", "VF" };

    /// <summary>
    /// Her gün uçulan hatlar. Dönüş seferi numarası +1'dir (örnek: TK 2120 gidiş, TK 2121 dönüş).
    /// "record": sadece veri taşıyan, kısa yazılan sınıf.
    /// </summary>
    public record Route(string Airline, string From, string To, int Number, int Hour, int Minute);

    public static readonly List<Route> Routes = new()
    {
        new("TK", "IST", "ESB", 2120, 7, 0),
        new("TK", "IST", "ADB", 2310, 8, 30),
        new("TK", "IST", "AYT", 2410, 9, 15),
        new("TK", "IST", "TZX", 2830, 11, 0),
        new("TK", "IST", "LHR", 1986, 13, 0),
        new("TK", "IST", "CDG", 1822, 10, 30),
        new("TK", "IST", "FRA", 1590, 15, 45),
        new("TK", "IST", "FCO", 1862, 12, 20),
        new("TK", "IST", "GYD", 334, 18, 10),
        new("TK", "IST", "DXB", 760, 16, 30),
        new("TK", "IST", "JFK", 1, 14, 0),
        new("TK", "IST", "ICN", 90, 17, 0),
        new("PC", "SAW", "ESB", 2660, 7, 30),
        new("PC", "SAW", "ADB", 2190, 12, 0),
        new("PC", "SAW", "AYT", 2050, 16, 0),
        new("PC", "SAW", "GZT", 2500, 9, 45),
        new("PC", "SAW", "AMS", 1252, 9, 0),
        new("VF", "SAW", "TZX", 3010, 10, 0),
        new("VF", "ESB", "DLM", 3120, 13, 30),
        new("XQ", "AYT", "FRA", 140, 11, 0),
        new("XQ", "ADB", "FRA", 350, 14, 15),
        new("LH", "FRA", "IST", 1300, 10, 15),
        new("KL", "AMS", "IST", 1955, 12, 0),
        new("BA", "LHR", "IST", 676, 9, 40),
        new("EK", "DXB", "IST", 121, 8, 25),
    };

    public static List<Employee> Employees()
    {
        // (Ad, Soyad, Birim, kaç yıl önce işe girdi)
        var rows = new (string First, string Last, string Department, int Years)[]
        {
            ("Murat", "Koç", "Yönetim", 12), ("Derya", "Aksoy", "Check-in", 6),
            ("Serkan", "Polat", "Check-in", 3), ("Gizem", "Erdem", "Check-in", 1),
            ("Hakan", "Uçar", "Güvenlik", 8), ("Esra", "Kurt", "Güvenlik", 4),
            ("Tolga", "Özkan", "Bagaj", 5), ("Nazlı", "Bulut", "Bagaj", 2),
            ("Kerem", "Acar", "Yer Hizmetleri", 7), ("Pınar", "Tekin", "Yer Hizmetleri", 3),
            ("Volkan", "Ateş", "Bilgi İşlem", 9), ("İrem", "Sarı", "Bilgi İşlem", 2),
        };

        var list = new List<Employee>();
        for (int i = 0; i < rows.Length; i++)
        {
            var r = rows[i];
            list.Add(new Employee
            {
                FirstName = r.First,
                LastName = r.Last,
                Department = r.Department,
                EmployeeNumber = $"P-{1001 + i}",
                HireDate = DateTime.Today.AddYears(-r.Years).AddDays(-i * 17),
                Email = $"{ToAscii(r.First)}.{ToAscii(r.Last)}@airportapp.example",
                Phone = $"+90 212 555 {10 + i:00} {20 + i:00}",
            });
        }
        return list;
    }

    public static List<Passenger> Passengers(Random random)
    {
        // "Ad Soyad|Uyruk" — farklı ülkelerden hayali yolcular.
        string[] rows =
        {
            "Ahmet Yılmaz|Türkiye", "Ayşe Kaya|Türkiye", "Mehmet Demir|Türkiye", "Elif Şahin|Türkiye",
            "Can Çelik|Türkiye", "Zeynep Yıldız|Türkiye", "Emre Aydın|Türkiye", "Selin Öztürk|Türkiye",
            "Burak Arslan|Türkiye", "Merve Doğan|Türkiye", "Oğuz Kılıç|Türkiye", "Fatma Aslan|Türkiye",
            "Cem Korkmaz|Türkiye", "Deniz Güneş|Türkiye", "Ece Yalçın|Türkiye", "Kaan Özdemir|Türkiye",
            "Lukas Müller|Almanya", "Anna Schmidt|Almanya", "Jonas Weber|Almanya", "Lena Fischer|Almanya",
            "Oliver Smith|Birleşik Krallık", "Emily Jones|Birleşik Krallık", "Harry Taylor|Birleşik Krallık",
            "Louis Martin|Fransa", "Chloé Bernard|Fransa", "Hugo Dubois|Fransa",
            "Daan de Vries|Hollanda", "Sanne Jansen|Hollanda",
            "Marco Rossi|İtalya", "Giulia Bianchi|İtalya",
            "Elvin Aliyev|Azerbaycan", "Aysel Hasanova|Azerbaycan",
            "Min-jun Kim|Güney Kore", "Seo-yeon Lee|Güney Kore",
            "Omar Al Mansouri|Birleşik Arap Emirlikleri", "James Miller|ABD", "Sarah Johnson|ABD",
        };

        var list = new List<Passenger>();
        var usedPassports = new HashSet<string>();
        foreach (string row in rows)
        {
            string[] parts = row.Split('|');
            string fullName = parts[0];
            string nationality = parts[1];
            int space = fullName.IndexOf(' ');   // ilk boşluk: ad ile soyadı ayırır

            string passport;
            do
            {
                // Türk pasaportu: U + 8 rakam (U12345678). Diğerleri: 2 harf + 7 rakam.
                passport = nationality == Turkey
                    ? "U" + random.Next(10_000_000, 100_000_000)
                    : $"{(char)('A' + random.Next(26))}{(char)('A' + random.Next(26))}{random.Next(1_000_000, 10_000_000)}";
            } while (!usedPassports.Add(passport));   // aynı numara çıkarsa tekrar üret

            string first = fullName[..space];
            string last = fullName[(space + 1)..];
            list.Add(new Passenger
            {
                FirstName = first,
                LastName = last,
                Nationality = nationality,
                PassportNumber = passport,
                BirthDate = DateTime.Today.AddDays(-random.Next(18 * 365, 70 * 365)),
                Email = $"{ToAscii(first)}.{ToAscii(last)}@example.com",
                Phone = nationality == Turkey
                    ? $"+90 5{random.Next(30, 60)} {random.Next(100, 1000)} {random.Next(10, 100)} {random.Next(10, 100)}"
                    : null,
            });
        }
        return list;
    }

    private static Airport Make(string code, string name, string city, string country, double lat, double lon) =>
        new() { IataCode = code, Name = name, City = city, Country = country, Latitude = lat, Longitude = lon };

    /// <summary>E-posta için Türkçe/özel harfleri İngilizce karşılıklarına çevirir, boşluk ve tireleri siler.</summary>
    private static string ToAscii(string text)
    {
        var map = new Dictionary<char, char>
        {
            ['ç'] = 'c', ['ğ'] = 'g', ['ı'] = 'i', ['ö'] = 'o', ['ş'] = 's', ['ü'] = 'u', ['é'] = 'e',
            ['Ç'] = 'c', ['Ğ'] = 'g', ['İ'] = 'i', ['Ö'] = 'o', ['Ş'] = 's', ['Ü'] = 'u',
        };
        var chars = text.Where(c => c != ' ' && c != '-')
                        .Select(c => map.TryGetValue(c, out char replacement) ? replacement : char.ToLowerInvariant(c));
        return new string(chars.ToArray());
    }
}
