using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrafficPenaltyManagement.DTOs.Penalties;
using TrafficPenaltyManagement.Models;
using TrafficPenaltyManagement.Models.ViewModels;
using TrafficPenaltyManagement.Services.Abstract;

namespace TrafficPenaltyManagement.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly IPenaltyService _penaltyService;

    private readonly ICurrentUserService _currentUserService;

    public HomeController(
        IPenaltyService penaltyService,
        ICurrentUserService currentUserService)
    {
        _penaltyService = penaltyService;
        _currentUserService = currentUserService;
    }

    public async Task<IActionResult> Index(
        CancellationToken cancellationToken)
    {
        var recentPenalties =
            await _penaltyService.GetPagedAsync(
                new PenaltyFilterDto
                {
                    Page = 1,
                    PageSize = 5
                },
                cancellationToken);

        var pendingPenalties =
            await _penaltyService.GetPagedAsync(
                new PenaltyFilterDto
                {
                    Page = 1,
                    PageSize = 1,
                    PendingForUserId =
                        _currentUserService.UserId
                },
                cancellationToken);

        var model = new DashboardViewModel
        {
            Stats =
                await _penaltyService.GetStatsAsync(
                    cancellationToken),

            RecentPenalties =
                recentPenalties.Items.ToList(),

            PendingForCurrentUser =
                pendingPenalties.TotalCount
        };

        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [AllowAnonymous]
    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public IActionResult Error()
    {
        return View(
            new ErrorViewModel
            {
                RequestId =
                    Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
    }
}