using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;
using Mola.Api.Data;
using Mola.Api.Models;

namespace Mola.Api.Tests;

public class AccessTests
{
    private record Error(string error);
    private record Errors(string[] errors);
    private record Redeemed(Guid DeviceId, Guid ChildId, string DeviceToken);

    private static void Authorize(HttpClient client, string token) =>
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

    [Theory]
    [InlineData("GET", "/api/children")]
    [InlineData("POST", "/api/children")]
    [InlineData("POST", "/api/children/11111111-1111-1111-1111-111111111111/pairing-code")]
    public async Task Parent_endpoints_need_a_token(string method, string path)
    {
        using var api = new ApiFactory();
        var res = await api.CreateApiClient().SendAsync(new HttpRequestMessage(new HttpMethod(method), path));

        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Theory]
    [InlineData("another-signing-key-that-is-long-enough-000000", 5)]
    [InlineData(null, -10)]
    public async Task Forged_or_expired_tokens_are_refused(string? key, int minutes)
    {
        using var api = new ApiFactory();
        api.Settings["Jwt:Key"] = "test-only-signing-key-0123456789-abcdefghij";
        var client = api.CreateApiClient();
        var real = new JwtSecurityTokenHandler().ReadJwtToken(await client.RegisterAsync());
        var signing = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key ?? api.Settings["Jwt:Key"]));
        var token = new JwtSecurityToken(real.Issuer, real.Audiences.Single(), real.Claims.Where(c => c.Type is "sub" or "email"),
            expires: DateTime.UtcNow.AddMinutes(minutes), signingCredentials: new SigningCredentials(signing, SecurityAlgorithms.HmacSha256));
        Authorize(client, new JwtSecurityTokenHandler().WriteToken(token));

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/children")).StatusCode);
    }

    [Fact]
    public async Task A_parent_sees_and_pairs_only_their_own_children()
    {
        using var api = new ApiFactory();
        var client = api.CreateApiClient();
        Authorize(client, await client.RegisterAsync("first@example.test"));
        var first = await client.AddChildAsync("Ada");
        await client.AddChildAsync("Can");
        Assert.Equal(new[] { "Ada", "Can" }, (await client.GetFromJsonAsync<ApiCalls.Child[]>("/api/children"))!.Select(c => c.Name));

        Authorize(client, await client.RegisterAsync("second@example.test"));

        Assert.Empty((await client.GetFromJsonAsync<ApiCalls.Child[]>("/api/children"))!);
        var res = await client.PostAsync($"/api/children/{first}/pairing-code", null);
        Assert.Equal(HttpStatusCode.NotFound, res.StatusCode);
        Assert.Equal(0, api.WithDb(db => db.PairingCodes.Count()));
    }

    [Fact]
    public async Task A_new_account_can_sign_in_and_an_address_is_used_once()
    {
        using var api = new ApiFactory();
        var client = api.CreateApiClient();
        await client.RegisterAsync();

        var login = await client.LoginAsync(ApiCalls.Password, "PARENT@example.test");
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        var auth = (await login.Content.ReadFromJsonAsync<ApiCalls.Auth>())!;
        Assert.InRange(auth.ExpiresAt - DateTimeOffset.UtcNow, TimeSpan.FromMinutes(1), TimeSpan.FromDays(1));
        Authorize(client, auth.Token);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/children")).StatusCode);

        var again = await client.PostAsJsonAsync("/api/auth/register", new { email = "parent@example.test", password = ApiCalls.Password });
        Assert.Equal(HttpStatusCode.BadRequest, again.StatusCode);
        Assert.Contains("Bu e-posta adresiyle zaten bir hesap var.", (await again.Content.ReadFromJsonAsync<Errors>())!.errors);

        var bad = await client.PostAsJsonAsync("/api/auth/register", new { email = "not an address", password = ApiCalls.Password });
        Assert.Contains("Geçerli bir e-posta adresi yazın.", (await bad.Content.ReadFromJsonAsync<Errors>())!.errors);
    }

    [Fact]
    public async Task Redeeming_stores_only_a_hash_of_the_device_token()
    {
        using var api = new ApiFactory();
        var client = api.CreateApiClient();
        var child = await client.CreateChildAsync();
        var res = await client.RedeemAsync((await client.CreateCodeAsync(child)).Code, "Tablet");

        var redeemed = (await res.Content.ReadFromJsonAsync<Redeemed>())!;
        var device = api.WithDb(db => db.Devices.Single());

        Assert.Equal((redeemed.DeviceId, child, "Tablet"), (device.Id, redeemed.ChildId, device.DeviceName));
        Assert.Equal((DevicePlatform.Android, DeviceStatus.Active), (device.Platform, device.Status));
        Assert.Equal(Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(redeemed.DeviceToken))), device.DeviceTokenHash);
        Assert.Null(device.PushToken);
        Assert.NotNull(device.LastSeenAt);
    }

    // Another request marks the code used between the read and the save.
    private sealed class RedeemedElsewhere(Func<SqliteMolaDbContext> other) : SaveChangesInterceptor
    {
        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData data,
            InterceptionResult<int> result, CancellationToken ct = default)
        {
            if (data.Context!.ChangeTracker.Entries<Device>().Any())
            {
                using var db = other();
                var past = DateTimeOffset.UtcNow;
                await db.PairingCodes.ExecuteUpdateAsync(s => s.SetProperty(p => p.UsedAt, past), ct);
            }
            return result;
        }
    }

    [Fact]
    public async Task Losing_the_redeem_race_answers_like_an_invalid_code()
    {
        ApiFactory? api = null;
        api = new ApiFactory
        {
            ExtraServices = services =>
            {
                services.RemoveAll<MolaDbContext>();
                services.AddScoped<MolaDbContext>(_ => new SqliteMolaDbContext(new DbContextOptionsBuilder<MolaDbContext>(api!.DbOptions)
                    .AddInterceptors(new RedeemedElsewhere(() => new SqliteMolaDbContext(api.DbOptions))).Options));
            }
        };
        using var owned = api;
        var client = api.CreateApiClient();
        var pairing = await client.CreateCodeAsync(await client.CreateChildAsync());

        var res = await client.RedeemAsync(pairing.Code);

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        Assert.Equal("Kod geçersiz veya süresi dolmuş.", (await res.Content.ReadFromJsonAsync<Error>())!.error);
        Assert.Equal(0, api.WithDb(db => db.Devices.Count()));
    }

    [Fact]
    public async Task Removing_a_child_removes_their_devices_apps_rules_and_reports()
    {
        using var api = new ApiFactory();
        var client = api.CreateApiClient();
        var child = await client.CreateChildAsync();
        await client.RedeemAsync((await client.CreateCodeAsync(child)).Code);

        api.WithDb(db =>
        {
            var device = db.Devices.Single();
            db.DeviceApps.Add(new DeviceApp { DeviceId = device.Id, AppId = "com.example.game", Label = "Game" });
            db.Rules.Add(new Rule { ChildId = child, Type = RuleType.DailyLimit, TargetAppId = "com.example.game", ConfigJson = "{\"minutes\":60}" });
            db.UsageReports.Add(new UsageReport { ChildId = child, DeviceId = device.Id, Date = new DateOnly(2026, 1, 2), AppId = "com.example.game", UsageSeconds = 90, Opens = 2 });
            return db.SaveChanges();
        });

        var stored = api.WithDb(db => db.Children.Include(c => c.Parent).Include(c => c.Devices).ThenInclude(d => d.Apps)
            .Include(c => c.Rules).Include(c => c.UsageReports).ThenInclude(u => u.Device).AsSplitQuery().Single());
        var app = stored.Devices.Single().Apps.Single();
        var rule = stored.Rules.Single();
        var report = stored.UsageReports.Single();
        Assert.Equal(("com.example.game", "Game", false), (app.AppId, app.Label, app.IsSystem));
        Assert.Equal((child, true, "{\"minutes\":60}"), (rule.ChildId, rule.Enabled, rule.ConfigJson));
        Assert.Equal((90, 2, new DateOnly(2026, 1, 2)), (report.UsageSeconds, report.Opens, report.Date));
        Assert.Equal(stored.Id, report.Device!.ChildId);
        Assert.Equal("parent@example.test", stored.Parent!.Email);

        // The database refuses a second entry for the same app on a device.
        Assert.Throws<DbUpdateException>(() => api.WithDb(db =>
        {
            db.DeviceApps.Add(new DeviceApp { DeviceId = app.DeviceId, AppId = app.AppId });
            return db.SaveChanges();
        }));

        api.WithDb(db =>
        {
            db.UsageReports.RemoveRange(db.UsageReports); // no cascade from the device side
            db.Children.Remove(db.Children.Single());
            return db.SaveChanges();
        });
        Assert.Equal((0, 0, 0, 0), api.WithDb(db => (db.Devices.Count(), db.DeviceApps.Count(), db.Rules.Count(), db.PairingCodes.Count())));
    }

    [Fact]
    public async Task Health_answers_without_a_token_and_the_api_description_is_only_in_development()
    {
        using var development = new ApiFactory();
        var client = development.CreateApiClient();
        Assert.Contains("\"status\":\"ok\"", await client.GetStringAsync("/api/health"));
        Assert.Contains("/api/Devices/redeem", await client.GetStringAsync("/swagger/v1/swagger.json"));

        using var production = new ApiFactory { EnvironmentName = "Production" };
        production.Settings["Jwt:Key"] = "test-only-signing-key-0123456789-abcdefghij";
        Assert.Equal(HttpStatusCode.NotFound, (await production.CreateApiClient().GetAsync("/swagger/v1/swagger.json")).StatusCode);
    }

    [Fact]
    public async Task One_ipv6_network_shares_one_limit()
    {
        using var api = new ApiFactory { Settings = { ["RateLimiting:RedeemPerIp"] = "1" } };
        var client = api.CreateApiClient();
        async Task<HttpStatusCode> From(string ip)
        {
            client.DefaultRequestHeaders.Remove(ApiFactory.ClientIpHeader);
            client.DefaultRequestHeaders.Add(ApiFactory.ClientIpHeader, ip);
            return (await client.RedeemAsync("000000")).StatusCode;
        }

        Assert.Equal(HttpStatusCode.BadRequest, await From("2001:db8:1:1::1"));
        Assert.Equal(HttpStatusCode.TooManyRequests, await From("2001:db8:1:1::2"));
        Assert.Equal(HttpStatusCode.BadRequest, await From("2001:db8:1:2::1"));
        Assert.Equal(HttpStatusCode.BadRequest, await From("::ffff:10.0.0.9"));
        Assert.Equal(HttpStatusCode.TooManyRequests, await From("10.0.0.9"));
    }
}
