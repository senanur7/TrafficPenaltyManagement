using System.ComponentModel.DataAnnotations;
using TrafficPenaltyManagement.Models.Enums;

namespace TrafficPenaltyManagement.DTOs.Penalties;

public class PenaltyCreateDto
{
    [Required(ErrorMessage = "Ceza numarası zorunludur.")]
    [StringLength(
        50,
        MinimumLength = 3,
        ErrorMessage = "Ceza numarası 3-50 karakter olmalıdır.")]
    [Display(Name = "Ceza numarası")]
    public string PenaltyNumber { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Araç seçimi zorunludur.")]
    [Display(Name = "Araç")]
    public int VehicleId { get; set; }

    [EnumDataType(
        typeof(PenaltyType),
        ErrorMessage = "Geçersiz ceza tipi.")]
    [Display(Name = "Ceza tipi")]
    public PenaltyType PenaltyType { get; set; } = PenaltyType.Diger;

    [Required(ErrorMessage = "Ceza tarihi zorunludur.")]
    [Display(Name = "Ceza tarihi")]
    [DataType(DataType.Date)]
    public DateTime PenaltyDate { get; set; }

    [Range(
        0.01,
        1_000_000,
        ErrorMessage = "Tutar 0,01 ile 1.000.000 arasında olmalıdır.")]
    [Display(Name = "Tutar")]
    public decimal Amount { get; set; }

    [StringLength(
        250,
        ErrorMessage = "Konum en fazla 250 karakter olabilir.")]
    [Display(Name = "Konum")]
    public string? Location { get; set; }

    [StringLength(
        150,
        ErrorMessage = "Sürücü adı en fazla 150 karakter olabilir.")]
    [Display(Name = "Sürücü")]
    public string? DriverName { get; set; }

    [StringLength(
        1000,
        ErrorMessage = "Açıklama en fazla 1000 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Description { get; set; }
}