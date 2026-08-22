using TrafficPenaltyManagement.Data;
using TrafficPenaltyManagement.Repository.Abstract;

namespace TrafficPenaltyManagement.Repository.Concrete;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(
        AppDbContext context,
        IVehicleRepository vehicles,
        IPenaltyRepository penalties,
        IApprovalHistoryRepository approvalHistories,
        IUserRepository users)
    {
        _context = context;
        Vehicles = vehicles;
        Penalties = penalties;
        ApprovalHistories = approvalHistories;
        Users = users;
    }

    public IVehicleRepository Vehicles { get; }

    public IPenaltyRepository Penalties { get; }

    public IApprovalHistoryRepository ApprovalHistories { get; }

    public IUserRepository Users { get; }

    public Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}