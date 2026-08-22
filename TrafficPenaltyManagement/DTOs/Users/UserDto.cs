namespace TrafficPenaltyManagement.DTOs.Users;

/// <summary>
/// Oturum açan kullanıcının ekranda ve rol kontrollerinde gereken bilgilerini taşır.
/// Parola bilgisi DTO içinde bulunmaz.
/// </summary>
public class UserDto
{
    public int Id { get; set; }

    public string UserName { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    /// <summary>Oturumdaki rol claim'ini oluşturmak için kullanılır.</summary>
    public int Role { get; set; }

    public string RoleLabel { get; set; } = string.Empty;
}