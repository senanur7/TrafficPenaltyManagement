using TrafficPenaltyManagement.Models.Entities;

namespace TrafficPenaltyManagement.Repository.Abstract;

/// <summary>
/// Araçlara özel veritabanı işlemlerini tanımlar.
/// </summary>
public interface IVehicleRepository : IGenericRepository<Vehicle>
{
    Task<Vehicle?> GetByPlateAsync(
        string plateNumber,
        CancellationToken cancellationToken = default);

    Task<bool> PlateExistsAsync(
        string plateNumber,
        int? excludeId = null,
        CancellationToken cancellationToken = default);

    Task<bool> HasPenaltiesAsync(
    int vehicleId,
    CancellationToken cancellationToken = default);
}