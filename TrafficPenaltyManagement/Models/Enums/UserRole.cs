using System.ComponentModel.DataAnnotations;

namespace TrafficPenaltyManagement.Models.Enums;

/// <summary> 
/// Onay aşamalarındaki yetkiyi belirleyen rolleri belirtir.
/// <see cref="Admin"/> tüm aşamalarda işlem yapabilir.
/// </summary>
public enum UserRole
{
    [Display(Name = "Operatör")]
    Operator = 1,

    [Display(Name = "Yönetici")]
    Yonetici = 2,

    [Display(Name = "Finans")]
    Finans = 3,

    [Display(Name = "Admin")]
    Admin = 4
}
