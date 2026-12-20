namespace AirportApp.WinForms.Localization;

// Enum değerlerinin çevirileri. Anahtar: enum.{TürAdı}.{DeğerAdı}
// Sıra: tr, en, ar, es, it, fr, ru, de, nl, ko
public static partial class L
{
    private static void AddEnumTexts()
    {
        Add("enum.FlightStatus.Scheduled", "Planlandı", "Scheduled", "مجدولة", "Programado", "Programmato", "Prévu", "По расписанию", "Geplant", "Gepland", "예정");
        Add("enum.FlightStatus.Boarding", "Biniş", "Boarding", "الصعود", "Embarque", "Imbarco", "Embarquement", "Посадка", "Boarding", "Boarding", "탑승 중");
        Add("enum.FlightStatus.Departed", "Kalktı", "Departed", "أقلعت", "Despegó", "Partito", "Parti", "Вылетел", "Abgeflogen", "Vertrokken", "출발함");
        Add("enum.FlightStatus.Landed", "İndi", "Landed", "هبطت", "Aterrizó", "Atterrato", "Atterri", "Приземлился", "Gelandet", "Geland", "착륙");
        Add("enum.FlightStatus.Delayed", "Rötarlı", "Delayed", "متأخرة", "Retrasado", "In ritardo", "Retardé", "Задержан", "Verspätet", "Vertraagd", "지연");
        Add("enum.FlightStatus.Cancelled", "İptal", "Cancelled", "ملغاة", "Cancelado", "Cancellato", "Annulé", "Отменён", "Annulliert", "Geannuleerd", "취소됨");

        Add("enum.TicketStatus.Reserved", "Rezerve", "Reserved", "محجوزة", "Reservado", "Prenotato", "Réservé", "Забронирован", "Reserviert", "Gereserveerd", "예약됨");
        Add("enum.TicketStatus.Paid", "Ödendi", "Paid", "مدفوعة", "Pagado", "Pagato", "Payé", "Оплачен", "Bezahlt", "Betaald", "결제 완료");
        Add("enum.TicketStatus.CheckedIn", "Check-in yapıldı", "Checked in", "تم تسجيل الوصول", "Facturado", "Check-in effettuato", "Enregistré", "Зарегистрирован", "Eingecheckt", "Ingecheckt", "체크인 완료");
        Add("enum.TicketStatus.Used", "Kullanıldı", "Used", "مستخدمة", "Utilizado", "Utilizzato", "Utilisé", "Использован", "Genutzt", "Gebruikt", "사용됨");
        Add("enum.TicketStatus.Cancelled", "İptal", "Cancelled", "ملغاة", "Cancelado", "Cancellato", "Annulé", "Отменён", "Storniert", "Geannuleerd", "취소됨");

        Add("enum.SeatClass.Economy", "Ekonomi", "Economy", "الاقتصادية", "Turista", "Economy", "Économique", "Эконом", "Economy", "Economy", "이코노미");
        Add("enum.SeatClass.Business", "Business", "Business", "رجال الأعمال", "Business", "Business", "Affaires", "Бизнес", "Business", "Business", "비즈니스");

        Add("enum.BaggageStatus.CheckedIn", "Teslim alındı", "Received", "تم الاستلام", "Recibido", "Accettato", "Reçu", "Принят", "Angenommen", "Ontvangen", "접수됨");
        Add("enum.BaggageStatus.Loaded", "Uçağa yüklendi", "Loaded", "تم التحميل", "Cargado", "Caricato", "Chargé", "Загружен", "Verladen", "Geladen", "탑재됨");
        Add("enum.BaggageStatus.Arrived", "Varışta", "Arrived", "وصلت", "Llegado", "Arrivato", "Arrivé", "Прибыл", "Angekommen", "Aangekomen", "도착");
        Add("enum.BaggageStatus.Delivered", "Teslim edildi", "Delivered", "تم التسليم", "Entregado", "Consegnato", "Livré", "Выдан", "Ausgehändigt", "Afgeleverd", "인도 완료");
        Add("enum.BaggageStatus.Lost", "Kayıp", "Lost", "مفقودة", "Perdido", "Smarrito", "Perdu", "Утерян", "Verloren", "Verloren", "분실");

        Add("enum.UserRole.Admin", "Sistem Yöneticisi", "Administrator", "مدير النظام", "Administrador", "Amministratore", "Administrateur", "Администратор", "Administrator", "Beheerder", "관리자");
        Add("enum.UserRole.Staff", "Personel", "Staff", "موظف", "Personal", "Personale", "Personnel", "Сотрудник", "Mitarbeiter", "Medewerker", "직원");

        Add("enum.FeedbackType.Review", "Değerlendirme", "Review", "تقييم", "Opinión", "Recensione", "Avis", "Отзыв", "Bewertung", "Beoordeling", "리뷰");
        Add("enum.FeedbackType.Complaint", "Şikayet", "Complaint", "شكوى", "Queja", "Reclamo", "Réclamation", "Жалоба", "Beschwerde", "Klacht", "불만");
        Add("enum.FeedbackType.Suggestion", "Öneri", "Suggestion", "اقتراح", "Sugerencia", "Suggerimento", "Suggestion", "Предложение", "Vorschlag", "Suggestie", "제안");
        Add("enum.FeedbackStatus.New", "Yeni", "New", "جديد", "Nuevo", "Nuovo", "Nouveau", "Новый", "Neu", "Nieuw", "신규");
        Add("enum.FeedbackStatus.InProgress", "İnceleniyor", "In progress", "قيد المراجعة", "En curso", "In lavorazione", "En cours", "В работе", "In Bearbeitung", "In behandeling", "처리 중");
        Add("enum.FeedbackStatus.Resolved", "Çözüldü", "Resolved", "تم الحل", "Resuelto", "Risolto", "Résolu", "Решено", "Gelöst", "Opgelost", "해결됨");
        Add("ml.Olumlu", "Olumlu", "Positive", "إيجابي", "Positivo", "Positivo", "Positif", "Позитивный", "Positiv", "Positief", "긍정");
        Add("ml.Olumsuz", "Olumsuz", "Negative", "سلبي", "Negativo", "Negativo", "Négatif", "Негативный", "Negativ", "Negatief", "부정");
        Add("ml.Nötr", "Nötr", "Neutral", "محايد", "Neutral", "Neutrale", "Neutre", "Нейтральный", "Neutral", "Neutraal", "중립");
        Add("enum.PaymentMethod.Card", "Kart", "Card", "بطاقة", "Tarjeta", "Carta", "Carte", "Карта", "Karte", "Kaart", "카드");
        Add("enum.PaymentMethod.Cash", "Nakit", "Cash", "نقدًا", "Efectivo", "Contanti", "Espèces", "Наличные", "Bar", "Contant", "현금");
    }
}
