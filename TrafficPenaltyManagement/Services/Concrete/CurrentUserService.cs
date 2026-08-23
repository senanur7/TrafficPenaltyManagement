using System.Security.Claims;
using TrafficPenaltyManagement.BLL.Exceptions;
using TrafficPenaltyManagement.Models.Enums;
using TrafficPenaltyManagement.Services.Abstract;

namespace TrafficPenaltyManagement.Services.Concrete;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(
        IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? Principal
        => _httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated
        => Principal?.Identity?.IsAuthenticated == true;

    public int UserId
    {
        get
        {
            var value = Principal?.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(value, out var userId))
            {
                throw new ForbiddenActionException(
                    "Oturum bulunamadı. Lütfen tekrar giriş yapın.");
            }

            return userId;
        }
    }

    public string FullName
        => Principal?.FindFirstValue(ClaimTypes.Name)
           ?? string.Empty;

    public UserRole Role
    {
        get
        {
            var value = Principal?.FindFirstValue(
                ClaimTypes.Role);

            if (!Enum.TryParse<UserRole>(value, out var role))
            {
                throw new ForbiddenActionException(
                    "Oturum bulunamadı. Lütfen tekrar giriş yapın.");
            }

            return role;
        }
    }
}