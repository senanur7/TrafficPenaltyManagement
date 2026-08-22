using System.ComponentModel.DataAnnotations;

namespace TrafficPenaltyManagement.Models.Enums;

/// <summary>
/// Trafik cezasının ihlal türünü belirtir.
/// </summary>
public enum PenaltyType
{
    [Display(Name = "Hız İhlali")]
    HizIhlali = 1,

    [Display(Name = "Kırmızı Işık İhlali")]
    KirmiziIsikIhlali = 2,

    [Display(Name = "Hatalı Park")]
    HataliPark = 3,

    [Display(Name = "Emniyet Kemeri")]
    EmniyetKemeri = 4,

    [Display(Name = "Hatalı Sollama")]
    HataliSollama = 5,

    [Display(Name = "Diğer")]
    Diger = 99
}
