using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MyFinalProject.Filters
{
    public class AuditFilter : IAsyncActionFilter
    {
        private readonly ILogger<AuditFilter> _logger;

        public AuditFilter(ILogger<AuditFilter> logger) => _logger = logger;

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var http = context.HttpContext;

            var user = http.User.Identity?.IsAuthenticated == true
                ? $"{http.User.FindFirstValue(ClaimTypes.Email)} ({http.User.FindFirstValue(ClaimTypes.Role)})"
                : "anonymous";

            var executed = await next();   // نفّذ الأكشن

            // سجّل عمليات التعديل بس
            if (http.Request.Method != HttpMethods.Get)
            {
                int? status = executed.Result switch
                {
                    ObjectResult o => o.StatusCode ?? 200,
                    StatusCodeResult s => s.StatusCode,
                    _ => null
                };

                _logger.LogInformation(
                    "AUDIT | {User} | {Method} {Path} | action {Action} | status {Status} | {Time:u}",
                    user, http.Request.Method, http.Request.Path,
                    context.ActionDescriptor.DisplayName, status, DateTime.UtcNow);
            }
        }
    }
}
