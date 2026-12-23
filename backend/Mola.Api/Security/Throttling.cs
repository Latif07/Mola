using System.Net;
using System.Net.Sockets;
using System.Threading.RateLimiting;

namespace Mola.Api.Security;

// Marks an endpoint as rate limited under the given policy.
[AttributeUsage(AttributeTargets.Method)]
public sealed class ThrottleAttribute(string policy) : Attribute
{
    public string Policy { get; } = policy;
}

// Fixed one-minute windows, held in memory (per API instance).
public static class Throttling
{
    public const string Redeem = "redeem";
    public const string Login = "login";
    public const string Register = "register";

    public static IServiceCollection AddThrottling(this IServiceCollection services, IConfiguration config)
    {
        var redeemPerIp = config.GetValue("RateLimiting:RedeemPerIp", 5);
        var redeemGlobal = config.GetValue("RateLimiting:RedeemGlobal", 60);
        var loginPerIp = config.GetValue("RateLimiting:LoginPerIp", 10);
        var registerPerIp = config.GetValue("RateLimiting:RegisterPerIp", 5);

        var perIp = PartitionedRateLimiter.Create<HttpContext, string>(ctx => PolicyOf(ctx) switch
        {
            Redeem => Window($"{Redeem}:{ClientKey(ctx)}", redeemPerIp),
            Login => Window($"{Login}:{ClientKey(ctx)}", loginPerIp),
            Register => Window($"{Register}:{ClientKey(ctx)}", registerPerIp),
            _ => RateLimitPartition.GetNoLimiter(string.Empty)
        });

        // Caps guessing of pairing codes spread over many addresses.
        var global = PartitionedRateLimiter.Create<HttpContext, string>(ctx => PolicyOf(ctx) == Redeem
            ? Window(Redeem, redeemGlobal)
            : RateLimitPartition.GetNoLimiter(string.Empty));

        return services.AddRateLimiter(o =>
        {
            o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            // Tell the parent what happened and how long to wait instead of an empty 429.
            o.OnRejected = async (context, ct) =>
            {
                var response = context.HttpContext.Response;
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var wait))
                    response.Headers.RetryAfter = ((int)Math.Ceiling(wait.TotalSeconds)).ToString();
                await response.WriteAsJsonAsync(new { error = "Çok fazla deneme yaptınız. Lütfen bir dakika sonra tekrar deneyin." }, ct);
            };
            // Order matters: a client over its own limit does not consume the shared quota.
            o.GlobalLimiter = PartitionedRateLimiter.CreateChained(perIp, global);
        });
    }

    private static string? PolicyOf(HttpContext ctx) =>
        ctx.GetEndpoint()?.Metadata.GetMetadata<ThrottleAttribute>()?.Policy;

    private static RateLimitPartition<string> Window(string key, int permits) =>
        RateLimitPartition.GetFixedWindowLimiter(key, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = permits,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0
        });

    // IPv6 clients usually own a whole /64, so group them by prefix.
    private static string ClientKey(HttpContext ctx)
    {
        var ip = ctx.Connection.RemoteIpAddress;
        if (ip is null) return "unknown";
        if (ip.IsIPv4MappedToIPv6) ip = ip.MapToIPv4();
        return ip.AddressFamily == AddressFamily.InterNetworkV6
            ? new IPAddress([.. ip.GetAddressBytes()[..8], .. new byte[8]]).ToString()
            : ip.ToString();
    }
}
