using System.Security.Claims;

namespace JobPortal.API.Helpers;

/// <summary>
/// Extension methods on ClaimsPrincipal so controllers can call:
///   var userId = User.GetUserId();
/// instead of repeating the claim-parsing boilerplate everywhere.
/// </summary>
public static class ClaimsPrincipalExtensions
{
    public static int GetUserId(this ClaimsPrincipal principal)
    {
        var value = principal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? principal.FindFirstValue("sub");

        if (value == null || !int.TryParse(value, out var id))
            throw new UnauthorizedAccessException("User ID claim is missing or invalid.");

        return id;
    }

    public static string GetUserEmail(this ClaimsPrincipal principal)
        => principal.FindFirstValue(ClaimTypes.Email)
           ?? throw new UnauthorizedAccessException("Email claim is missing.");

    public static string GetUserRole(this ClaimsPrincipal principal)
        => principal.FindFirstValue(ClaimTypes.Role)
           ?? throw new UnauthorizedAccessException("Role claim is missing.");
}
