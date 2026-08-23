using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrafficPenaltyManagement.BLL.Abstract;
using TrafficPenaltyManagement.BLL.Exceptions;
using TrafficPenaltyManagement.DTOs.Penalties;
using TrafficPenaltyManagement.Models.Enums;
using TrafficPenaltyManagement.Models.ViewModels;
using TrafficPenaltyManagement.Services.Abstract;

namespace TrafficPenaltyManagement.Controllers;

[Authorize]
public class PenaltiesController : Controller
{
    private readonly IPenaltyService _penaltyService;
    private readonly IVehicleService _vehicleService;
    private readonly ILookupService _lookupService;
    private readonly IPenaltyWorkflow _workflow;
    private readonly ICurrentUserService _currentUser;

    public PenaltiesController(
        IPenaltyService penaltyService,
        IVehicleService vehicleService,
        ILookupService lookupService,
        IPenaltyWorkflow workflow,
        ICurrentUserService currentUser)
    {
        _penaltyService = penaltyService;
        _vehicleService = vehicleService;
        _lookupService = lookupService;
        _workflow = workflow;
        _currentUser = currentUser;
    }

    public async Task<IActionResult> Index(
        [FromQuery] PenaltyFilterDto filter,
        CancellationToken cancellationToken)
    {
        var model = await BuildListModelAsync(
            filter,
            false,
            cancellationToken);

        return View(model);
    }

    /// <summary>
    /// Oturumdaki kullanıcının rolüne göre işlem yapabileceği kayıtları gösterir.
    /// </summary>
    public async Task<IActionResult> Inbox(
        [FromQuery] PenaltyFilterDto filter,
        CancellationToken cancellationToken)
    {
        filter.PendingForUserId = _currentUser.UserId;

        var model = await BuildListModelAsync(
            filter,
            true,
            cancellationToken);

        return View(nameof(Index), model);
    }

    public async Task<IActionResult> Details(
        int id,
        CancellationToken cancellationToken)
    {
        var penalty = await _penaltyService.GetDetailAsync(
            id,
            cancellationToken);

        return View(BuildDetailModel(penalty));
    }

    [HttpGet]
    [Authorize(Roles = "Operator,Admin")]
    public async Task<IActionResult> Create(
        CancellationToken cancellationToken)
    {
        await LoadFormListsAsync(cancellationToken);

        return View(new PenaltyCreateDto
        {
            PenaltyDate = DateTime.UtcNow.Date
        });
    }

    [HttpPost]
    [Authorize(Roles = "Operator,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        PenaltyCreateDto form,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await LoadFormListsAsync(cancellationToken);
            return View(form);
        }

        try
        {
            var created = await _penaltyService.CreateAsync(
                form,
                _currentUser.UserId,
                cancellationToken);

            TempData["SuccessMessage"] =
                $"{created.PenaltyNumber} numaralı ceza kaydı oluşturuldu.";

            return RedirectToAction(
                nameof(Details),
                new { id = created.Id });
        }
        catch (AppException exception)
        {
            ModelState.AddModelError(
                string.Empty,
                exception.Message);

            await LoadFormListsAsync(cancellationToken);
            return View(form);
        }
    }

    [HttpGet]
    [Authorize(Roles = "Operator,Admin")]
    public async Task<IActionResult> Edit(
        int id,
        CancellationToken cancellationToken)
    {
        var penalty = await _penaltyService.GetDetailAsync(
            id,
            cancellationToken);

        EnsureCanModify(penalty);

        var form = new PenaltyUpdateDto
        {
            PenaltyNumber = penalty.PenaltyNumber,
            VehicleId = penalty.VehicleId,
            PenaltyType =
                (PenaltyType)penalty.PenaltyType,
            PenaltyDate = penalty.PenaltyDate,
            Amount = penalty.Amount,
            Location = penalty.Location,
            DriverName = penalty.DriverName,
            Description = penalty.Description
        };

        ViewBag.PenaltyId = id;

        await LoadFormListsAsync(cancellationToken);

        return View(form);
    }

    [HttpPost]
    [Authorize(Roles = "Operator,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        PenaltyUpdateDto form,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.PenaltyId = id;

            await LoadFormListsAsync(cancellationToken);
            return View(form);
        }

        try
        {
            await _penaltyService.UpdateAsync(
                id,
                form,
                _currentUser.UserId,
                cancellationToken);

            TempData["SuccessMessage"] =
                "Ceza bilgileri güncellendi.";

            return RedirectToAction(
                nameof(Details),
                new { id });
        }
        catch (AppException exception)
        {
            ModelState.AddModelError(
                string.Empty,
                exception.Message);

            ViewBag.PenaltyId = id;

            await LoadFormListsAsync(cancellationToken);
            return View(form);
        }
    }

    [HttpPost]
    [Authorize(Roles = "Operator,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            await _penaltyService.DeleteAsync(
                id,
                _currentUser.UserId,
                cancellationToken);

            TempData["SuccessMessage"] =
                "Ceza kaydı silindi.";
        }
        catch (AppException exception)
        {
            TempData["ErrorMessage"] = exception.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = "Operator,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(
        int id,
        PenaltyActionDto form,
        CancellationToken cancellationToken)
    {
        try
        {
            await _penaltyService.SubmitAsync(
                id,
                _currentUser.UserId,
                form.Description,
                cancellationToken);

            TempData["SuccessMessage"] =
                "Kayıt onay sürecine gönderildi.";
        }
        catch (AppException exception)
        {
            TempData["ErrorMessage"] = exception.Message;
        }

        return RedirectToAction(
            nameof(Details),
            new { id });
    }

    [HttpPost]
    [Authorize(Roles = "Yonetici,Finans,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(
        int id,
        PenaltyActionDto form,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _penaltyService.ApproveAsync(
                id,
                _currentUser.UserId,
                form.Description,
                cancellationToken);

            TempData["SuccessMessage"] =
                $"Onay verildi. Yeni durum: {result.StatusLabel}.";
        }
        catch (AppException exception)
        {
            TempData["ErrorMessage"] = exception.Message;
        }

        return RedirectToAction(
            nameof(Details),
            new { id });
    }

    [HttpPost]
    [Authorize(Roles = "Yonetici,Finans,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(
        int id,
        PenaltyRejectDto form,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] =
                "Ret nedeni zorunludur ve en az 5 karakter olmalıdır.";

            return RedirectToAction(
                nameof(Details),
                new { id });
        }

        try
        {
            await _penaltyService.RejectAsync(
                id,
                _currentUser.UserId,
                form.Reason,
                cancellationToken);

            TempData["SuccessMessage"] =
                "Ceza reddedildi.";
        }
        catch (AppException exception)
        {
            TempData["ErrorMessage"] = exception.Message;
        }

        return RedirectToAction(
            nameof(Details),
            new { id });
    }

    private async Task<PenaltyListViewModel>
        BuildListModelAsync(
            PenaltyFilterDto filter,
            bool isApprovalInbox,
            CancellationToken cancellationToken)
    {
        return new PenaltyListViewModel
        {
            Filter = filter,
            Result = await _penaltyService.GetPagedAsync(
                filter,
                cancellationToken),
            Statuses =
                _lookupService.GetPenaltyStatuses(),
            Vehicles =
                await _vehicleService.GetLookupAsync(
                    cancellationToken),
            IsApprovalInbox = isApprovalInbox
        };
    }

    private void EnsureCanModify(
        DTOs.Penalties.PenaltyDetailDto penalty)
    {
        var isOwnerOrAdmin =
            penalty.CreatedByUserId == _currentUser.UserId
            || _currentUser.Role == UserRole.Admin;

        if (!penalty.CanEdit)
        {
            throw new BusinessRuleException(
                $"'{penalty.StatusLabel}' durumundaki bir ceza " +
                "değiştirilemez. Yalnızca 'Yeni' ve " +
                "'Reddedildi' durumundaki kayıtlar düzenlenebilir.");
        }

        if (!isOwnerOrAdmin)
        {
            throw new ForbiddenActionException(
                "Cezayı yalnızca kaydı oluşturan kullanıcı " +
                "veya admin düzenleyebilir.");
        }
    }

    private PenaltyDetailViewModel BuildDetailModel(
        DTOs.Penalties.PenaltyDetailDto penalty)
    {
        var status = (PenaltyStatus)penalty.Status;
        var role = _currentUser.Role;

        var isOwnerOrAdmin =
            penalty.CreatedByUserId == _currentUser.UserId
            || role == UserRole.Admin;

        return new PenaltyDetailViewModel
        {
            Penalty = penalty,
            CanApprove =
                _workflow.CanUserAct(status, role),
            CanSubmit =
                _workflow.IsEditable(status)
                && isOwnerOrAdmin,
            CanModify =
                _workflow.IsEditable(status)
                && isOwnerOrAdmin
        };
    }

    private async Task LoadFormListsAsync(
        CancellationToken cancellationToken)
    {
        ViewBag.Vehicles =
            await _vehicleService.GetLookupAsync(
                cancellationToken);

        ViewBag.PenaltyTypes =
            _lookupService.GetPenaltyTypes();
    }
}