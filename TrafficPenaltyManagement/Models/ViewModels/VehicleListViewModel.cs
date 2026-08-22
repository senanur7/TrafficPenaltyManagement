using TrafficPenaltyManagement.DTOs.Common;
using TrafficPenaltyManagement.DTOs.Vehicles;

namespace TrafficPenaltyManagement.Models.ViewModels;

/// <summary>
/// Araç listesi için filtreleri, sayfalanmış sonucu ve araç tipi seçeneklerini taşır.
/// </summary>
public class VehicleListViewModel
{
    public VehicleFilterDto Filter { get; set; } = new();

    public PagedResult<VehicleDto> Result { get; set; } = new();

    public List<EnumOptionDto> VehicleTypes { get; set; } = new();
}
