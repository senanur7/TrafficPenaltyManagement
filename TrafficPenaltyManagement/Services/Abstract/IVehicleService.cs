using TrafficPenaltyManagement.DTOs.Common;
using TrafficPenaltyManagement.DTOs.Vehicles;

namespace TrafficPenaltyManagement.Services.Abstract;

/// <summary>
/// Araç yönetimi için kullanılacak iş işlemlerini tanımlar.
/// </summary>
public interface IVehicleService
{
    Task<PagedResult<VehicleDto>> GetPagedAsync(
        VehicleFilterDto filter,
        CancellationToken cancellationToken = default);

    Task<List<VehicleLookupDto>> GetLookupAsync(
        CancellationToken cancellationToken = default);

    Task<VehicleDto> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<VehicleDto> CreateAsync(
        VehicleCreateDto dto,
        CancellationToken cancellationToken = default);

    Task<VehicleDto> UpdateAsync(
        int id,
        VehicleUpdateDto dto,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        int id,
        CancellationToken cancellationToken = default);
}
