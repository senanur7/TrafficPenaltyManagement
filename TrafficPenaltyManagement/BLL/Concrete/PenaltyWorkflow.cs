using TrafficPenaltyManagement.BLL.Abstract;
using TrafficPenaltyManagement.BLL.Exceptions;
using TrafficPenaltyManagement.Models.Common;
using TrafficPenaltyManagement.Models.Entities;
using TrafficPenaltyManagement.Models.Enums;

namespace TrafficPenaltyManagement.BLL.Concrete;

/// <summary>
/// Onay akışını ve durum geçiş kurallarını yönetir.
/// Akış: Yeni → Yönetici Onayı → Finans Onayı → Tamamlandı.
/// </summary>
public class PenaltyWorkflow : IPenaltyWorkflow
{
    private static readonly WorkflowStep[] WorkflowSteps =
    {
        new(
            1,
            PenaltyStatus.YoneticiOnayiBekliyor,
            UserRole.Yonetici,
            PenaltyStatus.FinansOnayiBekliyor),

        new(
            2,
            PenaltyStatus.FinansOnayiBekliyor,
            UserRole.Finans,
            PenaltyStatus.Tamamlandi)
    };

    public IReadOnlyList<WorkflowStep> Steps => WorkflowSteps;

    public PenaltyStatus FirstApprovalStatus
        => WorkflowSteps[0].Status;

    public bool IsPendingStatus(PenaltyStatus status)
        => WorkflowSteps.Any(step => step.Status == status);

    public UserRole? GetResponsibleRole(PenaltyStatus status)
        => WorkflowSteps
            .FirstOrDefault(step => step.Status == status)?
            .RequiredRole;

    public bool CanUserAct(PenaltyStatus status, UserRole role)
    {
        var responsibleRole = GetResponsibleRole(status);

        if (responsibleRole is null)
        {
            return false;
        }

        return role == UserRole.Admin || role == responsibleRole;
    }

    public bool IsEditable(PenaltyStatus status)
        => status is PenaltyStatus.Yeni
            or PenaltyStatus.Reddedildi;

    public PenaltyStatus GetNextStatus(PenaltyStatus status)
    {
        var step = WorkflowSteps
            .FirstOrDefault(s => s.Status == status)
            ?? throw new BusinessRuleException(
                $"'{EnumHelper.GetLabel(status)}' durumundaki bir ceza " +
                "için onay adımı tanımlı değil.");

        return step.NextStatus;
    }

    public void EnsureCanSubmit(
        TrafficPenaltyRecord penalty,
        User user)
    {
        if (penalty.Status is not (
            PenaltyStatus.Yeni or PenaltyStatus.Reddedildi))
        {
            throw new BusinessRuleException(
                "Yalnızca 'Yeni' veya 'Reddedildi' durumundaki " +
                "cezalar onaya gönderilebilir. " +
                $"Mevcut durum: {EnumHelper.GetLabel(penalty.Status)}.");
        }

        if (user.Role != UserRole.Admin
            && penalty.CreatedByUserId != user.Id)
        {
            throw new ForbiddenActionException(
                "Cezayı yalnızca kaydı oluşturan kullanıcı " +
                "veya admin onaya gönderebilir.");
        }
    }

    public void EnsureCanApprove(
        TrafficPenaltyRecord penalty,
        User user)
    {
        EnsurePending(penalty);

        if (!CanUserAct(penalty.Status, user.Role))
        {
            var responsibleRole =
                GetResponsibleRole(penalty.Status)!.Value;

            throw new ForbiddenActionException(
                $"Bu ceza '{EnumHelper.GetLabel(responsibleRole)}' " +
                "rolünün onayını bekliyor. " +
                $"'{EnumHelper.GetLabel(user.Role)}' rolü " +
                "bu aşamada işlem yapamaz.");
        }
    }

    public void EnsureCanReject(
        TrafficPenaltyRecord penalty,
        User user)
    {
        EnsureCanApprove(penalty, user);
    }

    public void EnsureCanModify(TrafficPenaltyRecord penalty)
    {
        if (!IsEditable(penalty.Status))
        {
            throw new BusinessRuleException(
                $"'{EnumHelper.GetLabel(penalty.Status)}' durumundaki " +
                "bir ceza değiştirilemez veya silinemez. " +
                "Yalnızca 'Yeni' ve 'Reddedildi' durumundaki " +
                "kayıtlar düzenlenebilir.");
        }
    }

    private void EnsurePending(TrafficPenaltyRecord penalty)
    {
        if (!IsPendingStatus(penalty.Status))
        {
            throw new BusinessRuleException(
                $"'{EnumHelper.GetLabel(penalty.Status)}' durumundaki " +
                "bir ceza için onay veya ret işlemi yapılamaz.");
        }
    }
}