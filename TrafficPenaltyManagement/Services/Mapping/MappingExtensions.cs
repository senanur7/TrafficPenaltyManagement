using TrafficPenaltyManagement.DTOs.Vehicles;
using TrafficPenaltyManagement.Models.Common;
using TrafficPenaltyManagement.Models.Entities;
using TrafficPenaltyManagement.DTOs.Penalties;
using TrafficPenaltyManagement.Models.Enums;
using TrafficPenaltyManagement.DTOs.Users;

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
    public static PenaltyListDto ToListDto(
    this TrafficPenaltyRecord penalty) => new()
    {
        Id = penalty.Id,
        PenaltyNumber = penalty.PenaltyNumber,
        PlateNumber = penalty.Vehicle?.PlateNumber ?? string.Empty,
        PenaltyTypeLabel = EnumHelper.GetLabel(penalty.PenaltyType),
        PenaltyDate = penalty.PenaltyDate,
        Amount = penalty.Amount,
        Status = (int)penalty.Status,
        StatusLabel = EnumHelper.GetLabel(penalty.Status)
    };

    public static PenaltyDetailDto ToDetailDto(
    this TrafficPenaltyRecord penalty,
    UserRole? waitingForRole,
    bool canEdit)
    {
        return new PenaltyDetailDto
        {
            Id = penalty.Id,
            PenaltyNumber = penalty.PenaltyNumber,
            VehicleId = penalty.VehicleId,
            PlateNumber = penalty.Vehicle?.PlateNumber ?? string.Empty,
            VehicleTypeLabel = penalty.Vehicle is null
                ? string.Empty
                : EnumHelper.GetLabel(penalty.Vehicle.VehicleType),
            Brand = penalty.Vehicle?.Brand ?? string.Empty,
            Model = penalty.Vehicle?.Model ?? string.Empty,
            PenaltyType = (int)penalty.PenaltyType,
            PenaltyTypeLabel = EnumHelper.GetLabel(penalty.PenaltyType),
            PenaltyDate = penalty.PenaltyDate,
            Amount = penalty.Amount,
            Status = (int)penalty.Status,
            StatusLabel = EnumHelper.GetLabel(penalty.Status),
            DriverName = penalty.DriverName,
            Location = penalty.Location,
            Description = penalty.Description,
            RejectionReason = penalty.RejectionReason,
            CreatedByUserId = penalty.CreatedByUserId,
            CreatedByUserName = penalty.CreatedByUser?.FullName ?? string.Empty,
            CreatedAt = penalty.CreatedAt,
            UpdatedAt = penalty.UpdatedAt,
            WaitingForRoleLabel = waitingForRole.HasValue
                ? EnumHelper.GetLabel(waitingForRole.Value)
                : null,
            CanEdit = canEdit
        };
    }
    public static ApprovalHistoryDto ToDto(
    this PenaltyApprovalHistory history) => new()
    {
        UserName = history.User?.FullName ?? string.Empty,
        UserRoleLabel = history.User is null
        ? string.Empty
        : EnumHelper.GetLabel(history.User.Role),
        ActionDate = history.ActionDate,
        ActionType = (int)history.ActionType,
        ActionTypeLabel = EnumHelper.GetLabel(history.ActionType),
        Description = history.Description,
        PreviousStatusLabel = EnumHelper.GetLabel(history.PreviousStatus),
        NewStatusLabel = EnumHelper.GetLabel(history.NewStatus)
    };

    public static UserDto ToDto(this User user) => new()
    {
        Id = user.Id,
        UserName = user.UserName,
        FullName = user.FullName,
        Email = user.Email,
        Role = (int)user.Role,
        RoleLabel = EnumHelper.GetLabel(user.Role)
    };

}
