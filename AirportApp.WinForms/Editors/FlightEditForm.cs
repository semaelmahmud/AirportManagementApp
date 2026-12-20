using AirportApp.Data.Repositories;
using AirportApp.Data.Seed;
using AirportApp.Entities;
using AirportApp.Entities.Enums;
using AirportApp.Entities.Rules;
using AirportApp.WinForms.Common;
using AirportApp.WinForms.Theme;
using DevExpress.XtraEditors;

namespace AirportApp.WinForms.Editors;

/// <summary>
/// Uçuş ekleme / düzenleme penceresi. "Süre ve fiyatı hesapla" düğmesi,
/// iki havalimanı arasındaki mesafeye göre varış saatini ve fiyatı otomatik doldurur.
/// </summary>
public class FlightEditForm : EditFormBase<Flight>
{
    private readonly List<Airline> _airlines;
    private readonly List<Airport> _airports;

    private readonly TextEdit _number = new();
    private readonly LookUpEdit _airline = new();
    private readonly LookUpEdit _from = new();
    private readonly LookUpEdit _to = new();
    private readonly DateEdit _departure = new();
    private readonly DateEdit _arrival = new();
    private readonly SimpleButton _calculate;
    private readonly SpinEdit _price = new();
    private readonly SpinEdit _capacity = new();
    private readonly TextEdit _gate = new();
    private readonly LookUpEdit _status = new();

    public FlightEditForm(Flight flight, bool isNew)
        : base(isNew ? "Yeni Uçuş" : "Uçuşu Düzenle", flight)
    {
        ClientSize = AppTheme.S(620, 640);

        // Açılır listelerin verisi bir kez veritabanından okunur.
        _airlines = new Repository<Airline>().GetAll().OrderBy(a => a.Name).ToList();
        _airports = new Repository<Airport>().GetAll().OrderBy(a => a.IataCode).ToList();

        _number.Properties.MaxLength = 10;
        _number.Properties.CharacterCasing = CharacterCasing.Upper;
        EditorHelper.SetupLookUp(_airline, _airlines, nameof(Airline.Id), nameof(Airline.DisplayName));
        EditorHelper.SetupLookUp(_from, _airports, nameof(Airport.Id), nameof(Airport.DisplayName));
        EditorHelper.SetupLookUp(_to, _airports, nameof(Airport.Id), nameof(Airport.DisplayName));
        EditorHelper.SetupDate(_departure, withTime: true);
        EditorHelper.SetupDate(_arrival, withTime: true);
        _calculate = AppTheme.Button("Süre ve fiyatı hesapla", (s, e) => CalculateFromDistance());

        _price.Properties.IsFloatValue = true;
        _price.Properties.MinValue = 0;
        _price.Properties.MaxValue = 1_000_000;
        _price.Properties.Increment = 100;
        _capacity.Properties.IsFloatValue = false;
        _capacity.Properties.MinValue = 1;
        _capacity.Properties.MaxValue = 600;
        _gate.Properties.MaxLength = 5;
        _gate.Properties.CharacterCasing = CharacterCasing.Upper;
        EditorHelper.SetupEnum<FlightStatus>(_status);
    }

    protected override void CreateFields()
    {
        AddField("Uçuş No", _number);
        AddField("Havayolu", _airline);
        AddField("Kalkış", _from);
        AddField("Varış", _to);
        AddField("Kalkış Zamanı", _departure);
        AddField("Varış Zamanı", _arrival);
        AddField(" ", _calculate);
        AddField("Fiyat (₺)", _price);
        AddField("Kapasite", _capacity);
        AddField("Kapı", _gate);
        AddField("Durum", _status);
    }

    protected override void ReadFromEntity()
    {
        bool isNew = Entity.Id == 0;
        _number.Text = Entity.FlightNumber;
        _airline.EditValue = isNew ? null : Entity.AirlineId;
        _from.EditValue = isNew ? null : Entity.DepartureAirportId;
        _to.EditValue = isNew ? null : Entity.ArrivalAirportId;
        // Yeni uçuş için varsayılan: yarın, şu anki saat (dakika sıfır).
        DateTime defaultDeparture = DateTime.Today.AddDays(1).AddHours(DateTime.Now.Hour);
        _departure.DateTime = isNew ? defaultDeparture : Entity.DepartureTime;
        _arrival.DateTime = isNew ? defaultDeparture.AddHours(1) : Entity.ArrivalTime;
        _price.Value = Entity.BasePrice;
        _capacity.Value = isNew ? 180 : Entity.Capacity;
        _gate.Text = Entity.Gate ?? string.Empty;
        _status.EditValue = Entity.Status;
    }

    protected override void WriteToEntity()
    {
        Entity.FlightNumber = _number.Text;
        Entity.AirlineId = _airline.EditValue is int airlineId ? airlineId : 0;
        Entity.DepartureAirportId = _from.EditValue is int fromId ? fromId : 0;
        Entity.ArrivalAirportId = _to.EditValue is int toId ? toId : 0;
        Entity.DepartureTime = _departure.DateTime;
        Entity.ArrivalTime = _arrival.DateTime;
        Entity.BasePrice = _price.Value;
        Entity.Capacity = (int)_capacity.Value;
        Entity.Gate = string.IsNullOrWhiteSpace(_gate.Text) ? null : _gate.Text.Trim();
        Entity.Status = _status.EditValue is FlightStatus status ? status : FlightStatus.Scheduled;
    }

    /// <summary>Mesafeye göre varış zamanını ve fiyatı hesaplar (iş kuralları Entities/Rules'ta).</summary>
    private void CalculateFromDistance()
    {
        if (_airline.EditValue is not int airlineId || _from.EditValue is not int fromId || _to.EditValue is not int toId)
        {
            XtraMessageBox.Show(this, "Önce havayolunu, kalkış ve varış havalimanını seçin.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        Airline airline = _airlines.First(a => a.Id == airlineId);
        Airport from = _airports.First(a => a.Id == fromId);
        Airport to = _airports.First(a => a.Id == toId);

        double km = GeoCalculator.DistanceKm(from, to);
        bool domestic = from.Country == to.Country;
        bool lowCost = SeedData.LowCostAirlines.Contains(airline.IataCode);

        _arrival.DateTime = _departure.DateTime + GeoCalculator.EstimatedDuration(km);
        _price.Value = FareCalculator.Calculate(km, domestic, lowCost, _departure.DateTime);
        _calculate.Text = $"Hesaplandı: {km:N0} km";
    }
}
