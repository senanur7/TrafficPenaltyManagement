using TrafficPenaltyManagement.Models.Enums;

namespace TrafficPenaltyManagement.Services.Abstract;

/// <summary>
/// Oturumdaki kullanıcı bilgilerini cookie içindeki claim'lerden okur.
/// Controller ve servislerin kullanıcı kimliği ile rolüne erişmesini sağlar.
/// </summary>
public interface ICurrentUserService
{
    bool IsAuthenticated { get; }

    int UserId { get; }

    string FullName { get; }

    UserRole Role { get; }
}