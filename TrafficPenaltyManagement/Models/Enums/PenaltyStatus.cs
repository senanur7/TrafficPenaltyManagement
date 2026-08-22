using System.ComponentModel.DataAnnotations;

namespace TrafficPenaltyManagement.Models.Enums;

/// <summary>
/// Onay sürecindeki durumları belirtir. Akış:
/// Yeni → Yönetici Onayı → Finans Onayı → Tamamlandı.
/// Bekleyen her aşamada ceza reddedilerek <see cref="Reddedildi"/> durumuna geçebilir.
/// </summary>
public enum PenaltyStatus
{
    [Display(Name = "Yeni")]
    Yeni = 1,

    [Display(Name = "Yönetici Onayı Bekliyor")]
    YoneticiOnayiBekliyor = 2,

    [Display(Name = "Finans Onayı Bekliyor")]
    FinansOnayiBekliyor = 3,

    [Display(Name = "Tamamlandı")]
    Tamamlandi = 4,

    [Display(Name = "Reddedildi")]
    Reddedildi = 5
}
