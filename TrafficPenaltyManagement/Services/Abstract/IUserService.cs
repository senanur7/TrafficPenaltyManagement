using TrafficPenaltyManagement.DTOs.Users;

namespace TrafficPenaltyManagement.Services.Abstract;

public interface IUserService
{
    Task<List<UserDto>> GetActiveUsersAsync(
        CancellationToken cancellationToken = default);

    Task<UserDto> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Kullanıcı adı ve parolayı doğrular.
    /// Bilgiler geçersizse hangi alanın hatalı olduğunu açıklamadan null döner.
    /// </summary>
    Task<UserDto?> AuthenticateAsync(
        string userName,
        string password,
        CancellationToken cancellationToken = default);
}