using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Mola.Api.Models;

namespace Mola.Api.Tests;

public class AuthThrottlingTests
{
    private static HttpClient ClientFrom(HttpClient client, string ip)
    {
        client.DefaultRequestHeaders.Remove(ApiFactory.ClientIpHeader);
        client.DefaultRequestHeaders.Add(ApiFactory.ClientIpHeader, ip);
        return client;
    }

    [Fact]
    public async Task Redeem_is_limited_per_ip()
    {
        using var api = new ApiFactory { Settings = { ["RateLimiting:RedeemPerIp"] = "3" } };
        var client = ClientFrom(api.CreateApiClient(), "10.0.0.1");

        for (var i = 0; i < 3; i++)
            Assert.Equal(HttpStatusCode.BadRequest, (await client.RedeemAsync("000000")).StatusCode);

        Assert.Equal(HttpStatusCode.TooManyRequests, (await client.RedeemAsync("000000")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await ClientFrom(client, "10.0.0.2").RedeemAsync("000000")).StatusCode);
    }

    [Fact]
    public async Task Redeem_has_a_shared_cap_that_blocked_clients_do_not_drain()
    {
        using var api = new ApiFactory
        {
            Settings = { ["RateLimiting:RedeemPerIp"] = "2", ["RateLimiting:RedeemGlobal"] = "3" }
        };
        var client = api.CreateApiClient();

        ClientFrom(client, "10.0.0.1");
        for (var i = 0; i < 6; i++) await client.RedeemAsync("000000"); // only 2 count globally

        Assert.Equal(HttpStatusCode.BadRequest, (await ClientFrom(client, "10.0.0.2").RedeemAsync("000000")).StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, (await ClientFrom(client, "10.0.0.3").RedeemAsync("000000")).StatusCode);
    }

    [Fact]
    public async Task Login_is_limited_per_ip()
    {
        using var api = new ApiFactory { Settings = { ["RateLimiting:LoginPerIp"] = "3" } };
        var client = api.CreateApiClient();

        for (var i = 0; i < 3; i++)
            Assert.Equal(HttpStatusCode.Unauthorized, (await client.LoginAsync("wrong-pass", "nobody@example.test")).StatusCode);

        Assert.Equal(HttpStatusCode.TooManyRequests, (await client.LoginAsync("wrong-pass", "nobody@example.test")).StatusCode);
    }

    [Fact]
    public async Task Register_is_limited_per_ip()
    {
        using var api = new ApiFactory { Settings = { ["RateLimiting:RegisterPerIp"] = "2" } };
        var client = api.CreateApiClient();

        await client.RegisterAsync("a@example.test");
        await client.RegisterAsync("b@example.test");
        var res = await client.PostAsJsonAsync("/api/auth/register",
            new { email = "c@example.test", password = ApiCalls.Password });

        Assert.Equal(HttpStatusCode.TooManyRequests, res.StatusCode);
    }

    private sealed class CountingHasher : PasswordHasher<AppUser>
    {
        public int Verifications;

        public override PasswordVerificationResult VerifyHashedPassword(AppUser user, string hash, string password)
        {
            Interlocked.Increment(ref Verifications);
            return base.VerifyHashedPassword(user, hash, password);
        }
    }

    // Response time must not tell unknown and locked accounts apart, so each attempt hashes exactly once.
    [Fact]
    public async Task Every_failed_login_costs_one_password_verification()
    {
        var hasher = new CountingHasher();
        using var api = new ApiFactory { ExtraServices = s => s.AddSingleton<IPasswordHasher<AppUser>>(hasher) };
        var client = api.CreateApiClient();
        await client.RegisterAsync();

        async Task<int> CostOf(string password, string email)
        {
            var before = hasher.Verifications;
            Assert.Equal(HttpStatusCode.Unauthorized, (await client.LoginAsync(password, email)).StatusCode);
            return hasher.Verifications - before;
        }

        Assert.Equal(1, await CostOf("wrong-pass", "nobody@example.test"));
        for (var i = 0; i < 5; i++) Assert.Equal(1, await CostOf("wrong-pass", "parent@example.test"));
        Assert.NotNull(api.WithDb(db => db.Users.Single().LockoutEnd));
        Assert.Equal(1, await CostOf(ApiCalls.Password, "parent@example.test"));
    }

    [Fact]
    public async Task Account_locks_after_five_failures()
    {
        using var api = new ApiFactory();
        var client = api.CreateApiClient();
        await client.RegisterAsync();

        for (var i = 0; i < 5; i++)
            Assert.Equal(HttpStatusCode.Unauthorized, (await client.LoginAsync("wrong-pass")).StatusCode);

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.LoginAsync(ApiCalls.Password)).StatusCode);
        Assert.NotNull(api.WithDb(db => db.Users.Single().LockoutEnd));
    }

    [Fact]
    public async Task Parallel_wrong_passwords_still_lock_the_account()
    {
        using var api = new ApiFactory();
        var client = api.CreateApiClient();
        await client.RegisterAsync();

        await Task.WhenAll(Enumerable.Range(0, 12).Select(_ => Task.Run(() => client.LoginAsync("wrong-pass"))));

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.LoginAsync(ApiCalls.Password)).StatusCode);
    }

    [Fact]
    public async Task Successful_login_resets_the_failure_count()
    {
        using var api = new ApiFactory();
        var client = api.CreateApiClient();
        await client.RegisterAsync();

        for (var round = 0; round < 2; round++)
        {
            for (var i = 0; i < 4; i++) await client.LoginAsync("wrong-pass");
            Assert.Equal(HttpStatusCode.OK, (await client.LoginAsync(ApiCalls.Password)).StatusCode);
        }
    }
}
