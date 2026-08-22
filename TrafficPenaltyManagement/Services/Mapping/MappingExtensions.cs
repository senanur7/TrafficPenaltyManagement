using TrafficPenaltyManagement.DTOs.Vehicles;
using TrafficPenaltyManagement.Models.Common;
using TrafficPenaltyManagement.Models.Entities;

namespace TrafficPenaltyManagement.Services.Mapping;

/// <summary>
/// Entity → DTO dönüşümlerini içerir. Her ekran kendi DTO'sunu aldığı için
/// dönüşümler de ekran bazında ayrılmıştır.
/// </summary>
public static class MappingExtensions
{
    public static VehicleDto ToDto(
        this Vehicle vehicle,
        int penaltyCount = 0)
    {
        return new VehicleDto
        {
            Id = vehicle.Id,
            PlateNumber = vehicle.PlateNumber,
            VehicleType = (int)vehicle.VehicleType,
            VehicleTypeLabel = EnumHelper.GetLabel(vehicle.VehicleType),
            Brand = vehicle.Brand,
            Model = vehicle.Model,
            ModelYear = vehicle.ModelYear,
            IsActive = vehicle.IsActive,
            PenaltyCount = penaltyCount
        };
    }

    public static VehicleLookupDto ToLookupDto(this Vehicle vehicle)
    {
        return new VehicleLookupDto
        {
            Id = vehicle.Id,
            PlateNumber = vehicle.PlateNumber,
            Brand = vehicle.Brand,
            Model = vehicle.Model,
            VehicleTypeLabel = EnumHelper.GetLabel(vehicle.VehicleType)
        };
    }
}
