using Microsoft.EntityFrameworkCore;
using TrafficPenaltyManagement.Data;
using TrafficPenaltyManagement.Models.Entities;
using TrafficPenaltyManagement.Repository.Abstract;

namespace TrafficPenaltyManagement.Repository.Concrete;

public class VehicleRepository
    : GenericRepository<Vehicle>, IVehicleRepository
{
    public VehicleRepository(AppDbContext context)
        : base(context)
    {
    }

    public Task<Vehicle?> GetByPlateAsync(
        string plateNumber,
        CancellationToken cancellationToken = default)
    {
        return DbSet.FirstOrDefaultAsync(
            vehicle => vehicle.PlateNumber == plateNumber,
            cancellationToken);
    }

    public Task<bool> PlateExistsAsync(
        string plateNumber,
        int? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        return DbSet.AnyAsync(
            vehicle =>
                vehicle.PlateNumber == plateNumber &&
                (excludeId == null || vehicle.Id != excludeId),
            cancellationToken);
    }

    public Task<bool> HasPenaltiesAsync(
    int vehicleId,
    CancellationToken cancellationToken = default)
    {
        return Context.Set<TrafficPenaltyRecord>()
            .AnyAsync(
                penalty => penalty.VehicleId == vehicleId,
                cancellationToken);
    }
}
