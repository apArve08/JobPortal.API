namespace JobPortal.API.DTOs.Auth;

/// <summary>
/// Returned by both /register and /login on success.
/// The frontend stores this token and sends it as:
///   Authorization: Bearer {Token}
/// on every protected request.
/// </summary>
public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public UserDto User { get; set; } = null!;
    public DateTime ExpiresAt { get; set; }
}
