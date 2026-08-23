using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using TrafficPenaltyManagement.BLL.Exceptions;

namespace TrafficPenaltyManagement.Filters;

/// <summary>
/// Uygulamada oluşan iş kuralı ve yetki hatalarını yakalayarak
/// kullanıcıya anlaşılır bir mesaj gösterilmesini sağlar.
/// </summary>
public class AppExceptionFilter : IActionFilter
{
    public const string ErrorKey = "ErrorMessage";

    private readonly ILogger<AppExceptionFilter> _logger;

    public AppExceptionFilter(
        ILogger<AppExceptionFilter> logger)
    {
        _logger = logger;
    }

    public void OnActionExecuting(
        ActionExecutingContext context)
    {
    }

    public void OnActionExecuted(
        ActionExecutedContext context)
    {
        if (context.Exception is not AppException exception ||
            context.ExceptionHandled)
        {
            return;
        }

        _logger.LogWarning(
            exception,
            "Uygulama hatası: {Message}",
            exception.Message);

        if (context.Controller is Controller controller)
        {
            controller.TempData[ErrorKey] = exception.Message;
        }

        context.ExceptionHandled = true;
        context.Result = CreateRedirectResult(context);
    }

    /// <summary>
    /// Kullanıcıyı geldiği sayfaya; bu bilgi bulunamazsa
    /// ilgili controller'ın liste sayfasına yönlendirir.
    /// </summary>
    private static IActionResult CreateRedirectResult(
        ActionExecutedContext context)
    {
        var referer =
            context.HttpContext.Request.Headers.Referer.ToString();

        if (!string.IsNullOrWhiteSpace(referer) &&
            Uri.IsWellFormedUriString(
                referer,
                UriKind.Absolute))
        {
            return new RedirectResult(referer);
        }

        var controllerName =
            context.RouteData.Values["controller"]?.ToString()
            ?? "Home";

        return new RedirectToActionResult(
            "Index",
            controllerName,
            null);
    }
}