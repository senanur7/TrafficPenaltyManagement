namespace TrafficPenaltyManagement.BLL.Exceptions;

/// <summary>
/// Bir iş kuralı ihlal edildiğinde oluşan hata.
/// Örnek: tamamlanmış cezayı güncellemeye çalışmak.
/// </summary>
public class BusinessRuleException : AppException
{
    public BusinessRuleException(string message)
        : base(message)
    {
    }

    public override int StatusCode =>
        StatusCodes.Status400BadRequest;

    public override string Title =>
        "İşlem yapılamadı";
}
