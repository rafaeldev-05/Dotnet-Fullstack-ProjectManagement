using System.Text;
using ActionFlow.Application;
using ActionFlow.Api;
using ActionFlow.Infrastructure;
using FluentValidation;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Serilog;

Log.Logger=new LoggerConfiguration().WriteTo.Console().CreateLogger();
var builder=WebApplication.CreateBuilder(args); builder.Host.UseSerilog();
var connection=builder.Configuration.GetConnectionString("Default") ?? throw new InvalidOperationException("ConnectionStrings:Default is required.");
builder.Services.AddInfrastructure(connection);
builder.Services.AddValidatorsFromAssemblyContaining<CreateProjectValidator>();
builder.Services.AddControllers(); builder.Services.AddProblemDetails(); builder.Services.AddHealthChecks();
builder.Services.AddSignalR(); builder.Services.AddEndpointsApiExplorer(); builder.Services.AddSwaggerGen(o=>{o.SwaggerDoc("v1",new OpenApiInfo{Title="ActionFlow API",Version="v1"});o.AddSecurityDefinition("Bearer",new OpenApiSecurityScheme{Type=SecuritySchemeType.Http,Scheme="bearer",BearerFormat="JWT"});});
var key=builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key is required.");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o=>{o.TokenValidationParameters=new(){ValidateIssuer=true,ValidateAudience=true,ValidateLifetime=true,ValidateIssuerSigningKey=true,ValidIssuer="ActionFlow",ValidAudience="ActionFlow.Web",IssuerSigningKey=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))};o.Events=new(){OnMessageReceived=c=>{var token=c.Request.Query["access_token"];if(!string.IsNullOrEmpty(token)&&c.HttpContext.Request.Path.StartsWithSegments("/hubs"))c.Token=token;return Task.CompletedTask;}};});
builder.Services.AddScoped<Microsoft.AspNetCore.Authorization.IAuthorizationHandler,PermissionHandler>();
builder.Services.AddAuthorization(options=>{foreach(var permission in Permissions.All)options.AddPolicy(permission,p=>p.AddRequirements(new PermissionRequirement(permission)));}); builder.Services.AddCors(o=>o.AddDefaultPolicy(p=>p.WithOrigins(builder.Configuration["Cors:Origin"]??"http://localhost:5173").AllowAnyHeader().AllowAnyMethod().AllowCredentials()));
builder.Services.AddRateLimiter(o=>o.AddFixedWindowLimiter("api",x=>{x.PermitLimit=100;x.Window=TimeSpan.FromMinutes(1);}));
builder.Services.AddHangfire(x=>x.UsePostgreSqlStorage(o=>o.UseNpgsqlConnection(connection))); builder.Services.AddHangfireServer();
var app=builder.Build();
app.UseExceptionHandler(); app.Use(async (context, next) => {
    try {
        await next();
    } catch (ApplicationConflictException ex) {
        context.Response.StatusCode=StatusCodes.Status409Conflict;
        await Results.Problem(statusCode:409,title:"Conflict",detail:ex.Message,extensions:new Dictionary<string,object?>{{"code",ex.Code}}).ExecuteAsync(context);
    } catch (Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException) {
        context.Response.StatusCode=StatusCodes.Status409Conflict;
        await Results.Problem(
            statusCode:StatusCodes.Status409Conflict,
            title:"Concurrency conflict",
            detail:"The resource was modified by another request. Reload it and retry.",
            extensions:new Dictionary<string,object?>{{"code","CONCURRENCY_CONFLICT"}})
            .ExecuteAsync(context);
    } catch (ApplicationValidationException ex) {
        await Results.Problem(statusCode:400,title:"Validation failed",detail:ex.Message,extensions:new Dictionary<string,object?>{{"code",ex.Code}}).ExecuteAsync(context);
    } catch (KeyNotFoundException) {
        await Results.Problem(statusCode:404,title:"Resource not found",extensions:new Dictionary<string,object?>{{"code","RESOURCE_NOT_FOUND"}}).ExecuteAsync(context);
    }
}); app.UseSerilogRequestLogging(); app.UseCors(); app.UseRateLimiter(); app.UseAuthentication();
app.Use(async (context, next) => {
    if (context.User.Identity?.IsAuthenticated == true) {
        var userValue=context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var organizationValue=context.User.FindFirst("org")?.Value;
        if (!Guid.TryParse(userValue,out var userId) || !Guid.TryParse(organizationValue,out var organizationId)
            || !await context.RequestServices.GetRequiredService<IOrganizationAccessValidator>()
                .HasActiveMembershipAsync(userId,organizationId,context.RequestAborted)) {
            context.Response.StatusCode=StatusCodes.Status403Forbidden;
            return;
        }
    }
    await next();
});
app.UseAuthorization();
app.Use(async(ctx,next)=>{ctx.Response.Headers["X-Content-Type-Options"]="nosniff";ctx.Response.Headers["X-Frame-Options"]="DENY";await next();});
app.UseSwagger(); app.UseSwaggerUI(); app.MapControllers().RequireRateLimiting("api"); app.MapHealthChecks("/health");
app.MapHub<UpdatesHub>("/hubs/updates"); app.MapHangfireDashboard("/hangfire",new DashboardOptions{Authorization=[new LocalDashboardAuthorization()]});
using(var scope=app.Services.CreateScope()){var db=scope.ServiceProvider.GetRequiredService<ActionFlowDbContext>();var users=scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<AppUser>>();var seedPassword=builder.Configuration["Seed:AdminPassword"]??throw new InvalidOperationException("Seed:AdminPassword is required.");await Seed.InitializeAsync(db,users,seedPassword);}
app.Run();
public partial class Program { }
