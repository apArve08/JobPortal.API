using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers;

/// <summary>
/// Simple liveness check.  Hit GET /api/health to confirm the API is running.
/// Useful in CI/CD pipelines and Docker health checks.
/// No authentication required.
/// </summary>
public class HealthController : BaseApiController
{
    [HttpGet]
    public IActionResult Get()
        => Success(new { status = "Healthy", timestamp = DateTime.UtcNow }, "API is running.");
}
