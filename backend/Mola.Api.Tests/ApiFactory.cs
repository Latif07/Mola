using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Mola.Api.Data;
using Mola.Api.Security;

namespace Mola.Api.Tests;

// SQLite cannot compare DateTimeOffset columns, so tests store them as sortable numbers.
public class SqliteMolaDbContext(DbContextOptions<MolaDbContext> options) : MolaDbContext(options)
{
    protected override void ConfigureConventions(ModelConfigurationBuilder b) =>
        b.Properties<DateTimeOffset>().HaveConversion<DateTimeOffsetToBinaryConverter>();
}

public class ApiFactory : WebApplicationFactory<Program>
{
    public const string ClientIpHeader = "X-Test-Client-Ip";

    private readonly string _dbPath = Path.Combine(Path.GetTempPath(), $"mola-test-{Guid.NewGuid():N}.db");

    public Dictionary<string, string> Settings { get; } = new()
    {
        // High limits by default so only the throttling tests hit them.
        ["RateLimiting:RedeemPerIp"] = "1000",
        ["RateLimiting:RedeemGlobal"] = "1000",
        ["RateLimiting:LoginPerIp"] = "1000",
        ["RateLimiting:RegisterPerIp"] = "1000"
    };

    public string EnvironmentName { get; init; } = "Development";
    public PairingCodeGenerator? Codes { get; init; }
    public Action<IServiceCollection>? ExtraServices { get; init; }

    public DbContextOptions<MolaDbContext> DbOptions =>
        new DbContextOptionsBuilder<MolaDbContext>().UseSqlite($"Data Source={_dbPath}").Options;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(EnvironmentName);
        foreach (var (key, value) in Settings) builder.UseSetting(key, value);

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<MolaDbContext>();
            services.AddScoped<MolaDbContext>(_ => new SqliteMolaDbContext(DbOptions));
            services.AddSingleton<IStartupFilter, ClientIpFilter>();
            if (Codes is not null) services.AddSingleton(Codes);
            ExtraServices?.Invoke(services);
        });
    }

    public T WithDb<T>(Func<MolaDbContext, T> action)
    {
        using var db = new SqliteMolaDbContext(DbOptions);
        return action(db);
    }

    public HttpClient CreateApiClient()
    {
        var client = CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });
        WithDb(db => db.Database.EnsureCreated());
        return client;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        SqliteConnection.ClearAllPools();
        File.Delete(_dbPath);
    }

    private sealed class ClientIpFilter : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
        {
            app.Use((ctx, nextRequest) =>
            {
                if (IPAddress.TryParse(ctx.Request.Headers[ClientIpHeader], out var ip))
                    ctx.Connection.RemoteIpAddress = ip;
                return nextRequest(ctx);
            });
            next(app);
        };
    }
}

public static class ApiCalls
{
    public const string Password = "Passw0rd!x";

    public record Auth(string Token, DateTimeOffset ExpiresAt);
    public record Child(Guid Id, string Name);
    public record Pairing(string Code, string QrPayload, DateTimeOffset ExpiresAt);

    public static async Task<string> RegisterAsync(this HttpClient client, string email = "parent@example.test")
    {
        var res = await client.PostAsJsonAsync("/api/auth/register", new { email, password = Password });
        res.EnsureSuccessStatusCode();
        return (await res.Content.ReadFromJsonAsync<Auth>())!.Token;
    }

    public static async Task<Guid> CreateChildAsync(this HttpClient client)
    {
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", await client.RegisterAsync());
        var res = await client.PostAsJsonAsync("/api/children", new { name = "Ada" });
        res.EnsureSuccessStatusCode();
        return (await res.Content.ReadFromJsonAsync<Child>())!.Id;
    }

    public static async Task<Guid> AddChildAsync(this HttpClient client, string name)
    {
        var res = await client.PostAsJsonAsync("/api/children", new { name });
        res.EnsureSuccessStatusCode();
        return (await res.Content.ReadFromJsonAsync<Child>())!.Id;
    }

    public static async Task<Pairing> CreateCodeAsync(this HttpClient client, Guid childId)
    {
        var res = await client.PostAsync($"/api/children/{childId}/pairing-code", null);
        res.EnsureSuccessStatusCode();
        return (await res.Content.ReadFromJsonAsync<Pairing>())!;
    }

    public static Task<HttpResponseMessage> RedeemAsync(this HttpClient client, string code, string deviceName = "Phone") =>
        client.PostAsJsonAsync("/api/devices/redeem", new { code, platform = "Android", deviceName });

    public static Task<HttpResponseMessage> LoginAsync(this HttpClient client, string password, string email = "parent@example.test") =>
        client.PostAsJsonAsync("/api/auth/login", new { email, password });
}
