namespace TrafficPenaltyManagement.BLL.Exceptions;

/// <summary>
/// İstenen kayıt bulunamadığında oluşan hata.
/// </summary>
public class NotFoundException : AppException
{
    public NotFoundException(string message)
        : base(message)
    {
    }

    public static NotFoundException For(
        string entityName,
        int id)
    {
        return new NotFoundException(
            $"{entityName} bulunamadı. (Id: {id})");
    }

    public override int StatusCode =>
        StatusCodes.Status404NotFound;

    public override string Title =>
        "Kayıt bulunamadı";
}