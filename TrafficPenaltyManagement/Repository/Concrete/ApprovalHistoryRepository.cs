using Microsoft.EntityFrameworkCore;
using TrafficPenaltyManagement.Data;
using TrafficPenaltyManagement.Models.Entities;
using TrafficPenaltyManagement.Repository.Abstract;

namespace TrafficPenaltyManagement.Repository.Concrete;

public class ApprovalHistoryRepository
    : GenericRepository<PenaltyApprovalHistory>,
      IApprovalHistoryRepository
{
    public ApprovalHistoryRepository(AppDbContext context)
        : base(context)
    {
    }

    public Task<List<PenaltyApprovalHistory>> GetByPenaltyIdAsync(
        int penaltyId,
        CancellationToken cancellationToken = default)
        => DbSet
            .AsNoTracking()
            .Include(h => h.User)
            .Where(h => h.TrafficPenaltyId == penaltyId)
            .OrderByDescending(h => h.ActionDate)
            .ThenByDescending(h => h.Id)
            .ToListAsync(cancellationToken);
}