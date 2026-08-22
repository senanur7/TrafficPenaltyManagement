namespace TrafficPenaltyManagement.BLL.Exceptions;

/// <summary>
/// Uygulama tarafından bilinçli olarak oluşturulan ve kullanıcıya mesajı
/// gösterilebilen hataların temel sınıfıdır.
/// </summary>
public abstract class AppException : Exception
{
    protected AppException(string message)
        : base(message)
    {
    }

    public abstract int StatusCode { get; }

    public abstract string Title { get; }
}
