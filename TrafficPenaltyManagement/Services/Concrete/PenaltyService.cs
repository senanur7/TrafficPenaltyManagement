using Microsoft.EntityFrameworkCore;
using TrafficPenaltyManagement.BLL.Abstract;
using TrafficPenaltyManagement.BLL.Exceptions;
using TrafficPenaltyManagement.DTOs.Common;
using TrafficPenaltyManagement.DTOs.Penalties;
using TrafficPenaltyManagement.Models.Entities;
using TrafficPenaltyManagement.Models.Enums;
using TrafficPenaltyManagement.Repository.Abstract;
using TrafficPenaltyManagement.Services.Abstract;
using TrafficPenaltyManagement.Services.Mapping;

namespace TrafficPenaltyManagement.Services.Concrete;

/// <summary>
/// Ceza kayıtlarının CRUD ve onay işlemlerini yönetir.
/// Durum değiştiren her işlem aynı kayıt sırasında onay geçmişine de eklenir.
/// </summary>
public class PenaltyService : IPenaltyService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPenaltyWorkflow _workflow;

    public PenaltyService(
        IUnitOfWork unitOfWork,
        IPenaltyWorkflow workflow)
    {
        _unitOfWork = unitOfWork;
        _workflow = workflow;
    }

    public async Task<PagedResult<PenaltyListDto>> GetPagedAsync(
        PenaltyFilterDto filter,
        CancellationToken cancellationToken = default)
    {
        var query = _unitOfWork.Penalties.Query()
            .AsNoTracking()
            .Include(p => p.Vehicle)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim().ToLower();

            query = query.Where(p =>
                p.PenaltyNumber.ToLower().Contains(search)
                || p.Vehicle.PlateNumber.ToLower().Contains(search)
                || (p.DriverName != null
                    && p.DriverName.ToLower().Contains(search)));
        }

        if (filter.Status.HasValue)
        {
            query = query.Where(
                p => p.Status == filter.Status.Value);
        }

        if (filter.VehicleId.HasValue)
        {
            query = query.Where(
                p => p.VehicleId == filter.VehicleId.Value);
        }

        if (filter.PenaltyType.HasValue)
        {
            query = query.Where(
                p => p.PenaltyType == filter.PenaltyType.Value);
        }

        if (filter.StartDate.HasValue)
        {
            var start = filter.StartDate.Value.Date;

            query = query.Where(p => p.PenaltyDate >= start);
        }

        if (filter.EndDate.HasValue)
        {
            var endOfDay = filter.EndDate.Value.Date
                .AddDays(1)
                .AddTicks(-1);

            query = query.Where(p => p.PenaltyDate <= endOfDay);
        }

        if (filter.PendingForUserId.HasValue)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(
                filter.PendingForUserId.Value,
                cancellationToken)
                ?? throw NotFoundException.For(
                    "Kullanıcı",
                    filter.PendingForUserId.Value);

            var actionableStatuses = _workflow.Steps
                .Where(step =>
                    _workflow.CanUserAct(step.Status, user.Role))
                .Select(step => step.Status)
                .ToList();

            query = query.Where(
                p => actionableStatuses.Contains(p.Status));
        }

        var totalCount = await query.CountAsync(
            cancellationToken);

        var items = await query
            .OrderByDescending(p => p.PenaltyDate)
            .ThenByDescending(p => p.Id)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<PenaltyListDto>
        {
            Items = items
                .Select(p => p.ToListDto())
                .ToList(),
            TotalCount = totalCount,
            Page = filter.Page,
            PageSize = filter.PageSize
        };
    }

    public async Task<PenaltyDetailDto> GetDetailAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var penalty = await GetPenaltyOrThrowAsync(
            id,
            cancellationToken);

        var histories =
            await _unitOfWork.ApprovalHistories
                .GetByPenaltyIdAsync(id, cancellationToken);

        var dto = ToDetail(penalty);

        dto.ApprovalHistories = histories
            .Select(h => h.ToDto())
            .ToList();

        return dto;
    }

    public async Task<List<ApprovalHistoryDto>> GetHistoryAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        if (!await _unitOfWork.Penalties.AnyAsync(
                p => p.Id == id,
                cancellationToken))
        {
            throw NotFoundException.For("Trafik cezası", id);
        }

        var histories =
            await _unitOfWork.ApprovalHistories
                .GetByPenaltyIdAsync(id, cancellationToken);

        return histories
            .Select(h => h.ToDto())
            .ToList();
    }

    public async Task<PenaltyStatsDto> GetStatsAsync(
    CancellationToken cancellationToken = default)
    {
        var grouped = await _unitOfWork.Penalties
            .Query()
            .AsNoTracking()
            .GroupBy(penalty => penalty.Status)
            .Select(group => new
            {
                Status = group.Key,
                Count = group.Count(),
                Amount = group.Sum(penalty => penalty.Amount)
            })
            .ToListAsync(cancellationToken);

        int CountOf(PenaltyStatus status)
        {
            return grouped
                .FirstOrDefault(item => item.Status == status)
                ?.Count ?? 0;
        }

        return new PenaltyStatsDto
        {
            Total = grouped.Sum(item => item.Count),

            Yeni =
                CountOf(PenaltyStatus.Yeni),

            YoneticiOnayiBekliyor =
                CountOf(PenaltyStatus.YoneticiOnayiBekliyor),

            FinansOnayiBekliyor =
                CountOf(PenaltyStatus.FinansOnayiBekliyor),

            Tamamlandi =
                CountOf(PenaltyStatus.Tamamlandi),

            Reddedildi =
                CountOf(PenaltyStatus.Reddedildi),

            TotalAmount =
                grouped.Sum(item => item.Amount),

            CompletedAmount =
                grouped
                    .FirstOrDefault(item =>
                        item.Status == PenaltyStatus.Tamamlandi)
                    ?.Amount ?? 0m,

            VehicleCount =
                await _unitOfWork.Vehicles
                    .Query()
                    .CountAsync(cancellationToken)
        };
    }
    public async Task<PenaltyDetailDto> CreateAsync(
        PenaltyCreateDto dto,
        int currentUserId,
        CancellationToken cancellationToken = default)
    {
        var user = await GetUserOrThrowAsync(
            currentUserId,
            cancellationToken);

        var vehicle = await _unitOfWork.Vehicles.GetByIdAsync(
            dto.VehicleId,
            cancellationToken)
            ?? throw NotFoundException.For("Araç", dto.VehicleId);

        if (!vehicle.IsActive)
        {
            throw new BusinessRuleException(
                $"{vehicle.PlateNumber} plakalı araç pasif durumda. " +
                "Ceza kaydı oluşturulamaz.");
        }

        var penaltyNumber =
            NormalizePenaltyNumber(dto.PenaltyNumber);

        if (await _unitOfWork.Penalties
            .PenaltyNumberExistsAsync(
                penaltyNumber,
                null,
                cancellationToken))
        {
            throw new BusinessRuleException(
                $"{penaltyNumber} numaralı ceza zaten kayıtlı.");
        }

        EnsurePenaltyDateIsValid(dto.PenaltyDate);

        var penalty = new TrafficPenaltyRecord
        {
            PenaltyNumber = penaltyNumber,
            VehicleId = dto.VehicleId,
            PenaltyType = dto.PenaltyType,
            PenaltyDate = dto.PenaltyDate.Date,
            Amount = dto.Amount,
            Location = dto.Location?.Trim(),
            DriverName = dto.DriverName?.Trim(),
            Description = dto.Description?.Trim(),
            Status = PenaltyStatus.Yeni,
            CreatedByUserId = user.Id
        };

        await _unitOfWork.Penalties.AddAsync(
            penalty,
            cancellationToken);

        AddHistory(
            penalty,
            user.Id,
            ApprovalActionType.Olusturuldu,
            PenaltyStatus.Yeni,
            PenaltyStatus.Yeni,
            "Ceza kaydı oluşturuldu.");

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetDetailAsync(
            penalty.Id,
            cancellationToken);
    }

    public async Task<PenaltyDetailDto> UpdateAsync(
        int id,
        PenaltyUpdateDto dto,
        int currentUserId,
        CancellationToken cancellationToken = default)
    {
        var user = await GetUserOrThrowAsync(
            currentUserId,
            cancellationToken);

        var penalty = await GetPenaltyOrThrowAsync(
            id,
            cancellationToken);

        _workflow.EnsureCanModify(penalty);

        if (user.Role != UserRole.Admin
            && penalty.CreatedByUserId != user.Id)
        {
            throw new ForbiddenActionException(
                "Cezayı yalnızca kaydı oluşturan kullanıcı " +
                "veya admin güncelleyebilir.");
        }

        var vehicle = await _unitOfWork.Vehicles.GetByIdAsync(
            dto.VehicleId,
            cancellationToken)
            ?? throw NotFoundException.For("Araç", dto.VehicleId);

        if (!vehicle.IsActive)
        {
            throw new BusinessRuleException(
                $"{vehicle.PlateNumber} plakalı araç pasif durumda. " +
                "Ceza bu araca aktarılamaz.");
        }

        var penaltyNumber =
            NormalizePenaltyNumber(dto.PenaltyNumber);

        if (await _unitOfWork.Penalties
            .PenaltyNumberExistsAsync(
                penaltyNumber,
                id,
                cancellationToken))
        {
            throw new BusinessRuleException(
                $"{penaltyNumber} numaralı ceza " +
                "başka bir kayıtta kullanılıyor.");
        }

        EnsurePenaltyDateIsValid(dto.PenaltyDate);

        penalty.PenaltyNumber = penaltyNumber;
        penalty.VehicleId = vehicle.Id;
        penalty.PenaltyType = dto.PenaltyType;
        penalty.PenaltyDate = dto.PenaltyDate.Date;
        penalty.Amount = dto.Amount;
        penalty.Location = dto.Location?.Trim();
        penalty.DriverName = dto.DriverName?.Trim();
        penalty.Description = dto.Description?.Trim();
        penalty.UpdatedAt = DateTime.Now;

        _unitOfWork.Penalties.Update(penalty);

        AddHistory(
            penalty,
            user.Id,
            ApprovalActionType.Guncellendi,
            penalty.Status,
            penalty.Status,
            "Ceza bilgileri güncellendi.");

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetDetailAsync(
            penalty.Id,
            cancellationToken);
    }

    public async Task DeleteAsync(
        int id,
        int currentUserId,
        CancellationToken cancellationToken = default)
    {
        var user = await GetUserOrThrowAsync(
            currentUserId,
            cancellationToken);

        var penalty = await GetPenaltyOrThrowAsync(
            id,
            cancellationToken);

        _workflow.EnsureCanModify(penalty);

        if (user.Role != UserRole.Admin
            && penalty.CreatedByUserId != user.Id)
        {
            throw new ForbiddenActionException(
                "Cezayı yalnızca kaydı oluşturan kullanıcı " +
                "veya admin silebilir.");
        }

        _unitOfWork.Penalties.SoftDelete(penalty);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<PenaltyDetailDto> SubmitAsync(
        int id,
        int currentUserId,
        string? description,
        CancellationToken cancellationToken = default)
    {
        var user = await GetUserOrThrowAsync(
            currentUserId,
            cancellationToken);

        var penalty = await GetPenaltyOrThrowAsync(
            id,
            cancellationToken);

        _workflow.EnsureCanSubmit(penalty, user);

        var previousStatus = penalty.Status;
        var isResubmit =
            previousStatus == PenaltyStatus.Reddedildi;

        penalty.Status = _workflow.FirstApprovalStatus;
        penalty.RejectionReason = null;
        penalty.UpdatedAt = DateTime.Now;

        _unitOfWork.Penalties.Update(penalty);

        var defaultDescription = isResubmit
            ? "Reddedilen kayıt revize edilip tekrar onaya gönderildi."
            : "Kayıt onay sürecine gönderildi.";

        AddHistory(
            penalty,
            user.Id,
            isResubmit
                ? ApprovalActionType.RevizeEdildi
                : ApprovalActionType.OnayaGonderildi,
            previousStatus,
            penalty.Status,
            string.IsNullOrWhiteSpace(description)
                ? defaultDescription
                : description.Trim());

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetDetailAsync(
            penalty.Id,
            cancellationToken);
    }

    public async Task<PenaltyDetailDto> ApproveAsync(
        int id,
        int currentUserId,
        string? description,
        CancellationToken cancellationToken = default)
    {
        var user = await GetUserOrThrowAsync(
            currentUserId,
            cancellationToken);

        var penalty = await GetPenaltyOrThrowAsync(
            id,
            cancellationToken);

        _workflow.EnsureCanApprove(penalty, user);

        var previousStatus = penalty.Status;
        penalty.Status =
            _workflow.GetNextStatus(previousStatus);

        penalty.UpdatedAt = DateTime.Now;

        _unitOfWork.Penalties.Update(penalty);

        AddHistory(
            penalty,
            user.Id,
            ApprovalActionType.Onaylandi,
            previousStatus,
            penalty.Status,
            string.IsNullOrWhiteSpace(description)
                ? "Onaylandı."
                : description.Trim());

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetDetailAsync(
            penalty.Id,
            cancellationToken);
    }

    public async Task<PenaltyDetailDto> RejectAsync(
        int id,
        int currentUserId,
        string reason,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new BusinessRuleException(
                "Ret nedeni zorunludur.");
        }

        var user = await GetUserOrThrowAsync(
            currentUserId,
            cancellationToken);

        var penalty = await GetPenaltyOrThrowAsync(
            id,
            cancellationToken);

        _workflow.EnsureCanReject(penalty, user);

        var previousStatus = penalty.Status;

        penalty.Status = PenaltyStatus.Reddedildi;
        penalty.RejectionReason = reason.Trim();
        penalty.UpdatedAt = DateTime.Now;

        _unitOfWork.Penalties.Update(penalty);

        AddHistory(
            penalty,
            user.Id,
            ApprovalActionType.Reddedildi,
            previousStatus,
            penalty.Status,
            penalty.RejectionReason);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetDetailAsync(
            penalty.Id,
            cancellationToken);
    }

    /// <summary>
    /// Durum değişikliğini cezanın onay geçmişine ekler.
    /// </summary>
    private static void AddHistory(
        TrafficPenaltyRecord penalty,
        int userId,
        ApprovalActionType actionType,
        PenaltyStatus previousStatus,
        PenaltyStatus newStatus,
        string? description)
    {
        penalty.ApprovalHistories.Add(
            new PenaltyApprovalHistory
            {
                UserId = userId,
                ActionType = actionType,
                ActionDate = DateTime.UtcNow,
                PreviousStatus = previousStatus,
                NewStatus = newStatus,
                Description = description
            });
    }

    private PenaltyDetailDto ToDetail(
        TrafficPenaltyRecord penalty)
        => penalty.ToDetailDto(
            _workflow.GetResponsibleRole(penalty.Status),
            _workflow.IsEditable(penalty.Status));

    private async Task<TrafficPenaltyRecord>
        GetPenaltyOrThrowAsync(
            int id,
            CancellationToken cancellationToken)
        => await _unitOfWork.Penalties.GetDetailAsync(
                id,
                cancellationToken)
           ?? throw NotFoundException.For(
               "Trafik cezası",
               id);

    private async Task<User> GetUserOrThrowAsync(
        int userId,
        CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(
            userId,
            cancellationToken)
            ?? throw NotFoundException.For(
                "Kullanıcı",
                userId);

        if (!user.IsActive)
        {
            throw new ForbiddenActionException(
                $"{user.FullName} kullanıcısı pasif durumda. " +
                "İşlem yapılamaz.");
        }

        return user;
    }

    private static string NormalizePenaltyNumber(
        string penaltyNumber)
        => penaltyNumber.Trim().ToUpperInvariant();

    private static void EnsurePenaltyDateIsValid(
        DateTime penaltyDate)
    {
        if (penaltyDate.Date > DateTime.UtcNow.Date)
        {
            throw new BusinessRuleException(
                "Ceza tarihi gelecek bir tarih olamaz.");
        }
    }
}