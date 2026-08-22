using TrafficPenaltyManagement.Models.Enums;

namespace TrafficPenaltyManagement.Models.Entities;

/// <summary>
/// Sistemde tanımlanan araç bilgileri.
/// </summary>
public class Vehicle : BaseEntity
{
    public string PlateNumber { get; set; } = string.Empty;

    public VehicleType VehicleType { get; set; }

    public string Brand { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public int? ModelYear { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<TrafficPenaltyRecord> Penalties { get; set; }
    = new List<TrafficPenaltyRecord>();
}
