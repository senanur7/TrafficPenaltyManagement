using System.ComponentModel.DataAnnotations;

namespace TrafficPenaltyManagement.Models.Enums;

/// <summary>Ceza onay geçmişinde kaydedilen işlem türlerini belirtir.</summary>
public enum ApprovalActionType
{
    [Display(Name = "Oluşturuldu")]
    Olusturuldu = 1,

    [Display(Name = "Onaya Gönderildi")]
    OnayaGonderildi = 2,

    [Display(Name = "Onaylandı")]
    Onaylandi = 3,

    [Display(Name = "Reddedildi")]
    Reddedildi = 4,

    [Display(Name = "Revize Edilip Tekrar Gönderildi")]
    RevizeEdildi = 5,

    [Display(Name = "Güncellendi")]
    Guncellendi = 6
}
