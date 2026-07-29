using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ActionFlow.Domain;
using ActionFlow.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace ActionFlow.Api.Controllers;

[ApiController, Route("api/v1/auth")]
public sealed class AuthController(
    UserManager<AppUser> users,
    SignInManager<AppUser> signIn,
    ActionFlowDbContext db,
    IConfiguration config) : ControllerBase
{
    public record LoginRequest(string Email, string Password, Guid? OrganizationId);
    public record RefreshRequest(string RefreshToken);

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var user = await users.FindByEmailAsync(request.Email);
        if (user is null || !(await signIn.CheckPasswordSignInAsync(user, request.Password, true)).Succeeded)
            return Unauthorized(new ProblemDetails { Title = "Invalid credentials" });

        var memberships = db.OrganizationMembers
            .IgnoreQueryFilters()
            .Where(x => x.UserId == user.Id && x.DeletedAt == null);
        var organizationId = request.OrganizationId.HasValue
            ? await memberships
                .Where(x => x.OrganizationId == request.OrganizationId.Value)
                .Select(x => (Guid?)x.OrganizationId)
                .SingleOrDefaultAsync()
            : await memberships.Select(x => (Guid?)x.OrganizationId).FirstOrDefaultAsync();

        if (organizationId is null)
            return Forbid();

        return Ok(await IssueTokens(user, organizationId.Value));
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(RefreshRequest request)
    {
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(request.RefreshToken)));
        var oldToken = await db.RefreshTokens.FirstOrDefaultAsync(
            x => x.TokenHash == hash && x.RevokedAt == null && x.ExpiresAt > DateTime.UtcNow);
        if (oldToken is null)
            return Unauthorized();

        oldToken.RevokedAt = DateTime.UtcNow;
        var user = await users.FindByIdAsync(oldToken.UserId.ToString());
        var organizationId = await db.OrganizationMembers
            .IgnoreQueryFilters()
            .Where(x => x.UserId == oldToken.UserId && x.DeletedAt == null)
            .Select(x => (Guid?)x.OrganizationId)
            .FirstOrDefaultAsync();
        if (user is null || organizationId is null)
            return Unauthorized();

        return Ok(await IssueTokens(user, organizationId.Value));
    }

    [Authorize, HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var id = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await users.FindByIdAsync(id.ToString());
        var organizations = await db.OrganizationMembers
            .Where(x => x.UserId == id)
            .Join(db.Organizations, x => x.OrganizationId, x => x.Id, (member, organization) =>
                new { organization.Id, organization.Name, member.Role })
            .ToListAsync();
        return Ok(new { user!.Id, user.Email, user.DisplayName, organizations });
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(LoginRequest request)
    {
        var user = new AppUser
        {
            Id = Guid.NewGuid(),
            Email = request.Email,
            UserName = request.Email,
            DisplayName = request.Email.Split('@')[0]
        };
        var result = await users.CreateAsync(user, request.Password);
        return result.Succeeded ? Created("", new { user.Id }) : BadRequest(result.Errors);
    }

    [Authorize, HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var id = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var tokens = await db.RefreshTokens
            .Where(x => x.UserId == id && x.RevokedAt == null)
            .ToListAsync();
        tokens.ForEach(x => x.RevokedAt = DateTime.UtcNow);
        await db.SaveChangesAsync();
        return NoContent();
    }

    private async Task<object> IssueTokens(AppUser user, Guid organizationId)
    {
        var key = config["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key is required.");
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email!),
            new Claim("org", organizationId.ToString())
        };
        var jwt = new JwtSecurityToken(
            "ActionFlow",
            "ActionFlow.Web",
            claims,
            expires: DateTime.UtcNow.AddMinutes(15),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                SecurityAlgorithms.HmacSha256));
        var raw = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        db.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(raw))),
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        });
        await db.SaveChangesAsync();
        return new
        {
            accessToken = new JwtSecurityTokenHandler().WriteToken(jwt),
            refreshToken = raw,
            expiresIn = 900
        };
    }
}
