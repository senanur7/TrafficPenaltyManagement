namespace TrafficPenaltyManagement.DTOs.Penalties;

/// <summary>
/// Ceza detay sayfasının ihtiyaç duyduğu alanları içerir.
/// Liste ve detay ekranlarının ihtiyaçları farklı olduğu için ayrı tutulur.
/// </summary>
public class PenaltyDetailDto
{
    public int Id { get; set; }

    public string PenaltyNumber { get; set; } = string.Empty;

    public int VehicleId { get; set; }

    public string PlateNumber { get; set; } = string.Empty;

    public string VehicleTypeLabel { get; set; } = string.Empty;

    public string Brand { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public int PenaltyType { get; set; }

    public string PenaltyTypeLabel { get; set; } = string.Empty;

    public DateTime PenaltyDate { get; set; }

    public decimal Amount { get; set; }

    public int Status { get; set; }

    public string StatusLabel { get; set; } = string.Empty;

    public string? DriverName { get; set; }

    public string? Location { get; set; }

    public string? Description { get; set; }

    public string? RejectionReason { get; set; }

    public int CreatedByUserId { get; set; }

    public string CreatedByUserName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Kaydın şu anda hangi rolün işlem yapmasını beklediğini belirtir.
    /// </summary>
    public string? WaitingForRoleLabel { get; set; }

    /// <summary>
    /// Kaydın mevcut durumunda düzenlenip düzenlenemeyeceğini belirtir.
    /// </summary>
    public bool CanEdit { get; set; }

    public List<ApprovalHistoryDto> ApprovalHistories { get; set; }
        = new();
}