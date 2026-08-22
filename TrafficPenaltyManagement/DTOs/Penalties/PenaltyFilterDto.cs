using TrafficPenaltyManagement.DTOs.Common;
using TrafficPenaltyManagement.Models.Enums;

namespace TrafficPenaltyManagement.DTOs.Penalties;

public class PenaltyFilterDto : PageRequest
{
    /// <summary>
    /// Ceza numarası, plaka veya sürücü adında aranacak metindir.
    /// </summary>
    public string? Search { get; set; }

    public PenaltyStatus? Status { get; set; }

    public int? VehicleId { get; set; }

    public PenaltyType? PenaltyType { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    /// <summary>
    /// Doluysa yalnızca bu kullanıcının işlem yapabileceği kayıtları getirir.
    /// </summary>
    public int? PendingForUserId { get; set; }
}