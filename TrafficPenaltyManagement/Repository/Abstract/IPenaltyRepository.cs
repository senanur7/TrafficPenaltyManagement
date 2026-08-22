using TrafficPenaltyManagement.Models.Entities;

namespace TrafficPenaltyManagement.Repository.Abstract;

public interface IPenaltyRepository
    : IGenericRepository<TrafficPenaltyRecord>
{
    /// <summary>
    /// Cezayı araç ve oluşturan kullanıcı bilgisiyle birlikte getirir.
    /// </summary>
    Task<TrafficPenaltyRecord?> GetDetailAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<bool> PenaltyNumberExistsAsync(
        string penaltyNumber,
        int? excludeId = null,
        CancellationToken cancellationToken = default);
}