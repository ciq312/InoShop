using Infrastructure;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddSimpleConsole(c => c.SingleLine = true);

string postgresConnectionString = builder.Configuration.GetConnectionString(ConnectionStrings.DefaultConnection)
    ?? throw new NullReferenceException($"Connection string '{ConnectionStrings.DefaultConnection}' not found.");

builder.Services.AddDbContext<ProductDbContext>((options) =>
{
    options
        .UseNpgsql(postgresConnectionString)
        .UseSnakeCaseNamingConvention();
});

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();
