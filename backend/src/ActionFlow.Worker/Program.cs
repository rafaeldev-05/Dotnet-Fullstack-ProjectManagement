using ActionFlow.Infrastructure;
using Hangfire;
using Hangfire.PostgreSql;

var builder = Host.CreateApplicationBuilder(args);
var connection = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("ConnectionStrings:Default is required.");
builder.Services.AddInfrastructure(connection);
builder.Services.AddHangfire(configuration =>
    configuration.UsePostgreSqlStorage(options => options.UseNpgsqlConnection(connection)));
builder.Services.AddHangfireServer();

var host = builder.Build();
host.Run();
