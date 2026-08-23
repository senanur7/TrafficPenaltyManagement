using TrafficPenaltyManagement.DTOs.Penalties;

namespace TrafficPenaltyManagement.Models.ViewModels;

/// <summary>
/// Ceza detayını ve oturumdaki kullanıcının yapabileceği işlemleri taşır.
/// </summary>
public class PenaltyDetailViewModel
{
    public PenaltyDetailDto Penalty { get; set; } = null!;

    /// <summary>Kullanıcı bu aşamada onay veya ret verebilir mi?</summary>
    public bool CanApprove { get; set; }

    /// <summary>Kullanıcı kaydı onay sürecine gönderebilir mi?</summary>
    public bool CanSubmit { get; set; }

    /// <summary>Kullanıcı kaydı düzenleyebilir veya silebilir mi?</summary>
    public bool CanModify { get; set; }
}