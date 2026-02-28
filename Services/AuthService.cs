using AutoMapper;
using JobPortal.API.DTOs.Auth;
using JobPortal.API.Helpers;
using JobPortal.API.Models;
using JobPortal.API.Repositories.Interfaces;
using JobPortal.API.Services.Interfaces;

namespace JobPortal.API.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly JwtHelper _jwtHelper;
    private readonly IConfiguration _config;

    public AuthService(IUnitOfWork uow, IMapper mapper, JwtHelper jwtHelper, IConfiguration config)
    {
        _uow = uow;
        _mapper = mapper;
        _jwtHelper = jwtHelper;
        _config = config;
    }

    // ── Register ──────────────────────────────────────────────────────────
    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
    {
        // 1. Check for duplicate email
        var emailTaken = await _uow.Users.ExistsAsync(u => u.Email == request.Email.ToLower());
        if (emailTaken)
            throw new InvalidOperationException("An account with this email already exists.");

        // 2. Map DTO → Entity, then set the fields AutoMapper cannot set
        var user = _mapper.Map<User>(request);
        user.Email = request.Email.ToLower().Trim(); // Normalize email to lowercase

        // BCrypt.HashPassword automatically generates a per-password salt
        // and embeds it in the hash string.  workFactor=12 means 2^12 = 4096 rounds —
        // slow enough to deter brute-force, fast enough for normal usage.
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password, workFactor: 12);

        // 3. Persist
        await _uow.Users.AddAsync(user);
        await _uow.SaveAsync();

        // 4. Generate and return token
        return BuildAuthResponse(user);
    }

    // ── Login ─────────────────────────────────────────────────────────────
    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
    {
        // 1. Look up user by email (normalized)
        var user = await _uow.Users.FirstOrDefaultAsync(
            u => u.Email == request.Email.ToLower() && u.IsActive);

        // 2. Verify password — use a constant-time compare to prevent timing attacks.
        //    We intentionally use the SAME error message whether the email doesn't
        //    exist OR the password is wrong.  Separate messages let attackers enumerate
        //    valid email addresses ("email not found" vs "wrong password").
        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid email or password.");

        // 3. Generate and return token
        return BuildAuthResponse(user);
    }

    // ── Get Profile ───────────────────────────────────────────────────────
    public async Task<UserDto> GetProfileAsync(int userId)
    {
        var user = await _uow.Users.GetByIdAsync(userId)
            ?? throw new KeyNotFoundException("User not found.");

        return _mapper.Map<UserDto>(user);
    }

    // ── Private helpers ───────────────────────────────────────────────────
    private AuthResponseDto BuildAuthResponse(User user)
    {
        var expiryMinutes = int.Parse(_config["JwtSettings:ExpiryMinutes"] ?? "60");

        return new AuthResponseDto
        {
            Token = _jwtHelper.GenerateToken(user),
            User = _mapper.Map<UserDto>(user),
            ExpiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes)
        };
    }
}
