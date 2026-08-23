using TrafficPenaltyManagement.DTOs.Penalties;

namespace TrafficPenaltyManagement.Models.ViewModels;

/// <summary>
/// Genel bakış sayfasında gösterilecek istatistikleri,
/// son ceza kayıtlarını ve kullanıcıyı bekleyen işlem sayısını taşır.
/// </summary>
public class DashboardViewModel
{
    public PenaltyStatsDto Stats { get; set; } = new();

    public List<PenaltyListDto> RecentPenalties { get; set; } = new();

    public int PendingForCurrentUser { get; set; }
}