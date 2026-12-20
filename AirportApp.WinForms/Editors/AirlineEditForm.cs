using AirportApp.Entities;
using AirportApp.WinForms.Theme;
using DevExpress.XtraEditors;

namespace AirportApp.WinForms.Editors;

/// <summary>Havayolu ekleme / düzenleme penceresi.</summary>
public class AirlineEditForm : EditFormBase<Airline>
{
    private readonly TextEdit _code = new();
    private readonly TextEdit _name = new();
    private readonly TextEdit _country = new();
    private readonly TextEdit _ticketPrefix = new();

    public AirlineEditForm(Airline airline, bool isNew)
        : base(isNew ? "Yeni Havayolu" : "Havayolunu Düzenle", airline)
    {
        _code.Properties.MaxLength = 2;
        _code.Properties.CharacterCasing = CharacterCasing.Upper;
        _name.Properties.MaxLength = 100;
        _country.Properties.MaxLength = 100;
        _ticketPrefix.Properties.MaxLength = 3;
        ClientSize = AppTheme.S(520, 330);
    }

    protected override void CreateFields()
    {
        AddField("IATA Kodu", _code);
        AddField("Havayolu Adı", _name);
        AddField("Ülke", _country);
        AddField("Bilet Ön Eki", _ticketPrefix);
    }

    protected override void ReadFromEntity()
    {
        _code.Text = Entity.IataCode;
        _name.Text = Entity.Name;
        _country.Text = Entity.Country;
        _ticketPrefix.Text = Entity.TicketPrefix;
    }

    protected override void WriteToEntity()
    {
        Entity.IataCode = _code.Text;
        Entity.Name = _name.Text.Trim();
        Entity.Country = _country.Text.Trim();
        Entity.TicketPrefix = _ticketPrefix.Text.Trim();
    }
}
