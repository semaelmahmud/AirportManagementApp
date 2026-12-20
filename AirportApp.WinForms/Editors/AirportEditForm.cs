using AirportApp.Entities;
using DevExpress.Utils;
using DevExpress.XtraEditors;

namespace AirportApp.WinForms.Editors;

/// <summary>Havalimanı ekleme / düzenleme penceresi.</summary>
public class AirportEditForm : EditFormBase<Airport>
{
    private readonly TextEdit _code = new();
    private readonly TextEdit _name = new();
    private readonly TextEdit _city = new();
    private readonly TextEdit _country = new();
    private readonly SpinEdit _latitude = new();
    private readonly SpinEdit _longitude = new();

    public AirportEditForm(Airport airport, bool isNew)
        : base(isNew ? "Yeni Havalimanı" : "Havalimanını Düzenle", airport)
    {
        _code.Properties.MaxLength = 3;
        _code.Properties.CharacterCasing = CharacterCasing.Upper;   // yazarken büyük harf
        _name.Properties.MaxLength = 150;
        _city.Properties.MaxLength = 100;
        _country.Properties.MaxLength = 100;
        ConfigureCoordinate(_latitude, 90);
        ConfigureCoordinate(_longitude, 180);
    }

    protected override void CreateFields()
    {
        AddField("IATA Kodu", _code);
        AddField("Havalimanı Adı", _name);
        AddField("Şehir", _city);
        AddField("Ülke", _country);
        AddField("Enlem", _latitude);
        AddField("Boylam", _longitude);
    }

    protected override void ReadFromEntity()
    {
        _code.Text = Entity.IataCode;
        _name.Text = Entity.Name;
        _city.Text = Entity.City;
        _country.Text = Entity.Country;
        _latitude.Value = (decimal)Entity.Latitude;
        _longitude.Value = (decimal)Entity.Longitude;
    }

    protected override void WriteToEntity()
    {
        Entity.IataCode = _code.Text;
        Entity.Name = _name.Text.Trim();
        Entity.City = _city.Text.Trim();
        Entity.Country = _country.Text.Trim();
        Entity.Latitude = (double)_latitude.Value;
        Entity.Longitude = (double)_longitude.Value;
    }

    /// <summary>Koordinat kutusu: ondalıklı, -limit ile +limit arası, 4 basamak.</summary>
    private static void ConfigureCoordinate(SpinEdit edit, int limit)
    {
        edit.Properties.IsFloatValue = true;
        edit.Properties.MinValue = -limit;
        edit.Properties.MaxValue = limit;
        edit.Properties.Increment = 0.0001m;
        edit.Properties.DisplayFormat.FormatType = FormatType.Numeric;
        edit.Properties.DisplayFormat.FormatString = "0.0000";
        edit.Properties.EditFormat.FormatType = FormatType.Numeric;
        edit.Properties.EditFormat.FormatString = "0.0000";
    }
}
