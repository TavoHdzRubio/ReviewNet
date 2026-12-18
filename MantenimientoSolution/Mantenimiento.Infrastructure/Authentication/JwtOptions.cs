using System.ComponentModel.DataAnnotations;

namespace Mantenimiento.Infrastructure.Authentication;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    // HS256 exige una clave de al menos 256 bits (32 bytes).
    [Required, MinLength(32)]
    public string SecretKey { get; init; } = string.Empty;

    [Required]
    public string Issuer { get; init; } = string.Empty;

    [Required]
    public string Audience { get; init; } = string.Empty;

    // Si falta en la configuración queda en 0, que este rango rechaza.
    [Range(1, int.MaxValue)]
    public int ExpirationInMinutes { get; init; }
}
