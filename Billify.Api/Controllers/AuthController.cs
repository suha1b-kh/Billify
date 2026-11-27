using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Billify.Application.Common.Exceptions;
using Billify.Application.Common.Interfaces;
using Billify.Application.Common.Models;
using Billify.Domain.Entities;
using Billify.Domain.Errors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Billify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IApplicationDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly List<TenantConfig> _tenants;

    public AuthController(IApplicationDbContext context, IConfiguration configuration, IOptions<TenantsSettings> tenantsSettings)
    {
        _context = context;
        _configuration = configuration;
        _tenants = tenantsSettings.Value.Tenants;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
    {
        var existing = await _context.Users
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.Email == request.Email, cancellationToken);

        if (existing != null)
            throw new ConflictException(UserErrors.EmailAlreadyExists(request.Email));

        // Use provided TenantId or default to first active tenant from config
        var tenantId = request.TenantId
            ?? _tenants.FirstOrDefault(t => t.IsActive)?.Id
            ?? throw new BusinessException(new AppError("TENANT_NOT_CONFIGURED", "No active tenant configured.", "لا يوجد مستأجر نشط مُهيأ."));

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
        var user = Billify.Domain.Entities.User.Create(tenantId, request.Email, passwordHash, request.FullName, request.Role ?? "Member");
        await _context.Users.AddAsync(user, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return Ok(ApiResponse<object>.Created(new { user.Id, user.Email, TenantId = tenantId }));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.Email == request.Email, cancellationToken);

        // Same error for "no such user" and "wrong password" so the response
        // cannot be used to enumerate which email addresses are registered.
        if (user == null || !await VerifyPasswordAsync(user, request.Password, cancellationToken))
            throw new BusinessException(UserErrors.InvalidCredentials, 401);

        var token = GenerateJwt(user);
        return Ok(ApiResponse<object>.Success(new { token, user.Id, user.Email, user.TenantId, user.Role }));
    }

    /// <summary>
    /// Verifies a submitted password against the stored hash.
    ///
    /// Accounts created before password hashing was introduced hold the
    /// password verbatim in PasswordHash. Those are verified by comparison and
    /// then transparently upgraded to a BCrypt hash, so existing users are not
    /// locked out. Once every account has been migrated this fallback, and the
    /// LooksLikeBCryptHash check, can be deleted.
    /// </summary>
    private async Task<bool> VerifyPasswordAsync(
        Billify.Domain.Entities.User user,
        string submittedPassword,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(submittedPassword) || string.IsNullOrEmpty(user.PasswordHash))
            return false;

        if (LooksLikeBCryptHash(user.PasswordHash))
            return BCrypt.Net.BCrypt.Verify(submittedPassword, user.PasswordHash);

        // Legacy plaintext credential. Fixed-time comparison so the check does
        // not leak how many leading characters matched.
        var stored = Encoding.UTF8.GetBytes(user.PasswordHash);
        var submitted = Encoding.UTF8.GetBytes(submittedPassword);
        if (!CryptographicOperations.FixedTimeEquals(stored, submitted))
            return false;

        user.SetPasswordHash(BCrypt.Net.BCrypt.HashPassword(submittedPassword));
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static bool LooksLikeBCryptHash(string value) =>
        value.StartsWith("$2a$", StringComparison.Ordinal) ||
        value.StartsWith("$2b$", StringComparison.Ordinal) ||
        value.StartsWith("$2y$", StringComparison.Ordinal);

    private string GenerateJwt(Billify.Domain.Entities.User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim("tenant_id", user.TenantId.ToString()),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

public record RegisterRequest(string Email, string Password, string FullName, string? Role, long? TenantId);
public record LoginRequest(string Email, string Password);
