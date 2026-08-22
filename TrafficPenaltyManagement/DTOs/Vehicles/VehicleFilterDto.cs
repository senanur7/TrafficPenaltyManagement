using TrafficPenaltyManagement.DTOs.Common;
using TrafficPenaltyManagement.Models.Enums;

namespace TrafficPenaltyManagement.DTOs.Vehicles;

/// <summary>
/// Araç listesindeki arama, filtreleme ve sayfalama alanlarını taşır.
/// </summary>
public class VehicleFilterDto : PageRequest
{
    /// <summary> Plaka, marka veya modelde geçen arama metni.</summary>
    public string? Search { get; set; }

    public VehicleType? VehicleType { get; set; }

    public bool? IsActive { get; set; }
}
