using System.ComponentModel.DataAnnotations;

namespace Presentation.Options;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";
    [Required]
    public string Issuer { get; set; } = string.Empty;
    [Required]
    public string Audience { get; set; } = string.Empty;
    [Required, MinLength(32)]
    public string SecretKey { get; set; } = string.Empty;
    [Required]
    public TimeSpan AccessTokenLifetime { get; set; }
    [Required]
    public TimeSpan RefreshTokenLifetime { get; set; }
}