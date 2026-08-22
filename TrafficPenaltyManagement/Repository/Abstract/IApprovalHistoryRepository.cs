using TrafficPenaltyManagement.Models.Entities;

namespace TrafficPenaltyManagement.Repository.Abstract;

public interface IApprovalHistoryRepository
    : IGenericRepository<PenaltyApprovalHistory>
{
    Task<List<PenaltyApprovalHistory>> GetByPenaltyIdAsync(
        int penaltyId,
        CancellationToken cancellationToken = default);
}