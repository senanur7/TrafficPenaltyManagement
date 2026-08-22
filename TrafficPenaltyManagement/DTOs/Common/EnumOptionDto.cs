namespace TrafficPenaltyManagement.DTOs.Common;

/// <summary>İstemcideki dropdown'lar için enum seçeneği.</summary>
public class EnumOptionDto
{
    public int Value { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>Display attribute'undan gelen Türkçe etiket.</summary>
    public string Label { get; set; } = string.Empty;
}
