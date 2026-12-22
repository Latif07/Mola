using System.Net;

namespace Mola.Api.Tests;

public class StartupAndCorsTests
{
    private const string RealKey = "test-only-signing-key-0123456789-abcdefghij";
    private const string Allowed = "https://panel.example.test";
    private const string Other = "https://evil.example.test";

    private static ApiFactory Production(string? key = RealKey)
    {
        var api = new ApiFactory { EnvironmentName = "Production" };
        if (key is not null) api.Settings["Jwt:Key"] = key;
        return api;
    }

    private static async Task<string?> AllowOriginFor(HttpClient client, string origin)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/health");
        request.Headers.Add("Origin", origin);
        var res = await client.SendAsync(request);
        return res.Headers.TryGetValues("Access-Control-Allow-Origin", out var values) ? values.Single() : null;
    }

    [Theory]
    [InlineData(null)] // the placeholder shipped in appsettings.json
    [InlineData("")]
    [InlineData("too-short")]
    public void Production_refuses_to_start_with_a_weak_key(string? key)
    {
        using var api = Production(key);

        var error = Assert.Throws<InvalidOperationException>(() => api.CreateClient());

        Assert.Contains("Jwt:Key", error.Message);
    }

    [Fact]
    public void Production_refuses_a_wildcard_origin()
    {
        using var api = Production();
        api.Settings["Cors:AllowedOrigins:0"] = "*";

        Assert.Throws<InvalidOperationException>(() => api.CreateClient());
    }

    [Fact]
    public async Task Production_allows_only_configured_origins()
    {
        using var api = Production();
        api.Settings["Cors:AllowedOrigins:0"] = Allowed + "/";
        var client = api.CreateApiClient();

        Assert.Equal(Allowed, await AllowOriginFor(client, Allowed));
        Assert.Null(await AllowOriginFor(client, Other));
    }

    [Fact]
    public async Task Production_without_origins_allows_none()
    {
        using var api = Production();

        Assert.Null(await AllowOriginFor(api.CreateApiClient(), Other));
    }

    [Fact]
    public async Task Development_starts_with_the_placeholder_and_stays_open()
    {
        using var api = new ApiFactory();
        var client = api.CreateApiClient();

        Assert.Equal("*", await AllowOriginFor(client, Other));
        Assert.NotEmpty(await client.RegisterAsync());
    }
}
