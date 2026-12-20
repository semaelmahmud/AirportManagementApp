using AirportApp.Entities.Common;
using AirportApp.Entities.Enums;

namespace AirportApp.Entities;

/// <summary>Bir bilete bağlı bagaj.</summary>
public class Baggage : BaseEntity
{
    /// <summary>Ücretsiz bagaj hakkı (kg). Sabit (const) değer.</summary>
    public const decimal FreeAllowanceKg = 23m;

    /// <summary>Kabul edilen en ağır bagaj (kg).</summary>
    public const decimal MaxWeightKg = 32m;

    /// <summary>Bagaj etiket numarası. Örnek: TK482913.</summary>
    public string TagNumber { get; set; } = string.Empty;

    public int TicketId { get; set; }
    public Ticket Ticket { get; set; } = null!;

    public decimal WeightKg { get; set; }
    public BaggageStatus Status { get; set; } = BaggageStatus.CheckedIn;

    /// <summary>Ücretsiz hakkı aşıyor mu? Hesaplanır.</summary>
    public bool IsOverweight => WeightKg > FreeAllowanceKg;

    public override string DisplayName => $"{TagNumber} ({WeightKg} kg)";

    protected override void AddValidationErrors(List<string> errors)
    {
        if (string.IsNullOrWhiteSpace(TagNumber)) errors.Add("Etiket numarası boş olamaz.");
        if (TicketId <= 0) errors.Add("Bilet seçilmelidir.");
        if (WeightKg <= 0) errors.Add("Ağırlık 0'dan büyük olmalıdır.");
        if (WeightKg > MaxWeightKg) errors.Add($"Bir bagaj en fazla {MaxWeightKg} kg olabilir.");
    }
}
