using TrafficPenaltyManagement.BLL.Exceptions;
using TrafficPenaltyManagement.DTOs.Users;
using TrafficPenaltyManagement.Repository.Abstract;
using TrafficPenaltyManagement.Services.Abstract;
using TrafficPenaltyManagement.Services.Mapping;

namespace TrafficPenaltyManagement.Services.Concrete;

public class UserService : IUserService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;

    public UserService(
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher)
    {
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
    }

    public async Task<List<UserDto>> GetActiveUsersAsync(
        CancellationToken cancellationToken = default)
    {
        var users = await _unitOfWork.Users
            .GetActiveUsersAsync(cancellationToken);

        return users
            .Select(u => u.ToDto())
            .ToList();
    }

    public async Task<UserDto> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(
            id,
            cancellationToken)
            ?? throw NotFoundException.For("Kullanıcı", id);

        return user.ToDto();
    }

    public async Task<UserDto?> AuthenticateAsync(
        string userName,
        string password,
        CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetByUserNameAsync(
            userName.Trim(),
            cancellationToken);

        if (user is null || !user.IsActive)
        {
            return null;
        }

        return _passwordHasher.Verify(
            password,
            user.PasswordHash)
            ? user.ToDto()
            : null;
    }
}