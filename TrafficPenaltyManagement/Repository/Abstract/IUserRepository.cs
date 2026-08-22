using TrafficPenaltyManagement.Models.Entities;

namespace TrafficPenaltyManagement.Repository.Abstract;

public interface IUserRepository : IGenericRepository<User>
{
    Task<List<User>> GetActiveUsersAsync(
        CancellationToken cancellationToken = default);

    Task<User?> GetByUserNameAsync(
        string userName,
        CancellationToken cancellationToken = default);
}