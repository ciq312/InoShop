using Infrastructure;
using Microsoft.EntityFrameworkCore;
using Presentation;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddSimpleConsole(c => c.SingleLine = true);

string? postgresConnectionString = builder.Configuration.GetConnectionString(ConnectionStrings.DefaultConnection);

builder.Services.AddDbContext<UserDbConext>((options) =>
{
    options
        .UseNpgsql(postgresConnectionString, b => b.MigrationsAssembly(typeof(InfrastructureAssemblyMarker).Assembly))
        .UseSnakeCaseNamingConvention();
});

var app = builder.Build();

if (string.IsNullOrEmpty(postgresConnectionString))
{
    throw new NullReferenceException($"Connection string '{ConnectionStrings.DefaultConnection}' not found.");
}
app.MapGet("/", () => "Hello World!");

app.Run();

