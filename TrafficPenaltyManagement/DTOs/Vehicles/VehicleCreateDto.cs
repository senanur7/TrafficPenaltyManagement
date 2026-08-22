using System.ComponentModel.DataAnnotations;
using TrafficPenaltyManagement.Models.Enums;

namespace TrafficPenaltyManagement.DTOs.Vehicles;

public class VehicleCreateDto
{
    [Required(ErrorMessage = "Plaka zorunludur.")]
    [StringLength(20, MinimumLength = 5,
        ErrorMessage = "Plaka 5-20 karakter olmalıdır.")]
    [RegularExpression(@"^[0-9]{2}\s?[A-Za-z]{1,3}\s?[0-9]{2,5}$",
        ErrorMessage = "Plaka formatı geçersiz. Örnek: 34 ABC 123")]
    [Display(Name = "Plaka")]
    public string PlateNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Araç tipi zorunludur.")]
    [EnumDataType(typeof(VehicleType), ErrorMessage = "Geçersiz araç tipi.")]
    [Display(Name = "Araç tipi")]
    public VehicleType VehicleType { get; set; }

    [Required(ErrorMessage = "Marka zorunludur.")]
    [StringLength(100, ErrorMessage = "Marka en fazla 100 karakter olabilir.")]
    [Display(Name = "Marka")]
    public string Brand { get; set; } = string.Empty;

    [Required(ErrorMessage = "Model zorunludur.")]
    [StringLength(100, ErrorMessage = "Model en fazla 100 karakter olabilir.")]
    [Display(Name = "Model")]
    public string Model { get; set; } = string.Empty;

    [Range(1950, 2100,
        ErrorMessage = "Model yılı 1950-2100 aralığında olmalıdır.")]
    [Display(Name = "Model yılı")]
    public int? ModelYear { get; set; }

    [Display(Name = "Aktif")]
    public bool IsActive { get; set; } = true;
}