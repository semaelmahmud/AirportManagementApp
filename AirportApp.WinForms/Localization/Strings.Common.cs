namespace AirportApp.WinForms.Localization;

// Ortak metinler, menü ve üst çubuk.
// Sıra: tr, en, ar, es, it, fr, ru, de, nl, ko
public static partial class L
{
    private static void AddCommonTexts()
    {
        Add("app.subtitle", "Havalimanı Yönetim Sistemi", "Airport Management System", "نظام إدارة المطار", "Sistema de gestión aeroportuaria", "Sistema di gestione aeroportuale", "Système de gestion aéroportuaire", "Система управления аэропортом", "Flughafen-Managementsystem", "Luchthavenbeheersysteem", "공항 관리 시스템");
        Add("splash.loading", "Veritabanı hazırlanıyor...", "Preparing database...", "جارٍ تجهيز قاعدة البيانات...", "Preparando la base de datos...", "Preparazione del database...", "Préparation de la base de données...", "Подготовка базы данных...", "Datenbank wird vorbereitet...", "Database wordt voorbereid...", "데이터베이스 준비 중...");

        Add("btn.new", "+ Yeni", "+ New", "+ جديد", "+ Nuevo", "+ Nuovo", "+ Nouveau", "+ Создать", "+ Neu", "+ Nieuw", "+ 새로 만들기");
        Add("btn.edit", "Düzenle", "Edit", "تعديل", "Editar", "Modifica", "Modifier", "Изменить", "Bearbeiten", "Bewerken", "편집");
        Add("btn.delete", "Sil", "Delete", "حذف", "Eliminar", "Elimina", "Supprimer", "Удалить", "Löschen", "Verwijderen", "삭제");
        Add("btn.refresh", "Yenile", "Refresh", "تحديث", "Actualizar", "Aggiorna", "Actualiser", "Обновить", "Aktualisieren", "Vernieuwen", "새로 고침");
        Add("btn.save", "Kaydet", "Save", "حفظ", "Guardar", "Salva", "Enregistrer", "Сохранить", "Speichern", "Opslaan", "저장");
        Add("btn.cancel", "Vazgeç", "Cancel", "إلغاء", "Cancelar", "Annulla", "Annuler", "Отмена", "Abbrechen", "Annuleren", "취소");

        Add("common.records", "{0} kayıt", "{0} records", "{0} سجل", "{0} registros", "{0} record", "{0} enregistrements", "Записей: {0}", "{0} Einträge", "{0} records", "{0}개 항목");
        Add("common.search", "Ara...", "Search...", "بحث...", "Buscar...", "Cerca...", "Rechercher...", "Поиск...", "Suchen...", "Zoeken...", "검색...");
        Add("common.groupPanel", "Gruplamak için bir sütun başlığını buraya sürükleyin", "Drag a column header here to group", "اسحب عنوان عمود هنا للتجميع", "Arrastre un encabezado de columna aquí para agrupar", "Trascina qui l'intestazione di una colonna per raggruppare", "Faites glisser un en-tête de colonne ici pour grouper", "Перетащите сюда заголовок столбца для группировки", "Spaltenüberschrift zum Gruppieren hierher ziehen", "Sleep een kolomkop hierheen om te groeperen", "그룹화하려면 열 머리글을 여기로 끌어 놓으세요");
        Add("common.deleteConfirm", "\"{0}\" kaydı silinsin mi?", "Delete \"{0}\"?", "هل تريد حذف \"{0}\"؟", "¿Eliminar \"{0}\"?", "Eliminare \"{0}\"?", "Supprimer « {0} » ?", "Удалить «{0}»?", "„{0}“ löschen?", "\"{0}\" verwijderen?", "\"{0}\"을(를) 삭제하시겠습니까?");
        Add("common.deleteTitle", "Silme Onayı", "Confirm Delete", "تأكيد الحذف", "Confirmar eliminación", "Conferma eliminazione", "Confirmer la suppression", "Подтверждение удаления", "Löschen bestätigen", "Verwijderen bevestigen", "삭제 확인");
        Add("common.error", "Hata", "Error", "خطأ", "Error", "Errore", "Erreur", "Ошибка", "Fehler", "Fout", "오류");
        Add("common.unexpected", "Beklenmeyen bir hata oluştu:", "An unexpected error occurred:", "حدث خطأ غير متوقع:", "Se produjo un error inesperado:", "Si è verificato un errore imprevisto:", "Une erreur inattendue s'est produite :", "Произошла непредвиденная ошибка:", "Ein unerwarteter Fehler ist aufgetreten:", "Er is een onverwachte fout opgetreden:", "예기치 않은 오류가 발생했습니다:");
        Add("common.new", "Yeni", "New", "جديد", "Nuevo", "Nuovo", "Nouveau", "Новый", "Neu", "Nieuw", "새로 만들기");
        Add("common.editTitle", "Düzenle", "Edit", "تعديل", "Editar", "Modifica", "Modifier", "Изменить", "Bearbeiten", "Bewerken", "편집");

        Add("header.logout", "Çıkış Yap", "Sign out", "تسجيل الخروج", "Cerrar sesión", "Esci", "Se déconnecter", "Выйти", "Abmelden", "Afmelden", "로그아웃");
        Add("header.logoutConfirm", "Oturum kapatılsın mı?", "Sign out now?", "هل تريد تسجيل الخروج؟", "¿Cerrar la sesión?", "Vuoi uscire?", "Se déconnecter ?", "Выйти из системы?", "Jetzt abmelden?", "Nu afmelden?", "로그아웃하시겠습니까?");
        Add("header.toLight", "Açık tema", "Light theme", "السمة الفاتحة", "Tema claro", "Tema chiaro", "Thème clair", "Светлая тема", "Helles Design", "Licht thema", "밝은 테마");
        Add("header.toDark", "Koyu tema", "Dark theme", "السمة الداكنة", "Tema oscuro", "Tema scuro", "Thème sombre", "Тёмная тема", "Dunkles Design", "Donker thema", "어두운 테마");
        Add("header.language", "Dil", "Language", "اللغة", "Idioma", "Lingua", "Langue", "Язык", "Sprache", "Taal", "언어");
        Add("header.currency", "Para birimi", "Currency", "العملة", "Moneda", "Valuta", "Devise", "Валюта", "Währung", "Valuta", "통화");
        Add("header.ratesLive", "Kurlar: TCMB {0:dd.MM.yyyy}", "Rates: CBRT {0:dd.MM.yyyy}", "الأسعار: البنك المركزي التركي {0:dd.MM.yyyy}", "Tipos: BCRT {0:dd.MM.yyyy}", "Cambi: BCRT {0:dd.MM.yyyy}", "Taux : BCRT {0:dd.MM.yyyy}", "Курсы: ЦБ Турции {0:dd.MM.yyyy}", "Kurse: TCMB {0:dd.MM.yyyy}", "Koersen: CBRT {0:dd.MM.yyyy}", "환율: 터키 중앙은행 {0:dd.MM.yyyy}");
        Add("header.ratesApprox", "Kurlar yaklaşık (çevrimdışı)", "Approximate rates (offline)", "أسعار تقريبية (دون اتصال)", "Tipos aproximados (sin conexión)", "Cambi approssimativi (offline)", "Taux approximatifs (hors ligne)", "Примерные курсы (офлайн)", "Ungefähre Kurse (offline)", "Geschatte koersen (offline)", "대략적인 환율 (오프라인)");
    }

    private static void AddMenuTexts()
    {
        Add("menu.general", "Genel", "General", "عام", "General", "Generale", "Général", "Общее", "Allgemein", "Algemeen", "일반");
        Add("menu.home", "Ana Sayfa", "Home", "الرئيسية", "Inicio", "Home", "Accueil", "Главная", "Startseite", "Start", "홈");
        Add("menu.definitions", "Tanımlar", "Definitions", "التعريفات", "Definiciones", "Anagrafiche", "Référentiels", "Справочники", "Stammdaten", "Stamgegevens", "기준 정보");
        Add("menu.airports", "Havalimanları", "Airports", "المطارات", "Aeropuertos", "Aeroporti", "Aéroports", "Аэропорты", "Flughäfen", "Luchthavens", "공항");
        Add("menu.airlines", "Havayolları", "Airlines", "شركات الطيران", "Aerolíneas", "Compagnie aeree", "Compagnies aériennes", "Авиакомпании", "Fluggesellschaften", "Luchtvaartmaatschappijen", "항공사");
        Add("menu.operations", "Operasyon", "Operations", "العمليات", "Operaciones", "Operazioni", "Opérations", "Операции", "Betrieb", "Operaties", "운영");
        Add("menu.flights", "Uçuşlar", "Flights", "الرحلات", "Vuelos", "Voli", "Vols", "Рейсы", "Flüge", "Vluchten", "항공편");
        Add("menu.ticketSale", "Bilet Satışı", "Ticket Sales", "بيع التذاكر", "Venta de billetes", "Vendita biglietti", "Vente de billets", "Продажа билетов", "Ticketverkauf", "Ticketverkoop", "항공권 판매");
        Add("menu.tickets", "Biletler", "Tickets", "التذاكر", "Billetes", "Biglietti", "Billets", "Билеты", "Tickets", "Tickets", "항공권");
        Add("menu.checkin", "Check-in ve Bagaj", "Check-in & Baggage", "تسجيل الوصول والأمتعة", "Facturación y equipaje", "Check-in e bagagli", "Enregistrement et bagages", "Регистрация и багаж", "Check-in & Gepäck", "Inchecken & bagage", "체크인 및 수하물");
        Add("menu.baggage", "Bagaj Takip", "Baggage Tracking", "تتبع الأمتعة", "Seguimiento de equipaje", "Tracciamento bagagli", "Suivi des bagages", "Отслеживание багажа", "Gepäckverfolgung", "Bagage volgen", "수하물 추적");
        Add("menu.reports", "Raporlar", "Reports", "التقارير", "Informes", "Report", "Rapports", "Отчёты", "Berichte", "Rapporten", "보고서");
        Add("menu.salesCharts", "Satış ve Grafikler", "Sales & Charts", "المبيعات والرسوم البيانية", "Ventas y gráficos", "Vendite e grafici", "Ventes et graphiques", "Продажи и графики", "Verkäufe & Diagramme", "Verkoop & grafieken", "판매 및 차트");
        Add("menu.people", "Kişiler", "People", "الأشخاص", "Personas", "Persone", "Personnes", "Люди", "Personen", "Personen", "인원");
        Add("menu.passengers", "Yolcular", "Passengers", "الركاب", "Pasajeros", "Passeggeri", "Passagers", "Пассажиры", "Passagiere", "Passagiers", "승객");
        Add("menu.customer", "Müşteri İlişkileri", "Customer Care", "خدمة العملاء", "Atención al cliente", "Assistenza clienti", "Relation client", "Работа с клиентами", "Kundenservice", "Klantenservice", "고객 관리");
        Add("menu.feedback", "Değerlendirme ve Şikayet", "Reviews & Complaints", "التقييمات والشكاوى", "Opiniones y quejas", "Recensioni e reclami", "Avis et réclamations", "Отзывы и жалобы", "Bewertungen & Beschwerden", "Beoordelingen & klachten", "리뷰 및 불만");
        Add("menu.assistant", "Yapay Zeka Asistanı", "AI Assistant", "المساعد الذكي", "Asistente de IA", "Assistente IA", "Assistant IA", "ИИ-ассистент", "KI-Assistent", "AI-assistent", "AI 어시스턴트");
        Add("help.button", "Yardım", "Help", "مساعدة", "Ayuda", "Aiuto", "Aide", "Помощь", "Hilfe", "Help", "도움말");
        Add("help.close", "Kapat", "Close", "إغلاق", "Cerrar", "Chiudi", "Fermer", "Закрыть", "Schließen", "Sluiten", "닫기");
        Add("menu.employees", "Personel", "Staff", "الموظفون", "Personal", "Personale", "Personnel", "Персонал", "Personal", "Personeel", "직원");
    }
}
