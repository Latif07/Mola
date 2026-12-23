using System.Net;
using System.Net.Http.Json;

namespace Mola.Api.Tests;

public class FriendlyErrorTests
{
    private record Errors(string[] errors);
    private record Error(string error);

    [Fact]
    public async Task Weak_password_is_explained_in_Turkish()
    {
        using var api = new ApiFactory();
        var res = await api.CreateApiClient().PostAsJsonAsync("/api/auth/register",
            new { email = "p@example.test", password = "abc" });

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        var body = (await res.Content.ReadFromJsonAsync<Errors>())!;
        Assert.Contains("Parola en az 8 karakter olmalı.", body.errors);
        Assert.Contains("Parolada en az bir rakam olmalı.", body.errors);
    }

    [Fact]
    public async Task Rate_limit_says_why_and_how_long()
    {
        using var api = new ApiFactory { Settings = { ["RateLimiting:LoginPerIp"] = "1" } };
        var client = api.CreateApiClient();
        await client.LoginAsync("wrong-pass");

        var res = await client.LoginAsync("wrong-pass");

        Assert.Equal(HttpStatusCode.TooManyRequests, res.StatusCode);
        Assert.NotNull(res.Headers.RetryAfter?.Delta);
        Assert.StartsWith("Çok fazla deneme", (await res.Content.ReadFromJsonAsync<Error>())!.error);
    }
}
