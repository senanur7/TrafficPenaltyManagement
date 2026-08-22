using System.ComponentModel.DataAnnotations;

namespace TrafficPenaltyManagement.DTOs.Penalties;

public class PenaltyRejectDto
{
    /// <summary>Case gereği ret nedeni zorunludur.</summary>
    [Required(ErrorMessage = "Ret nedeni zorunludur.")]
    [StringLength(
        1000,
        MinimumLength = 5,
        ErrorMessage = "Ret nedeni 5-1000 karakter olmalıdır.")]
    [Display(Name = "Ret nedeni")]
    public string Reason { get; set; } = string.Empty;
}