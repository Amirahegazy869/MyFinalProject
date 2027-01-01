using System.Diagnostics;

namespace MyFinalProject.Middleware
{
    public class TimingAndErrorMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<TimingAndErrorMiddleware> _logger;

        public TimingAndErrorMiddleware(RequestDelegate next, ILogger<TimingAndErrorMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            // يضيف الوقت في Header الرد قبل ما يتبعت
            context.Response.OnStarting(() =>
            {
                context.Response.Headers["X-Elapsed-Ms"] = stopwatch.ElapsedMilliseconds.ToString();
                return Task.CompletedTask;
            });

            try
            {
                await _next(context);   // كمّل للـ Controller
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception on {Method} {Path}",
                    context.Request.Method, context.Request.Path);

                if (!context.Response.HasStarted)
                {
                    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                    await context.Response.WriteAsJsonAsync(new
                    {
                        error = "An unexpected error occurred.",
                        traceId = context.TraceIdentifier
                    });
                }
            }
            finally
            {
                stopwatch.Stop();
                _logger.LogInformation("{Method} {Path} -> {Status} in {Elapsed} ms",
                    context.Request.Method, context.Request.Path,
                    context.Response.StatusCode, stopwatch.ElapsedMilliseconds);
            }
        }
    }
}
