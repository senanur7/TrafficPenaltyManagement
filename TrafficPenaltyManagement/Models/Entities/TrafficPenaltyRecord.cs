using TrafficPenaltyManagement.Models.Enums;

namespace TrafficPenaltyManagement.Models.Entities;

/// <summary>
/// Trafik cezası kaydını ve güncel onay durumunu temsil eder.
/// </summary>
public class TrafficPenaltyRecord : BaseEntity
{
    /// <summary>Ceza tutanak numarasıdır ve benzersiz olmalıdır.</summary>
    public string PenaltyNumber { get; set; } = string.Empty;

    public int VehicleId { get; set; }

    public Vehicle Vehicle { get; set; } = null!;

    public PenaltyType PenaltyType { get; set; }

    /// <summary>Cezanın kesildiği tarihtir.</summary>
    public DateTime PenaltyDate { get; set; }

    public decimal Amount { get; set; }

    public string? Location { get; set; }

    public string? DriverName { get; set; }

    public string? Description { get; set; }

    public PenaltyStatus Status { get; set; } = PenaltyStatus.Yeni;

    /// <summary>
    /// Son ret gerekçesidir. Kayıt tekrar onaya gönderildiğinde temizlenir.
    /// </summary>
    public string? RejectionReason { get; set; }

    public int CreatedByUserId { get; set; }

    public User CreatedByUser { get; set; } = null!;

    public ICollection<PenaltyApprovalHistory> ApprovalHistories { get; set; }
    = new List<PenaltyApprovalHistory>();
}