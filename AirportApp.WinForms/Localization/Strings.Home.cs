namespace AirportApp.WinForms.Localization;

// Ana sayfa metinleri. Sıra: tr, en, ar, es, it, fr, ru, de, nl, ko
public static partial class L
{
    private static void AddHomeTexts()
    {
        Add("home.welcome", "Hoş geldin, {0}", "Welcome, {0}", "مرحبًا، {0}", "Bienvenido, {0}", "Benvenuto, {0}", "Bienvenue, {0}", "Добро пожаловать, {0}", "Willkommen, {0}", "Welkom, {0}", "환영합니다, {0}님");
        Add("hero.tagline", "PREMİUM HAVALİMANI DENEYİMİ", "PREMIUM AIRPORT EXPERIENCE", "تجربة مطار فاخرة", "EXPERIENCIA AEROPORTUARIA PREMIUM", "ESPERIENZA AEROPORTUALE PREMIUM", "EXPÉRIENCE AÉROPORTUAIRE PREMIUM", "ПРЕМИАЛЬНЫЙ СЕРВИС АЭРОПОРТА", "PREMIUM-FLUGHAFENERLEBNIS", "PREMIUM LUCHTHAVENBELEVING", "프리미엄 공항 경험");
        // Başlık iki satır: line1 / (gold + " " + line2). Altın renkli kelime italik çizilir.
        Add("hero.line1", "Dünyaya açılan", "Your elegant", "بوابتك الأنيقة", "Tu puerta", "La tua porta", "Votre porte", "Ваши изящные", "Ihr elegantes", "Uw elegante", "세계로 향하는");
        Add("hero.gold", "zarif", "gateway", "إلى", "elegante", "elegante", "élégante", "ворота", "Tor", "toegang", "우아한");
        Add("hero.line2", "kapınız.", "to the world.", "العالم.", "al mundo.", "sul mondo.", "sur le monde.", "в мир.", "zur Welt.", "tot de wereld.", "관문.");
        Add("hero.text",
            "Uçuşları yönetin, koltuk seçin, check-in yapın ve bagajları adım adım takip edin. Havalimanının her anı tek bir premium platformda.",
            "Manage flights, pick seats, check passengers in and track every bag step by step. Every moment of the airport on one premium platform.",
            "أدر الرحلات واختر المقاعد وسجّل وصول الركاب وتتبّع كل حقيبة خطوة بخطوة. كل لحظة في المطار على منصة واحدة متميزة.",
            "Gestione vuelos, elija asientos, facture pasajeros y siga cada maleta paso a paso. Todo el aeropuerto en una plataforma premium.",
            "Gestisci i voli, scegli i posti, effettua il check-in e segui ogni bagaglio passo dopo passo. Tutto l'aeroporto in un'unica piattaforma premium.",
            "Gérez les vols, choisissez les sièges, enregistrez les passagers et suivez chaque bagage étape par étape. Tout l'aéroport sur une seule plateforme premium.",
            "Управляйте рейсами, выбирайте места, регистрируйте пассажиров и отслеживайте каждый багаж шаг за шагом. Весь аэропорт на одной премиальной платформе.",
            "Flüge verwalten, Sitze wählen, Passagiere einchecken und jedes Gepäckstück Schritt für Schritt verfolgen. Der ganze Flughafen auf einer Premium-Plattform.",
            "Beheer vluchten, kies stoelen, check passagiers in en volg elke koffer stap voor stap. De hele luchthaven op één premium platform.",
            "항공편을 관리하고 좌석을 선택하고 체크인하며 모든 수하물을 단계별로 추적하세요. 공항의 모든 순간을 하나의 프리미엄 플랫폼에서.");
        Add("hero.search", "Bilet Sat", "Sell Tickets", "بيع التذاكر", "Vender billetes", "Vendi biglietti", "Vendre des billets", "Продать билет", "Tickets verkaufen", "Tickets verkopen", "항공권 판매");
        Add("hero.checkin", "Online Check-in", "Online Check-in", "تسجيل الوصول", "Check-in online", "Check-in online", "Enregistrement en ligne", "Онлайн-регистрация", "Online-Check-in", "Online inchecken", "온라인 체크인");
        Add("hero.destinations", "{0} destinasyon", "{0} destinations", "{0} وجهة", "{0} destinos", "{0} destinazioni", "{0} destinations", "Направлений: {0}", "{0} Ziele", "{0} bestemmingen", "{0}개 목적지");
        Add("hero.secure", "Güvenli ödeme", "Secure payment", "دفع آمن", "Pago seguro", "Pagamento sicuro", "Paiement sécurisé", "Безопасная оплата", "Sichere Zahlung", "Veilig betalen", "안전한 결제");
        Add("hero.nextFlight", "Sıradaki kalkış", "Next departure", "الرحلة التالية", "Próxima salida", "Prossima partenza", "Prochain départ", "Следующий вылет", "Nächster Abflug", "Volgend vertrek", "다음 출발");

        Add("tile.todayFlights", "Bugünkü Uçuşlar", "Today's Flights", "رحلات اليوم", "Vuelos de hoy", "Voli di oggi", "Vols du jour", "Рейсы сегодня", "Heutige Flüge", "Vluchten vandaag", "오늘의 항공편");
        Add("tile.todayPassengers", "Bugün Uçacak Yolcu", "Flying Today", "ركاب اليوم", "Pasajeros de hoy", "Passeggeri di oggi", "Passagers du jour", "Пассажиры сегодня", "Passagiere heute", "Passagiers vandaag", "오늘 탑승객");
        Add("tile.delayed", "Rötarlı Uçuş", "Delayed Flights", "رحلات متأخرة", "Vuelos retrasados", "Voli in ritardo", "Vols retardés", "Задержанные рейсы", "Verspätete Flüge", "Vertraagde vluchten", "지연 항공편");
        Add("tile.passengers", "Kayıtlı Yolcu", "Registered Passengers", "الركاب المسجلون", "Pasajeros registrados", "Passeggeri registrati", "Passagers enregistrés", "Зарегистрировано пассажиров", "Registrierte Passagiere", "Geregistreerde passagiers", "등록 승객");
        Add("home.upcoming", "Yaklaşan Uçuşlar", "Upcoming Flights", "الرحلات القادمة", "Próximos vuelos", "Prossimi voli", "Prochains vols", "Ближайшие рейсы", "Anstehende Flüge", "Komende vluchten", "예정 항공편");
        Add("ticker.departures", "KALKIŞLAR", "DEPARTURES", "المغادرة", "SALIDAS", "PARTENZE", "DÉPARTS", "ВЫЛЕТ", "ABFLUG", "VERTREK", "출발");
        Add("ticker.gate", "KAPI", "GATE", "البوابة", "PUERTA", "GATE", "PORTE", "ВЫХОД", "GATE", "GATE", "게이트");
    }
}
