using System.Net;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Conservacion_frontend.Services;

public sealed class ApiErrorFilter(IConservationService service, ILogger<ApiErrorFilter> logger) : IAsyncExceptionFilter
{
    public async Task OnExceptionAsync(ExceptionContext context)
    {
        if (context.Exception is not HttpRequestException error)
            return;

        var status = error.StatusCode;
        if (status == HttpStatusCode.Unauthorized)
        {
            service.Logout();
            await context.HttpContext.SignOutAsync();
            context.Result = new RedirectToActionResult("Login", "Account", new { expirada = true });
        }
        else if (status == HttpStatusCode.Forbidden)
        {
            context.Result = new RedirectToActionResult("AccessDenied", "Account", null);
        }
        else
        {
            logger.LogWarning(error, "Falló una solicitud a la API de conservación.");
            var controller = context.RouteData.Values["controller"]?.ToString();
            if (controller == "Account")
            {
                context.Result = new RedirectToActionResult("Login", "Account", new { apiNoDisponible = true });
            }
            else
            {
                context.Result = new ViewResult
                {
                    ViewName = "~/Views/Shared/Error.cshtml",
                    StatusCode = StatusCodes.Status503ServiceUnavailable
                };
            }
        }

        context.ExceptionHandled = true;
    }
}
