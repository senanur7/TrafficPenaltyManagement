namespace TrafficPenaltyManagement.Repository.Abstract;

/// <summary>
/// Aynı istek içindeki repository'leri tek bir DbContext ve tek bir transaction
/// üzerinde toplar. Onay işleminde hem ceza güncellemesi hem de geçmiş kaydı
/// birlikte kaydedilmelidir.
/// </summary>
public interface IUnitOfWork
{
    IVehicleRepository Vehicles { get; }

    IPenaltyRepository Penalties { get; }

    IApprovalHistoryRepository ApprovalHistories { get; }

    IUserRepository Users { get; }

    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
