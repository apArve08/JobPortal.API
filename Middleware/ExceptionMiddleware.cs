using System.Net;
using System.Text.Json;
using JobPortal.API.Helpers;

namespace JobPortal.API.Middleware;

/// <summary>
/// Catches any unhandled exception thrown anywhere in the pipeline and
/// returns a clean, consistent JSON error response instead of letting
/// ASP.NET Core return an HTML error page or expose a raw stack trace.
///
/// How it works:
///   Request → [this middleware] → next middleware → controller
///   If controller throws  ──────────────────────────► caught here
///   Returns ApiResponse with appropriate HTTP status code.
///
/// Without this, a bug in a service would leak:
///   500 Internal Server Error
///   System.NullReferenceException: Object reference not set...
///     at JobPortal.API.Services.JobService.CreateAsync(...)
///
/// With this, the client only sees:
///   { "success": false, "message": "An unexpected error occurred." }
/// </summary>
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionMiddleware(RequestDelegate next,
        ILogger<ExceptionMiddleware> logger,
        IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, message) = exception switch
        {
            // ── Domain exceptions you can throw from services ──────────────
            KeyNotFoundException => (HttpStatusCode.NotFound, exception.Message),
            UnauthorizedAccessException => (HttpStatusCode.Unauthorized, exception.Message),
            ArgumentException => (HttpStatusCode.BadRequest, exception.Message),
            InvalidOperationException => (HttpStatusCode.Conflict, exception.Message),
            // ── Catch-all ─────────────────────────────────────────────────
            _ => (HttpStatusCode.InternalServerError, "An unexpected error occurred.")
        };

        context.Response.StatusCode = (int)statusCode;

        var response = ApiResponse.FailureResult(
            message,
            // Only expose the full stack trace in Development — never in Production
            errors: _env.IsDevelopment() ? new[] { exception.ToString() } : null
        );

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}
