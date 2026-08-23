using TrafficPenaltyManagement.DTOs.Common;

namespace TrafficPenaltyManagement.Services.Abstract;

/// <summary>Arayüzde kullanılacak enum seçeneklerini sağlar.</summary>
public interface ILookupService
{
    List<EnumOptionDto> GetVehicleTypes();

    List<EnumOptionDto> GetPenaltyTypes();

    List<EnumOptionDto> GetPenaltyStatuses();
}