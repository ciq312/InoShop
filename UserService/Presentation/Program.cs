using System.Diagnostics;
using System.Text;
using Infrastructure;
using Mediator;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Presentation;
using Presentation.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddSimpleConsole(c => c.SingleLine = true);

string? postgresConnectionString = builder.Configuration.GetConnectionString(ConnectionStrings.DefaultConnection);

builder.Services.AddDbContext<UserDbConext>((options) =>
{
    options
        .UseNpgsql(postgresConnectionString, b => b.MigrationsAssembly(typeof(InfrastructureAssemblyMarker).Assembly))
        .UseSnakeCaseNamingConvention();
});

builder.Services.AddMediator();
// builder.Services.AddScoped<TokenProvider>();

builder.Services.AddOptions<JwtOptions>()
    .Bind(builder.Configuration.GetSection(JwtOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer();

builder.Services
    .AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtOptions>>((options, jwt) =>
    {
        var settings = jwt.Value;
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = settings.Issuer,
            ValidAudience = settings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(settings.SecretKey))
        };
    });

builder.Services.AddAuthorization();


var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

if (string.IsNullOrEmpty(postgresConnectionString))
{
    throw new NullReferenceException($"Connection string '{ConnectionStrings.DefaultConnection}' not found.");
}
app.MapGet("/", () => "Hello worlds!");

app.Run();