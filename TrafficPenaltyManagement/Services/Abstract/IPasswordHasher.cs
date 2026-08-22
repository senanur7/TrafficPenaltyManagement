namespace TrafficPenaltyManagement.Services.Abstract;

/// <summary>
/// Parola özetleme işlemlerini tanımlar.
/// Parolalar veritabanında düz metin olarak tutulmaz.
/// </summary>
public interface IPasswordHasher
{
    /// <summary>Parolayı rastgele tuz ile özetler ve saklanabilir değeri döndürür.</summary>
    string Hash(string password);

    /// <summary>Girilen parolanın kayıtlı özetle eşleşip eşleşmediğini belirtir.</summary>
    bool Verify(string password, string encodedHash);
}