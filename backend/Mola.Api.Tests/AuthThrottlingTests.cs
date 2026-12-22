using System.Net;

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
