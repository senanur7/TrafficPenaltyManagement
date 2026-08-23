using TrafficPenaltyManagement.DTOs.Common;
using TrafficPenaltyManagement.DTOs.Penalties;
using TrafficPenaltyManagement.DTOs.Vehicles;

namespace TrafficPenaltyManagement.Models.ViewModels;

/// <summary>
/// Ceza liste ekranındaki filtreleri ve sayfalanmış sonucu taşır.
/// </summary>
public class PenaltyListViewModel
{
    public PenaltyFilterDto Filter { get; set; } = new();

    public PagedResult<PenaltyListDto> Result { get; set; } = new();

    public List<EnumOptionDto> Statuses { get; set; } = new();

    public List<VehicleLookupDto> Vehicles { get; set; } = new();

    /// <summary>
    /// Sayfanın kullanıcının onayını bekleyen kayıtları gösterip göstermediğini belirtir.
    /// </summary>
    public bool IsApprovalInbox { get; set; }
}