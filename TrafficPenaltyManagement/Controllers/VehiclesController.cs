using Microsoft.AspNetCore.Mvc;
using TrafficPenaltyManagement.BLL.Exceptions;
using TrafficPenaltyManagement.DTOs.Vehicles;
using TrafficPenaltyManagement.Models.Enums;
using TrafficPenaltyManagement.Models.ViewModels;
using TrafficPenaltyManagement.Services.Abstract;

namespace TrafficPenaltyManagement.Controllers;

public class VehiclesController : Controller
{
    private readonly IVehicleService _vehicleService;
    private readonly ILookupService _lookupService;

    public VehiclesController(
        IVehicleService vehicleService,
        ILookupService lookupService)
    {
        _vehicleService = vehicleService;
        _lookupService = lookupService;
    }

    public async Task<IActionResult> Index(
        [FromQuery] VehicleFilterDto filter,
        CancellationToken cancellationToken)
    {
        var model = new VehicleListViewModel
        {
            Filter = filter,
            Result = await _vehicleService.GetPagedAsync(
                filter, cancellationToken),
            VehicleTypes = _lookupService.GetVehicleTypes()
        };

        return View(model);
    }

    [HttpGet]
    public IActionResult Create()
    {
        LoadVehicleTypes();
        return View(new VehicleCreateDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        VehicleCreateDto form,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            LoadVehicleTypes();
            return View(form);
        }

        try
        {
            var created = await _vehicleService.CreateAsync(
                form, cancellationToken);

            TempData["SuccessMessage"] =
                $"{created.PlateNumber} plakalı araç eklendi.";

            return RedirectToAction(nameof(Index));
        }
        catch (AppException exception)
        {
            // Formu doldurulmus halde geri gostermek icin istisna burada yakalanir.
            ModelState.AddModelError(
                string.Empty, exception.Message);

            LoadVehicleTypes();
            return View(form);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(
        int id,
        CancellationToken cancellationToken)
    {
        var vehicle = await _vehicleService.GetByIdAsync(
            id, cancellationToken);

        var form = new VehicleUpdateDto
        {
            PlateNumber = vehicle.PlateNumber,
            VehicleType = (VehicleType)vehicle.VehicleType,
            Brand = vehicle.Brand,
            Model = vehicle.Model,
            ModelYear = vehicle.ModelYear,
            IsActive = vehicle.IsActive
        };

        ViewBag.VehicleId = id;
        LoadVehicleTypes();

        return View(form);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        VehicleUpdateDto form,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.VehicleId = id;
            LoadVehicleTypes();
            return View(form);
        }

        try
        {
            var updated = await _vehicleService.UpdateAsync(
                id, form, cancellationToken);

            TempData["SuccessMessage"] =
                $"{updated.PlateNumber} plakalı araç güncellendi.";

            return RedirectToAction(nameof(Index));
        }
        catch (AppException exception)
        {
            ModelState.AddModelError(
                string.Empty, exception.Message);

            ViewBag.VehicleId = id;
            LoadVehicleTypes();
            return View(form);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            await _vehicleService.DeleteAsync(
                id, cancellationToken);

            TempData["SuccessMessage"] = "Araç silindi.";
        }
        catch (AppException exception)
        {
            TempData["ErrorMessage"] = exception.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private void LoadVehicleTypes()
    {
        ViewBag.VehicleTypes =
            _lookupService.GetVehicleTypes();
    }
}