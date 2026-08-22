namespace TrafficPenaltyManagement.DTOs.Penalties;

/// <summary>
/// Onay geçmişindeki bir işlem satırını temsil eder.
/// Ekranda kullanıcı, tarih, işlem ve durum değişikliği gösterilir.
/// </summary>
public class ApprovalHistoryDto
{
    public string UserName { get; set; } = string.Empty;

    public string UserRoleLabel { get; set; } = string.Empty;

    public DateTime ActionDate { get; set; }

    /// <summary>
    /// Zaman çizgisindeki işaretçinin rengini belirlemek için kullanılır.
    /// </summary>
    public int ActionType { get; set; }

    public string ActionTypeLabel { get; set; } = string.Empty;

    /// <summary>İşlem açıklaması veya ret nedenidir.</summary>
    public string? Description { get; set; }

    public string PreviousStatusLabel { get; set; } = string.Empty;

    public string NewStatusLabel { get; set; } = string.Empty;
}