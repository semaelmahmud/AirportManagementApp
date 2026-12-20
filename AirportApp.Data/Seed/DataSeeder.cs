using AirportApp.Entities;
using AirportApp.Entities.Enums;
using AirportApp.Entities.Rules;

namespace AirportApp.Data.Seed;

/// <summary>
/// Veritabanı boşsa örnek verileri ekler. Uygulama her açıldığında çağrılır;
/// veri zaten varsa hiçbir şey yapmaz.
/// </summary>
public static class DataSeeder
{
    /// <summary>Veri eklediyse true, veritabanı zaten doluysa false döner.</summary>
    public static bool Seed(AirportDbContext db)
    {
        if (db.Airports.Any()) return false;

        // Sabit tohum (2026): her kurulumda aynı "rastgele" veriler üretilir.
        var random = new Random(2026);

        // Transaction: ya hepsi eklenir ya hiçbiri. Yarıda hata olursa geri alınır.
        using var transaction = db.Database.BeginTransaction();

        // 1) Bağımsız tablolar. SaveChanges sonrası her kaydın Id'si oluşur.
        var airports = SeedData.Airports();
        var airlines = SeedData.Airlines();
        var passengers = SeedData.Passengers(random);
        db.Airports.AddRange(airports);
        db.Airlines.AddRange(airlines);
        db.Employees.AddRange(SeedData.Employees());
        db.Passengers.AddRange(passengers);
        db.SaveChanges();

        // 2) Uçuşlar (havalimanı ve havayolu Id'lerine ihtiyaç duyar).
        var flights = CreateFlights(airports, airlines, random);
        db.Flights.AddRange(flights);
        db.SaveChanges();

        // 3) Biletler (uçuş ve yolcu Id'lerine ihtiyaç duyar).
        var tickets = CreateTickets(flights, airlines, passengers, random);
        db.Tickets.AddRange(tickets);
        db.SaveChanges();

        // 4) Bagajlar (bilet Id'lerine ihtiyaç duyar).
        db.Baggages.AddRange(CreateBaggages(tickets, flights, airlines, random));
        db.SaveChanges();

        transaction.Commit();
        return true;
    }

    /// <summary>
    /// Örnek geri bildirimler (HAYALİ, demo amaçlı). Tablo boşsa eklenir; mevcut veritabanlarında da çalışır.
    /// </summary>
    public static void SeedFeedback(AirportDbContext db)
    {
        if (db.Feedbacks.Any() || !db.Passengers.Any()) return;

        var passengerIds = db.Passengers.OrderBy(p => p.Id).Select(p => p.Id).Take(12).ToList();
        var samples = new (FeedbackType Type, int? Rating, string Category, string Subject, string Message)[]
        {
            (FeedbackType.Review, 5, "Personel", "Check-in çok hızlıydı", "Check-in masasındaki personel çok ilgiliydi, işlemim 3 dakikada bitti. Teşekkürler."),
            (FeedbackType.Review, 4, "Temizlik", "Terminal temiz ve ferah", "Bekleme salonu temizdi, oturacak yer bulmak kolaydı. Sadece şarj noktaları az."),
            (FeedbackType.Complaint, null, "Bagaj", "Bagajım geç geldi", "İstanbul'a indikten sonra bagajım bantta 50 dakika sonra çıktı. Bilgilendirme yapılmadı."),
            (FeedbackType.Complaint, null, "Rötar", "Rötar duyurusu yapılmadı", "Uçuşum 1 saat rötar yaptı ama kapıda hiçbir anons yapılmadı, ekranlar da güncellenmedi."),
            (FeedbackType.Suggestion, null, "Diğer", "Daha fazla şarj istasyonu", "Kapı bölgelerine daha fazla telefon şarj istasyonu eklenirse çok iyi olur."),
            (FeedbackType.Review, 3, "Check-in", "Kuyruk uzundu", "Sabah saatlerinde check-in kuyruğu uzundu, bir masa daha açılabilirdi."),
            (FeedbackType.Review, 5, "Bagaj", "Kayıp bagajım bulundu", "Kayıp bildirdiğim bagajım ertesi gün adresime teslim edildi. Süreç çok iyi yönetildi."),
            (FeedbackType.Complaint, null, "Personel", "Güvenlik noktasında kaba davranış", "Güvenlik kontrolünde görevli personel yaşlı annemle kaba bir şekilde konuştu."),
            (FeedbackType.Suggestion, null, "Check-in", "Mobil biniş kartı", "Biniş kartının telefona gönderilmesi kağıt israfını önler, kuyrukları da kısaltır."),
            (FeedbackType.Review, 2, "Rötar", "Bilgilendirme yetersiz", "Rötar olduğunda yeni kalkış saatini ancak görevliye sorarak öğrenebildim."),
            (FeedbackType.Review, 4, "Personel", "Yardımsever ekip", "Tekerlekli sandalye hizmeti zamanında geldi, ekip çok yardımseverdi."),
            (FeedbackType.Suggestion, null, "Temizlik", "Su doldurma noktaları", "Güvenlikten sonra ücretsiz su doldurma noktaları olursa plastik şişe kullanımı azalır."),
        };

        for (int i = 0; i < samples.Length; i++)
        {
            var s = samples[i];
            var feedback = new Feedback
            {
                Type = s.Type,
                Rating = s.Rating,
                Category = s.Category,
                Subject = s.Subject,
                Message = s.Message,
                PassengerId = passengerIds[i % passengerIds.Count],
                CreatedAt = DateTime.Now.AddDays(-(samples.Length - i) * 2).AddHours(-i),
            };
            if (i % 3 == 0)
                feedback.Respond("Geri bildiriminiz için teşekkür ederiz; ilgili birime iletildi.", "sistem", resolve: i % 2 == 0);
            db.Feedbacks.Add(feedback);
        }
        db.SaveChanges();
    }

    /// <summary>3 gün öncesinden 12 gün sonrasına kadar her hat için gidiş + dönüş seferi.</summary>
    private static List<Flight> CreateFlights(List<Airport> airports, List<Airline> airlines, Random random)
    {
        var airportByCode = airports.ToDictionary(a => a.IataCode);
        var airlineByCode = airlines.ToDictionary(a => a.IataCode);
        var flights = new List<Flight>();

        for (int day = -3; day <= 12; day++)
        {
            DateTime date = DateTime.Today.AddDays(day);
            foreach (var route in SeedData.Routes)
            {
                Airline airline = airlineByCode[route.Airline];
                Airport from = airportByCode[route.From];
                Airport to = airportByCode[route.To];

                double km = GeoCalculator.DistanceKm(from, to);
                bool domestic = from.Country == to.Country;
                bool lowCost = SeedData.LowCostAirlines.Contains(route.Airline);
                TimeSpan duration = GeoCalculator.EstimatedDuration(km);
                int capacity = km > 4000 ? 300 : lowCost ? 189 : 180;

                // Gidiş
                DateTime departure = date.AddHours(route.Hour).AddMinutes(route.Minute);
                flights.Add(NewFlight($"{route.Airline} {route.Number}", airline, from, to,
                    departure, duration, capacity, FareCalculator.Calculate(km, domestic, lowCost, departure), random));

                // Dönüş: varıştan 1 saat sonra aynı uçakla geri döner.
                DateTime returnDeparture = departure + duration + TimeSpan.FromHours(1);
                flights.Add(NewFlight($"{route.Airline} {route.Number + 1}", airline, to, from,
                    returnDeparture, duration, capacity, FareCalculator.Calculate(km, domestic, lowCost, returnDeparture), random));
            }
        }
        return flights;
    }

    private static Flight NewFlight(string number, Airline airline, Airport from, Airport to,
        DateTime departure, TimeSpan duration, int capacity, decimal price, Random random)
    {
        DateTime now = DateTime.Now;
        DateTime arrival = departure + duration;

        // Saate göre gerçekçi durum.
        FlightStatus status =
            arrival < now ? FlightStatus.Landed :
            departure < now ? FlightStatus.Departed :
            departure - now < TimeSpan.FromMinutes(40) ? FlightStatus.Boarding :
            random.Next(15) == 0 ? FlightStatus.Delayed :   // gelecekteki uçuşların ~%7'si rötarlı
            FlightStatus.Scheduled;

        return new Flight
        {
            FlightNumber = number,
            AirlineId = airline.Id,
            DepartureAirportId = from.Id,
            ArrivalAirportId = to.Id,
            DepartureTime = departure,
            ArrivalTime = arrival,
            Capacity = capacity,
            BasePrice = price,
            Status = status,
            Gate = $"{(char)('A' + random.Next(6))}{random.Next(1, 20)}",   // örnek: C12
        };
    }

    /// <summary>Yakın tarihli uçuşlara (son 3 gün ve önümüzdeki 4 gün) birkaç bilet satar.</summary>
    private static List<Ticket> CreateTickets(List<Flight> flights, List<Airline> airlines,
        List<Passenger> passengers, Random random)
    {
        DateTime now = DateTime.Now;
        var airlineById = airlines.ToDictionary(a => a.Id);
        var usedNumbers = new HashSet<string>();
        var tickets = new List<Ticket>();

        foreach (var flight in flights.Where(f => f.DepartureTime < now.AddDays(4)))
        {
            var takenSeats = new HashSet<string>();
            int count = random.Next(4, 11);
            // Yolcuları karıştırıp ilk "count" tanesini seç: aynı yolcu bir uçuşta iki kez olmaz.
            var flyers = passengers.OrderBy(_ => random.Next()).Take(count);

            foreach (var passenger in flyers)
            {
                bool business = random.Next(6) == 0;   // ~%17 business
                SeatClass seatClass = business ? SeatClass.Business : SeatClass.Economy;

                string seat;
                do
                {
                    int row = business ? random.Next(1, 4) : random.Next(5, 31);   // business: 1-3. sıra
                    seat = $"{row}{(char)('A' + random.Next(6))}";                // örnek: 14C
                } while (!takenSeats.Add(seat));

                string number;
                do number = CodeGenerator.TicketNumber(airlineById[flight.AirlineId].TicketPrefix, random);
                while (!usedNumbers.Add(number));

                DateTime purchased = flight.DepartureTime.AddDays(-random.Next(3, 40));
                var ticket = new Ticket
                {
                    TicketNumber = number,
                    FlightId = flight.Id,
                    PassengerId = passenger.Id,
                    SeatNumber = seat,
                    SeatClass = seatClass,
                    Price = FareCalculator.ForSeatClass(flight.BasePrice, seatClass),
                    PurchasedAt = purchased < now ? purchased : now,
                };

                // Durum geçişleri Ticket sınıfının metotlarıyla yapılır (kapsülleme).
                if (random.Next(10) > 0) ticket.MarkAsPaid();   // ~%90 ödenmiş
                if (ticket.Status == TicketStatus.Paid && flight.DepartureTime < now.AddHours(24))
                    ticket.CheckIn();                           // 24 saatten yakın uçuşlar check-in'li

                tickets.Add(ticket);
            }
        }
        return tickets;
    }

    /// <summary>Check-in yapılmış biletlerin çoğuna birer bagaj ekler.</summary>
    private static List<Baggage> CreateBaggages(List<Ticket> tickets, List<Flight> flights,
        List<Airline> airlines, Random random)
    {
        var flightById = flights.ToDictionary(f => f.Id);
        var airlineById = airlines.ToDictionary(a => a.Id);
        var usedTags = new HashSet<string>();
        var baggages = new List<Baggage>();

        foreach (var ticket in tickets.Where(t => t.Status == TicketStatus.CheckedIn))
        {
            if (random.Next(10) >= 7) continue;   // ~%30'u bagajsız seyahat eder

            Flight flight = flightById[ticket.FlightId];
            string airlineCode = airlineById[flight.AirlineId].IataCode;

            string tag;
            do tag = CodeGenerator.BaggageTag(airlineCode, random);
            while (!usedTags.Add(tag));

            BaggageStatus status = flight.Status switch
            {
                FlightStatus.Landed => random.Next(30) == 0 ? BaggageStatus.Lost : BaggageStatus.Delivered,
                FlightStatus.Departed => BaggageStatus.Loaded,
                _ => BaggageStatus.CheckedIn
            };

            baggages.Add(new Baggage
            {
                TagNumber = tag,
                TicketId = ticket.Id,
                WeightKg = Math.Round(8m + (decimal)random.NextDouble() * 22m, 1),   // 8–30 kg
                Status = status,
            });
        }
        return baggages;
    }
}
