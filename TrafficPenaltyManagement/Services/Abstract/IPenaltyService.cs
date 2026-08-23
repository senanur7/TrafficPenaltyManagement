using TrafficPenaltyManagement.DTOs.Common;
using TrafficPenaltyManagement.DTOs.Penalties;

namespace TrafficPenaltyManagement.Services.Abstract;

public interface IPenaltyService
{
    Task<PagedResult<PenaltyListDto>> GetPagedAsync(
        PenaltyFilterDto filter,
        CancellationToken cancellationToken = default);

    Task<PenaltyDetailDto> GetDetailAsync(
        int id,
        CancellationToken cancellationToken = default);
    Task<PenaltyStatsDto> GetStatsAsync(
    CancellationToken cancellationToken = default);

    Task<List<ApprovalHistoryDto>> GetHistoryAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<PenaltyDetailDto> CreateAsync(
        PenaltyCreateDto dto,
        int currentUserId,
        CancellationToken cancellationToken = default);

    Task<PenaltyDetailDto> UpdateAsync(
        int id,
        PenaltyUpdateDto dto,
        int currentUserId,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        int id,
        int currentUserId,
        CancellationToken cancellationToken = default);

    /// <summary>Kaydı yönetici onay sürecine gönderir.</summary>
    Task<PenaltyDetailDto> SubmitAsync(
        int id,
        int currentUserId,
        string? description,
        CancellationToken cancellationToken = default);

    Task<PenaltyDetailDto> ApproveAsync(
        int id,
        int currentUserId,
        string? description,
        CancellationToken cancellationToken = default);

    Task<PenaltyDetailDto> RejectAsync(
        int id,
        int currentUserId,
        string reason,
        CancellationToken cancellationToken = default);
}