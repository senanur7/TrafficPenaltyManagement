namespace TrafficPenaltyManagement.DTOs.Penalties;

/// <summary>
/// Ceza listesi tablosunun ihtiyaç duyduğu alanları içerir.
/// Detay alanları liste sorgusuna gereksiz veri taşımamak için burada bulunmaz.
/// </summary>
public class PenaltyListDto
{
    public int Id { get; set; }

    public string PenaltyNumber { get; set; } = string.Empty;

    public string PlateNumber { get; set; } = string.Empty;

    public string PenaltyTypeLabel { get; set; } = string.Empty;

    public DateTime PenaltyDate { get; set; }

    public decimal Amount { get; set; }

    /// <summary>Durum rozetinin rengini belirlemek için kullanılır.</summary>
    public int Status { get; set; }

    public string StatusLabel { get; set; } = string.Empty;
}