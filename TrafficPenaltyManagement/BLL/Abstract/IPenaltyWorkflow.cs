using TrafficPenaltyManagement.Models.Entities;
using TrafficPenaltyManagement.Models.Enums;

namespace TrafficPenaltyManagement.BLL.Abstract;

/// <summary>
/// Onay sürecinin kurallarını tanımlar.
/// Servis katmanı durum geçişlerini bu kurallara göre gerçekleştirir.
/// </summary>
public interface IPenaltyWorkflow
{
    /// <summary>Onay zincirinin sıralı adımlarıdır.</summary>
    IReadOnlyList<WorkflowStep> Steps { get; }

    /// <summary>
    /// Yeni bir ceza onaya gönderildiğinde geçilecek ilk durumdur.
    /// </summary>
    PenaltyStatus FirstApprovalStatus { get; }

    /// <summary>Verilen durumun bir onay bekleme aşaması olup olmadığını belirtir.</summary>
    bool IsPendingStatus(PenaltyStatus status);

    /// <summary>
    /// Verilen durumda işlem yapabilecek rolü döndürür.
    /// Durum bir onay aşaması değilse null döner.
    /// </summary>
    UserRole? GetResponsibleRole(PenaltyStatus status);

    bool CanUserAct(PenaltyStatus status, UserRole role);

    /// <summary>
    /// Cezanın mevcut durumunda düzenlenip düzenlenemeyeceğini belirtir.
    /// </summary>
    bool IsEditable(PenaltyStatus status);

    /// <summary>Onay verildiğinde geçilecek sonraki durumu döndürür.</summary>
    PenaltyStatus GetNextStatus(PenaltyStatus status);

    void EnsureCanSubmit(TrafficPenaltyRecord penalty, User user);

    void EnsureCanApprove(TrafficPenaltyRecord penalty, User user);

    void EnsureCanReject(TrafficPenaltyRecord penalty, User user);

    void EnsureCanModify(TrafficPenaltyRecord penalty);
}

/// <summary>
/// Onay akışındaki tek bir adımı temsil eder.
/// </summary>
public record WorkflowStep(
    int Order,
    PenaltyStatus Status,
    UserRole RequiredRole,
    PenaltyStatus NextStatus);