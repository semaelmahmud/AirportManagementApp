namespace AirportApp.WinForms.Localization;

// Tablo sütun başlıkları (formlardaki alan etiketleri de bunları kullanır).
// Sıra: tr, en, ar, es, it, fr, ru, de, nl, ko
public static partial class L
{
    private static void AddColumnTexts()
    {
        Add("col.flight", "Uçuş", "Flight", "الرحلة", "Vuelo", "Volo", "Vol", "Рейс", "Flug", "Vlucht", "항공편");
        Add("col.airline", "Havayolu", "Airline", "شركة الطيران", "Aerolínea", "Compagnia", "Compagnie", "Авиакомпания", "Airline", "Maatschappij", "항공사");
        Add("col.from", "Nereden", "From", "من", "Origen", "Da", "De", "Откуда", "Von", "Van", "출발지");
        Add("col.to", "Nereye", "To", "إلى", "Destino", "A", "À", "Куда", "Nach", "Naar", "도착지");
        Add("col.departure", "Kalkış", "Departure", "المغادرة", "Salida", "Partenza", "Départ", "Вылет", "Abflug", "Vertrek", "출발");
        Add("col.arrival", "Varış", "Arrival", "الوصول", "Llegada", "Arrivo", "Arrivée", "Прилёт", "Ankunft", "Aankomst", "도착");
        Add("col.gate", "Kapı", "Gate", "البوابة", "Puerta", "Gate", "Porte", "Выход", "Gate", "Gate", "게이트");
        Add("col.capacity", "Kapasite", "Capacity", "السعة", "Capacidad", "Capacità", "Capacité", "Вместимость", "Kapazität", "Capaciteit", "좌석 수");
        Add("col.price", "Fiyat", "Price", "السعر", "Precio", "Prezzo", "Prix", "Цена", "Preis", "Prijs", "가격");
        Add("col.status", "Durum", "Status", "الحالة", "Estado", "Stato", "Statut", "Статус", "Status", "Status", "상태");
        Add("col.code", "Kod", "Code", "الرمز", "Código", "Codice", "Code", "Код", "Code", "Code", "코드");
        Add("col.airport", "Havalimanı", "Airport", "المطار", "Aeropuerto", "Aeroporto", "Aéroport", "Аэропорт", "Flughafen", "Luchthaven", "공항");
        Add("col.city", "Şehir", "City", "المدينة", "Ciudad", "Città", "Ville", "Город", "Stadt", "Stad", "도시");
        Add("col.country", "Ülke", "Country", "الدولة", "País", "Paese", "Pays", "Страна", "Land", "Land", "국가");
        Add("col.lat", "Enlem", "Latitude", "خط العرض", "Latitud", "Latitudine", "Latitude", "Широта", "Breitengrad", "Breedtegraad", "위도");
        Add("col.lon", "Boylam", "Longitude", "خط الطول", "Longitud", "Longitudine", "Longitude", "Долгота", "Längengrad", "Lengtegraad", "경도");
        Add("col.ticketPrefix", "Bilet Ön Eki", "Ticket Prefix", "بادئة التذكرة", "Prefijo de billete", "Prefisso biglietto", "Préfixe billet", "Префикс билета", "Ticketpräfix", "Ticketprefix", "항공권 접두번호");
        Add("col.firstName", "Ad", "First Name", "الاسم", "Nombre", "Nome", "Prénom", "Имя", "Vorname", "Voornaam", "이름");
        Add("col.lastName", "Soyad", "Last Name", "اسم العائلة", "Apellido", "Cognome", "Nom", "Фамилия", "Nachname", "Achternaam", "성");
        Add("col.passport", "Pasaport", "Passport", "جواز السفر", "Pasaporte", "Passaporto", "Passeport", "Паспорт", "Reisepass", "Paspoort", "여권");
        Add("col.nationality", "Uyruk", "Nationality", "الجنسية", "Nacionalidad", "Nazionalità", "Nationalité", "Гражданство", "Nationalität", "Nationaliteit", "국적");
        Add("col.birthDate", "Doğum Tarihi", "Date of Birth", "تاريخ الميلاد", "Fecha de nacimiento", "Data di nascita", "Date de naissance", "Дата рождения", "Geburtsdatum", "Geboortedatum", "생년월일");
        Add("col.age", "Yaş", "Age", "العمر", "Edad", "Età", "Âge", "Возраст", "Alter", "Leeftijd", "나이");
        Add("col.email", "E-posta", "Email", "البريد الإلكتروني", "Correo", "E-mail", "E-mail", "Эл. почта", "E-Mail", "E-mail", "이메일");
        Add("col.phone", "Telefon", "Phone", "الهاتف", "Teléfono", "Telefono", "Téléphone", "Телефон", "Telefon", "Telefoon", "전화");
        Add("col.employeeNo", "Sicil No", "Staff No.", "الرقم الوظيفي", "N.º de empleado", "Matricola", "Matricule", "Табельный №", "Personalnr.", "Personeelsnr.", "사번");
        Add("col.department", "Birim", "Department", "القسم", "Departamento", "Reparto", "Service", "Отдел", "Abteilung", "Afdeling", "부서");
        Add("col.hireDate", "İşe Giriş", "Hire Date", "تاريخ التعيين", "Fecha de alta", "Data di assunzione", "Date d'embauche", "Дата приёма", "Eintrittsdatum", "In dienst sinds", "입사일");
        Add("col.ticketNo", "Bilet No", "Ticket No.", "رقم التذكرة", "N.º de billete", "N. biglietto", "N° de billet", "№ билета", "Ticketnr.", "Ticketnr.", "항공권 번호");
        Add("col.passenger", "Yolcu", "Passenger", "الراكب", "Pasajero", "Passeggero", "Passager", "Пассажир", "Passagier", "Passagier", "승객");
        Add("col.seat", "Koltuk", "Seat", "المقعد", "Asiento", "Posto", "Siège", "Место", "Sitz", "Stoel", "좌석");
        Add("col.class", "Sınıf", "Class", "الدرجة", "Clase", "Classe", "Classe", "Класс", "Klasse", "Klasse", "클래스");
        Add("col.purchasedAt", "Satış Zamanı", "Sold At", "وقت البيع", "Fecha de venta", "Data vendita", "Date de vente", "Время продажи", "Verkauft am", "Verkocht op", "판매 시각");
        Add("col.tag", "Etiket No", "Tag No.", "رقم البطاقة", "N.º de etiqueta", "N. etichetta", "N° d'étiquette", "№ бирки", "Anhänger-Nr.", "Labelnr.", "태그 번호");
        Add("col.weight", "Ağırlık", "Weight", "الوزن", "Peso", "Peso", "Poids", "Вес", "Gewicht", "Gewicht", "무게");
        Add("col.acceptedAt", "Kabul Zamanı", "Accepted At", "وقت القبول", "Aceptado", "Accettato il", "Accepté le", "Время приёма", "Angenommen am", "Geaccepteerd op", "접수 시각");
    }
}
