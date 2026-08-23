using TrafficPenaltyManagement.DTOs.Common;
using TrafficPenaltyManagement.Models.Common;
using TrafficPenaltyManagement.Models.Enums;
using TrafficPenaltyManagement.Services.Abstract;

namespace TrafficPenaltyManagement.Services.Concrete;

public class LookupService : ILookupService
{
    public List<EnumOptionDto> GetVehicleTypes()
    {
        return EnumHelper.GetOptions<VehicleType>();
    }

    public List<EnumOptionDto> GetPenaltyTypes()
    => EnumHelper.GetOptions<PenaltyType>();

    public List<EnumOptionDto> GetPenaltyStatuses()
        => EnumHelper.GetOptions<PenaltyStatus>();
}
