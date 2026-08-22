using TrafficPenaltyManagement.Models.Enums;

namespace TrafficPenaltyManagement.Models.Entities;

/// <summary>
/// Ceza üzerinde yapılan her onay, ret ve güncelleme işleminin değişmez kaydını temsil eder.
/// Bu kayıtlar yalnızca eklenir; güncellenmez veya silinmez.
/// </summary>
public class PenaltyApprovalHistory : BaseEntity
{
    public int TrafficPenaltyId { get; set; }

    public TrafficPenaltyRecord TrafficPenalty { get; set; } = null!;

    /// <summary>İşlemi gerçekleştiren kullanıcının kimliğidir.</summary>
    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public ApprovalActionType ActionType { get; set; }

    public DateTime ActionDate { get; set; } = DateTime.UtcNow;

    /// <summary>İşlem açıklaması veya zorunlu ret nedenidir.</summary>
    public string? Description { get; set; }

    public PenaltyStatus PreviousStatus { get; set; }

    public PenaltyStatus NewStatus { get; set; }
}
