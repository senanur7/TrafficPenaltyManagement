using Microsoft.EntityFrameworkCore;
using TrafficPenaltyManagement.Data;
using TrafficPenaltyManagement.Models.Entities;
using TrafficPenaltyManagement.Repository.Abstract;

namespace TrafficPenaltyManagement.Repository.Concrete;

public class PenaltyRepository
    : GenericRepository<TrafficPenaltyRecord>, IPenaltyRepository
{
    public PenaltyRepository(AppDbContext context)
        : base(context)
    {
    }

    public Task<TrafficPenaltyRecord?> GetDetailAsync(
        int id,
        CancellationToken cancellationToken = default)
        => DbSet
            .Include(p => p.Vehicle)
            .Include(p => p.CreatedByUser)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public Task<bool> PenaltyNumberExistsAsync(
        string penaltyNumber,
        int? excludeId = null,
        CancellationToken cancellationToken = default)
        => DbSet.AnyAsync(
            p => p.PenaltyNumber == penaltyNumber
                 && (excludeId == null || p.Id != excludeId),
            cancellationToken);
}