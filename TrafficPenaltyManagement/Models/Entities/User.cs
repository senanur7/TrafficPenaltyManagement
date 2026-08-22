using TrafficPenaltyManagement.Models.Enums;

namespace TrafficPenaltyManagement.Models.Entities;

/// <summary>
/// Sisteme giriş yapan ve onay aşamalarında işlem gerçekleştiren kullanıcıyı temsil eder.
/// </summary>
public class User : BaseEntity
{
    /// <summary>Girişte kullanılan benzersiz kullanıcı adıdır.</summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>Parolanın güvenli biçimde saklanan özet değeridir.</summary>
    public string PasswordHash { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public UserRole Role { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<PenaltyApprovalHistory> ApprovalHistories { get; set; }
    = new List<PenaltyApprovalHistory>();
}