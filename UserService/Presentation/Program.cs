using Infrastructure;
using Microsoft.EntityFrameworkCore;
using Presentation;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddSimpleConsole(c => c.SingleLine = true);

string postgresConnectionString = builder.Configuration.GetConnectionString(ConnectionStrings.DefaultConnection)
    ?? throw new NullReferenceException($"Connection string '{ConnectionStrings.DefaultConnection}' not found.");

builder.Services.AddDbContext<UserDbConext>((options) =>
{
    options
        .UseNpgsql(postgresConnectionString)
        .UseSnakeCaseNamingConvention();
});

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();
