using System.ComponentModel.DataAnnotations;

namespace TrafficPenaltyManagement.DTOs.Penalties;

/// <summary>
/// Onaya gönderme ve onaylama formlarının gövdesidir.
/// İşlemi yapan kullanıcı formdan değil, oturumdan okunur.
/// </summary>
public class PenaltyActionDto
{
    [StringLength(
        1000,
        ErrorMessage = "Açıklama en fazla 1000 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Description { get; set; }
}