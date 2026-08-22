namespace TrafficPenaltyManagement.DTOs.Vehicles;

/// <summary>
/// Ceza formundaki araç seçim kutusunda kullanılacak temel araç bilgilerini taşır.
/// </summary>
public class VehicleLookupDto
{
    public int Id { get; set; }

    public string PlateNumber { get; set; } = string.Empty;

    public string Brand { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public string VehicleTypeLabel { get; set; } = string.Empty;
}
