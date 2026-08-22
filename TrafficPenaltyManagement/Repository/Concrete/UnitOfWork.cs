using TrafficPenaltyManagement.Data;
using TrafficPenaltyManagement.Repository.Abstract;

namespace TrafficPenaltyManagement.Repository.Concrete;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(
        AppDbContext context,
        IVehicleRepository vehicles)
    {
        _context = context;
        Vehicles = vehicles;
    }

    public IVehicleRepository Vehicles { get; }

    public Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
