using Microsoft.EntityFrameworkCore;
using TrafficPenaltyManagement.Data;
using TrafficPenaltyManagement.Models.Entities;
using TrafficPenaltyManagement.Repository.Abstract;

namespace TrafficPenaltyManagement.Repository.Concrete;

public class UserRepository
    : GenericRepository<User>, IUserRepository
{
    public UserRepository(AppDbContext context)
        : base(context)
    {
    }

    public Task<List<User>> GetActiveUsersAsync(
        CancellationToken cancellationToken = default)
        => DbSet
            .AsNoTracking()
            .Where(u => u.IsActive)
            .OrderBy(u => u.Role)
            .ThenBy(u => u.FullName)
            .ToListAsync(cancellationToken);

    public Task<User?> GetByUserNameAsync(
        string userName,
        CancellationToken cancellationToken = default)
        => DbSet.FirstOrDefaultAsync(
            u => u.UserName == userName,
            cancellationToken);
}