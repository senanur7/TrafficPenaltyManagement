namespace TrafficPenaltyManagement.BLL.Exceptions;

/// <summary>
/// Kullanıcının rolü, cezanın bulunduğu aşamada işlem yapmaya yetkili olmadığında kullanılır.
/// </summary>
public class ForbiddenActionException : AppException
{
    public ForbiddenActionException(string message)
        : base(message)
    {
    }

    public override int StatusCode
        => StatusCodes.Status403Forbidden;

    public override string Title
        => "Yetkisiz işlem";
}