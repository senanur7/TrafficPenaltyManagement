namespace TrafficPenaltyManagement.DTOs.Vehicles;

/// <summary>Arac listesi tablosunun alanlari.</summary>
public class VehicleDto
{
    public int Id { get; set; }

    public string PlateNumber { get; set; } = string.Empty;

    /// <summary>Duzenleme formunu doldurmak icin gerekli.</summary>
    public int VehicleType { get; set; }

    public string VehicleTypeLabel { get; set; } = string.Empty;

    public string Brand { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public int? ModelYear { get; set; }

    public bool IsActive { get; set; }

    /// <summary>Araca bagli ceza sayisi; silinebilirligi kullaniciya gosterir.</summary>
    public int PenaltyCount { get; set; }
}