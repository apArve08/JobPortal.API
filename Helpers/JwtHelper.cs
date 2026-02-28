using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using JobPortal.API.Models;
using Microsoft.IdentityModel.Tokens;

namespace JobPortal.API.Helpers;

/// <summary>
/// Centralises all JWT token logic in one place.
/// Services call GenerateToken(user) and get back a signed JWT string.
///
/// Why isolate this in a Helper rather than putting it in AuthService?
///   • Other services might need to generate tokens (e.g., email verification, password reset)
///   • Easier to unit-test independently
///   • Keeps AuthService focused on business logic, not cryptography
/// </summary>
public class JwtHelper
{
    private readonly IConfiguration _configuration;

    public JwtHelper(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateToken(User user)
    {
        var settings = _configuration.GetSection("JwtSettings");
        var secretKey = settings["SecretKey"]
            ?? throw new InvalidOperationException("JwtSettings:SecretKey is not configured.");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // Claims are embedded in the token payload — the API reads them from
        // HttpContext.User without a database round-trip on every request.
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.Name, user.FullName),
            // Role claim is what [Authorize(Roles="Employer")] checks
            new Claim(ClaimTypes.Role, user.Role.ToString()),
            // Unique token ID — useful for token revocation lists (Redis, Step 7 future)
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var expiryMinutes = int.Parse(settings["ExpiryMinutes"] ?? "60");

        var token = new JwtSecurityToken(
            issuer: settings["Issuer"],
            audience: settings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
