namespace TrafficPenaltyManagement.DTOs.Penalties;

/// <summary>
/// Genel bakış sayfasındaki ceza durumlarını,
/// tutar özetlerini ve araç sayısını taşır.
/// </summary>
public class PenaltyStatsDto
{
    public int Total { get; set; }

    public int Yeni { get; set; }

    public int YoneticiOnayiBekliyor { get; set; }

    public int FinansOnayiBekliyor { get; set; }

    public int Tamamlandi { get; set; }

    public int Reddedildi { get; set; }

    public decimal TotalAmount { get; set; }

    public decimal CompletedAmount { get; set; }

    public int VehicleCount { get; set; }
}