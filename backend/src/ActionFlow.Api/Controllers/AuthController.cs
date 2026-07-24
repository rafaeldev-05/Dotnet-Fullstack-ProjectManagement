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
[ApiController,Route("api/v1/auth")]
public sealed class AuthController(UserManager<AppUser> users,SignInManager<AppUser> signIn,ActionFlowDbContext db,IConfiguration config):ControllerBase {
    public record LoginRequest(string Email,string Password,Guid? OrganizationId);
    public record RefreshRequest(string RefreshToken);
    [HttpPost("login")] public async Task<IActionResult> Login(LoginRequest r){var user=await users.FindByEmailAsync(r.Email);if(user is null||!(await signIn.CheckPasswordSignInAsync(user,r.Password,true)).Succeeded)return Unauthorized(new ProblemDetails{Title="Credenciais inválidas"});var org=r.OrganizationId??await db.OrganizationMembers.Where(x=>x.UserId==user.Id).Select(x=>x.OrganizationId).FirstAsync();return Ok(await Tokens(user,org));}
    [HttpPost("refresh")] public async Task<IActionResult> Refresh(RefreshRequest r){var hash=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(r.RefreshToken)));var old=await db.Set<RefreshToken>().FirstOrDefaultAsync(x=>x.TokenHash==hash&&x.RevokedAt==null&&x.ExpiresAt>DateTime.UtcNow);if(old is null)return Unauthorized();old.RevokedAt=DateTime.UtcNow;var user=await users.FindByIdAsync(old.UserId.ToString());var org=await db.OrganizationMembers.Where(x=>x.UserId==old.UserId).Select(x=>x.OrganizationId).FirstAsync();return Ok(await Tokens(user!,org));}
    [Authorize,HttpGet("me")] public async Task<IActionResult> Me(){var id=Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);var user=await users.FindByIdAsync(id.ToString());var organizations=await db.OrganizationMembers.Where(x=>x.UserId==id).Join(db.Organizations,x=>x.OrganizationId,x=>x.Id,(m,o)=>new{o.Id,o.Name,m.Role}).ToListAsync();return Ok(new{user!.Id,user.Email,user.DisplayName,organizations});}
    [HttpPost("register")] public async Task<IActionResult> Register(LoginRequest r){var u=new AppUser{Id=Guid.NewGuid(),Email=r.Email,UserName=r.Email,DisplayName=r.Email.Split('@')[0]};var result=await users.CreateAsync(u,r.Password);return result.Succeeded?Created("",new{u.Id}):BadRequest(result.Errors);}
    [Authorize,HttpPost("logout")] public async Task<IActionResult> Logout(){var id=Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);var tokens=await db.Set<RefreshToken>().Where(x=>x.UserId==id&&x.RevokedAt==null).ToListAsync();tokens.ForEach(x=>x.RevokedAt=DateTime.UtcNow);await db.SaveChangesAsync();return NoContent();}
    private async Task<object> Tokens(AppUser user,Guid org){var key=config["Jwt:Key"]??"development-key-change-me-at-least-32-characters";var claims=new[]{new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),new Claim(ClaimTypes.Email,user.Email!),new Claim("org",org.ToString())};var jwt=new JwtSecurityToken("ActionFlow","ActionFlow.Web",claims,expires:DateTime.UtcNow.AddMinutes(15),signingCredentials:new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),SecurityAlgorithms.HmacSha256));var raw=Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));db.Add(new RefreshToken{UserId=user.Id,TokenHash=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(raw))),ExpiresAt=DateTime.UtcNow.AddDays(7)});await db.SaveChangesAsync();return new{accessToken=new JwtSecurityTokenHandler().WriteToken(jwt),refreshToken=raw,expiresIn=900};}
}
