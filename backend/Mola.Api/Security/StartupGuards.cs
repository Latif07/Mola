using System.Text;

namespace Mola.Api.Security;

public static class StartupGuards
{
    private const int MinKeyBytes = 32; // HMAC-SHA256
    private static readonly string[] PlaceholderMarkers =
        ["degistir", "değiştir", "changeme", "change-me", "placeholder"];

    public static void EnsureJwtKey(IConfiguration config, IHostEnvironment env)
    {
        if (env.IsDevelopment()) return;

        var key = config["Jwt:Key"];
        if (string.IsNullOrWhiteSpace(key)
            || Encoding.UTF8.GetByteCount(key) < MinKeyBytes
            || PlaceholderMarkers.Any(m => key.Contains(m, StringComparison.OrdinalIgnoreCase)))
        {
            // Never include the key itself in the message.
            throw new InvalidOperationException(
                $"Jwt:Key is missing, shorter than {MinKeyBytes} bytes or still the placeholder. " +
                "Set a real secret (environment variable Jwt__Key or a secret store).");
        }
    }

    public static string[] ReadCorsOrigins(IConfiguration config, IHostEnvironment env)
    {
        var origins = (config.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [])
            .Select(o => o.Trim().TrimEnd('/'))
            .Where(o => o.Length > 0)
            .ToArray();

        if (!env.IsDevelopment() && origins.Contains("*"))
            throw new InvalidOperationException("Cors:AllowedOrigins cannot contain '*' outside Development.");

        return origins;
    }
}
