using System.Security.Claims;
using ActionFlow.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ActionFlow.Api.Controllers;

[ApiController, Route("api/v1/auth")]
public sealed class AuthController(IAuthService auth) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken ct) =>
        MapAuth(await auth.LoginAsync(request, ct));

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(RefreshRequest request, CancellationToken ct) =>
        MapAuth(await auth.RefreshAsync(request, ct));

    [Authorize, HttpGet("me")]
    public async Task<IActionResult> Me(CancellationToken ct)
    {
        var current = await auth.GetCurrentAsync(UserId(), ct);
        return current is null ? NotFound() : Ok(current);
    }

    [Authorize, HttpPost("switch-organization")]
    public async Task<IActionResult> SwitchOrganization(
        SwitchOrganizationRequest request, CancellationToken ct) =>
        MapAuth(await auth.SwitchOrganizationAsync(UserId(), request.OrganizationId, ct));

    [HttpPost("register")]
    public async Task<IActionResult> Register(LoginRequest request, CancellationToken ct)
    {
        var result = await auth.RegisterAsync(request, ct);
        return result.UserId.HasValue
            ? Created("", new { result.UserId })
            : BadRequest(new ValidationProblemDetails(
                new Dictionary<string, string[]> { ["registration"] = result.Errors.ToArray() }));
    }

    [Authorize, HttpPost("logout")]
    [Authorize, HttpPost("sessions/revoke-all")]
    public async Task<IActionResult> RevokeAll(CancellationToken ct)
    {
        await auth.RevokeAllAsync(UserId(), ct);
        return NoContent();
    }

    private Guid UserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private IActionResult MapAuth(AuthResult<TokenResponse> result) => result.Failure switch {
        AuthFailure.None => Ok(result.Value),
        AuthFailure.Forbidden => Forbid(),
        AuthFailure.InvalidCredentials or AuthFailure.InvalidToken => Unauthorized(
            new ProblemDetails { Title = "Authentication failed" }),
        _ => BadRequest()
    };
}
