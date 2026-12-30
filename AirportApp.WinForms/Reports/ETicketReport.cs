using AirportApp.Entities;
using AirportApp.Entities.Enums;
using AirportApp.Entities.Rules;
using AirportApp.WinForms.Common;
using AirportApp.WinForms.Theme;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrinting.BarCode;
using DevExpress.XtraReports.UI;


namespace AirportApp.WinForms.Reports;

/// <summary>
/// Elektronik bilet (DevExpress XtraReport). Rapor koddan oluşturulur:
/// her bilgi bir XRLabel, köşede bilet bilgisini taşıyan bir QR kod.
/// Önizleme penceresinden yazdırılabilir veya PDF olarak kaydedilebilir.
/// </summary>
public class ETicketReport : XtraReport
{
    private const float ContentWidth = 1650;   // sayfanın kullanılabilir genişliği (≈16,5 cm)

    public ETicketReport(Ticket ticket)
    {
        ReportUnit = ReportUnit.TenthsOfAMillimeter;
        // Sayfa: A4, 15 mm kenar boşluğu → kullanılabilir genişlik 180 mm (içerik 165 mm, sayfaya sığar)
        PaperKind = DevExpress.Drawing.Printing.DXPaperKind.A4;
        Margins = new DevExpress.Drawing.DXMargins(150, 150, 150, 150);
        DisplayName = $"E-Bilet {ticket.TicketNumber}";

        var detail = new DetailBand();
        Bands.Add(detail);          // önce rapora eklenir ki ölçüler milimetrenin onda biri olarak okunsun
        detail.HeightF = 1900;

        Flight f = ticket.Flight;
        ReportHelper.Header(detail, "ELEKTRONİK BİLET / E-TICKET",
            $"Bilet No: {ticket.TicketNumber}   •   Düzenlenme: {ticket.PurchasedAt:dd.MM.yyyy HH:mm}", ContentWidth);

        // --- Yolcu ---
        float y = 250;
        ReportHelper.Label(detail, "YOLCU", 0, y, 900, 40, 8, foreColor: Color.Gray);
        ReportHelper.Label(detail, ticket.Passenger.FullName.ToUpper(), 0, y + 40, 1100, 70, 18, bold: true);
        ReportHelper.Label(detail, $"Pasaport: {ticket.Passenger.PassportNumber}   •   Uyruk: {ticket.Passenger.Nationality}",
            0, y + 110, 1100, 45, 9);

        // --- Büyük güzergâh: IST → ESB ---
        y = 440;
        ReportHelper.Label(detail, f.DepartureAirport.IataCode, 0, y, 450, 140, 40, bold: true, AppTheme.Navy);
        ReportHelper.Label(detail, "✈", 450, y, 250, 140, 30, foreColor: AppTheme.Accent, alignment: TextAlignment.MiddleCenter);
        ReportHelper.Label(detail, f.ArrivalAirport.IataCode, 700, y, 450, 140, 40, bold: true, AppTheme.Navy);
        ReportHelper.Label(detail, $"{f.DepartureAirport.City}\n{f.DepartureAirport.Name}", 0, y + 140, 650, 90, 9, foreColor: Color.Gray);
        ReportHelper.Label(detail, $"{f.ArrivalAirport.City}\n{f.ArrivalAirport.Name}", 700, y + 140, 650, 90, 9, foreColor: Color.Gray);

        // --- QR kod: bilet no + uçuş + koltuk (kapıda okutulur) ---
        var qr = new XRBarCode
        {
            // Byte modu: varsayılan AlphaNumeric mod "|" karakterini kabul etmediği için QR kod hiç çizilmiyordu.
            Symbology = new QRCodeGenerator { CompactionMode = QRCodeCompactionMode.Byte },
            Text = $"{ticket.TicketNumber}|{f.FlightNumber}|{f.DepartureTime:yyyyMMddHHmm}|{ticket.SeatNumber}",
            AutoModule = true,
            ShowText = false,
        };
        detail.Controls.Add(qr);
        qr.BoundsF = new RectangleF(1250, 250, 400, 400);

        // --- Uçuş bilgileri tablosu (etiket: değer) ---
        y = 720;
        ReportHelper.Label(detail, "", 0, y, ContentWidth, 4, backColor: Color.FromArgb(220, 220, 230));
        y += 30;
        var rows = new (string Caption, string Value)[]
        {
            ("Uçuş", $"{f.FlightNumber}  •  {f.Airline.Name}"),
            ("Kalkış", $"{f.DepartureTime:dd MMMM yyyy, dddd  HH:mm}"),
            ("Varış", $"{f.ArrivalTime:dd MMMM yyyy  HH:mm}  (süre {f.Duration.Hours} sa {f.Duration.Minutes} dk)"),
            ("Kapı", f.Gate ?? "Havalimanında duyurulacak"),
            ("Koltuk", $"{ticket.SeatNumber}  •  {EnumText.Of(ticket.SeatClass)}"),
            ("Bagaj hakkı", $"{Baggage.FreeAllowanceKg:0} kg (fazlası kg başına {FareCalculator.ExcessBaggagePerKg:0} ₺)"),
            ("Bilet durumu", EnumText.Of(ticket.Status)),
            ("Ücret", $"{ticket.Price:#,##0.00} ₺"),
            ("Ödeme", PaymentText(ticket)),
        };
        foreach (var (caption, value) in rows)
        {
            ReportHelper.Label(detail, caption, 0, y, 380, 70, 9, foreColor: Color.Gray);
            ReportHelper.Label(detail, value, 380, y, ContentWidth - 380, 70, 11, bold: true);
            y += 75;
        }

        // --- Bilgilendirme ---
        y += 40;
        ReportHelper.Label(detail, "", 0, y, ContentWidth, 4, backColor: AppTheme.Accent);
        ReportHelper.Label(detail,
            "• Check-in kalkıştan 24 saat önce açılır.  • Biniş kapısı kalkıştan 30 dakika önce kapanır.\n" +
            "• Uçuş günü geçerli bir kimlik veya pasaport göstermeniz gerekir.\n" +
            "• Bu belge Airport Management ders projesi kapsamında üretilmiştir; gerçek bir seyahat belgesi değildir.",
            0, y + 20, ContentWidth, 200, 8.5f, foreColor: Color.DimGray);
    }

    private static string PaymentText(Ticket ticket) => ticket.Payment switch
    {
        null when ticket.Status == TicketStatus.Reserved => "Ödeme bekleniyor",
        null => "Ödendi",
        { Method: PaymentMethod.Card } p => $"Kart ({p.CardBrand}) {p.MaskedCardNumber}  •  Ref: {p.ReferenceNumber}",
        { } p => $"Nakit  •  Ref: {p.ReferenceNumber}",
    };
}
