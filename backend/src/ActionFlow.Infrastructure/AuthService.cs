using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ActionFlow.Application;
using ActionFlow.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace ActionFlow.Infrastructure;

public sealed class AuthService(
    UserManager<AppUser> users,
    SignInManager<AppUser> signIn,
    ActionFlowDbContext db,
    IConfiguration config) : IAuthService
{
    public async Task<AuthResult<TokenResponse>> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        var user = await users.FindByEmailAsync(request.Email);
        if (user is null || !(await signIn.CheckPasswordSignInAsync(user, request.Password, true)).Succeeded)
            return new(null, AuthFailure.InvalidCredentials);

        var memberships = db.OrganizationMembers.IgnoreQueryFilters()
            .Where(x => x.UserId == user.Id && x.DeletedAt == null && x.IsActive)
            .Where(x => db.Organizations.Any(o => o.Id == x.OrganizationId && o.IsActive));
        var organizationId = request.OrganizationId.HasValue
            ? await memberships.Where(x => x.OrganizationId == request.OrganizationId)
                .Select(x => (Guid?)x.OrganizationId).SingleOrDefaultAsync(ct)
            : await memberships.Select(x => (Guid?)x.OrganizationId).FirstOrDefaultAsync(ct);
        return organizationId is null
            ? new(null, AuthFailure.Forbidden)
            : new(await IssueTokensAsync(user, organizationId.Value, ct));
    }

    public async Task<AuthResult<TokenResponse>> RefreshAsync(RefreshRequest request, CancellationToken ct)
    {
        var hash = Hash(request.RefreshToken);
        var oldToken = await db.RefreshTokens.FirstOrDefaultAsync(x => x.TokenHash == hash, ct);
        if (oldToken is null || oldToken.ExpiresAt <= DateTime.UtcNow)
            return new(null, AuthFailure.InvalidToken);
        if (oldToken.RevokedAt is not null) {
            if (oldToken.ReplacedById.HasValue)
                await RevokeAllAsync(oldToken.UserId, ct);
            return new(null, AuthFailure.InvalidToken);
        }

        oldToken.RevokedAt = DateTime.UtcNow;
        var user = await users.FindByIdAsync(oldToken.UserId.ToString());
        var organizationId = await db.OrganizationMembers.IgnoreQueryFilters()
            .Where(x => x.UserId == oldToken.UserId && x.DeletedAt == null && x.IsActive)
            .Select(x => (Guid?)x.OrganizationId).FirstOrDefaultAsync(ct);
        if (user is null || organizationId is null)
            return new(null, AuthFailure.InvalidToken);

        var replacement = await IssueTokensAsync(user, organizationId.Value, ct, saveChanges: false);
        var replacementHash = Hash(replacement.RefreshToken);
        var replacementEntity = db.RefreshTokens.Local.Single(x => x.TokenHash == replacementHash);
        oldToken.ReplacedById = replacementEntity.Id;
        await db.SaveChangesAsync(ct);
        return new(replacement);
    }

    public async Task<AuthResult<TokenResponse>> SwitchOrganizationAsync(
        Guid userId, Guid organizationId, CancellationToken ct)
    {
        var user = await users.FindByIdAsync(userId.ToString());
        var allowed = await db.OrganizationMembers.IgnoreQueryFilters()
            .AnyAsync(x => x.UserId == userId && x.OrganizationId == organizationId
                && x.DeletedAt == null && x.IsActive, ct)
            && await db.Organizations.AnyAsync(x => x.Id == organizationId && x.IsActive, ct);
        return user is null || !allowed
            ? new(null, AuthFailure.Forbidden)
            : new(await IssueTokensAsync(user, organizationId, ct));
    }

    public async Task<CurrentUserDto?> GetCurrentAsync(Guid userId, CancellationToken ct)
    {
        var user = await users.FindByIdAsync(userId.ToString());
        if (user is null)
            return null;
        var organizations = await db.OrganizationMembers.IgnoreQueryFilters()
            .Where(x => x.UserId == userId && x.DeletedAt == null)
            .Join(db.Organizations, x => x.OrganizationId, x => x.Id,
                (member, organization) => new OrganizationSummaryDto(organization.Id, organization.Name, member.Role))
            .ToListAsync(ct);
        return new(user.Id, user.Email, user.DisplayName, organizations);
    }

    public async Task<RegistrationResponse> RegisterAsync(LoginRequest request, CancellationToken ct)
    {
        var user = new AppUser {
            Id = Guid.NewGuid(),
            Email = request.Email,
            UserName = request.Email,
            DisplayName = request.Email.Split('@')[0]
        };
        var result = await users.CreateAsync(user, request.Password);
        return result.Succeeded
            ? new(user.Id, [])
            : new(null, result.Errors.Select(x => x.Description).ToArray());
    }

    public async Task RevokeAllAsync(Guid userId, CancellationToken ct)
    {
        var tokens = await db.RefreshTokens
            .Where(x => x.UserId == userId && x.RevokedAt == null).ToListAsync(ct);
        tokens.ForEach(x => x.RevokedAt = DateTime.UtcNow);
        await db.SaveChangesAsync(ct);
    }

    private async Task<TokenResponse> IssueTokensAsync(
        AppUser user, Guid organizationId, CancellationToken ct, bool saveChanges = true)
    {
        var key = config["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key is required.");
        var claims = new[] {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email!),
            new Claim("org", organizationId.ToString())
        };
        var jwt = new JwtSecurityToken("ActionFlow", "ActionFlow.Web", claims,
            expires: DateTime.UtcNow.AddMinutes(15),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), SecurityAlgorithms.HmacSha256));
        var raw = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        db.RefreshTokens.Add(new RefreshToken {
            UserId = user.Id,
            TokenHash = Hash(raw),
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        });
        if (saveChanges)
            await db.SaveChangesAsync(ct);
        return new(new JwtSecurityTokenHandler().WriteToken(jwt), raw, 900);
    }

    private static string Hash(string value) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
}

public sealed class OrganizationAccessValidator(ActionFlowDbContext db) : IOrganizationAccessValidator
{
    public async Task<bool> HasActiveMembershipAsync(
        Guid userId, Guid organizationId, CancellationToken ct) =>
        await db.OrganizationMembers.IgnoreQueryFilters().AnyAsync(
            x => x.UserId == userId && x.OrganizationId == organizationId
                && x.DeletedAt == null && x.IsActive, ct)
        && await db.Organizations.AnyAsync(x => x.Id == organizationId && x.IsActive, ct);
}
