using System.Net;
using System.Net.Http.Json;

namespace Mola.Api.Tests;

public class ValidationTests
{
    [Theory]
    [InlineData(100, 20, HttpStatusCode.OK)]
    [InlineData(101, 20, HttpStatusCode.BadRequest)]
    [InlineData(100, 21, HttpStatusCode.BadRequest)]
    [InlineData(0, 20, HttpStatusCode.BadRequest)]
    public async Task Child_fields_are_length_checked(int name, int color, HttpStatusCode expected)
    {
        using var api = new ApiFactory();
        var client = api.CreateApiClient();
        await client.CreateChildAsync();

        var res = await client.PostAsJsonAsync("/api/children",
            new { name = new string('a', name), avatarColor = new string('c', color) });

        Assert.Equal(expected, res.StatusCode);
    }

    [Theory]
    [InlineData(200, HttpStatusCode.OK)]
    [InlineData(201, HttpStatusCode.BadRequest)]
    [InlineData(0, HttpStatusCode.BadRequest)]
    public async Task Device_name_is_length_checked(int length, HttpStatusCode expected)
    {
        using var api = new ApiFactory();
        var client = api.CreateApiClient();
        var pairing = await client.CreateCodeAsync(await client.CreateChildAsync());

        var res = await client.RedeemAsync(pairing.Code, new string('d', length));

        Assert.Equal(expected, res.StatusCode);
    }

    [Theory]
    [InlineData("register", 256, 128, 100, HttpStatusCode.OK)]
    [InlineData("register", 257, 128, 100, HttpStatusCode.BadRequest)]
    [InlineData("register", 300, 10, 0, HttpStatusCode.BadRequest)]
    [InlineData("register", 30, 129, 0, HttpStatusCode.BadRequest)]
    [InlineData("register", 30, 10, 101, HttpStatusCode.BadRequest)]
    [InlineData("login", 257, 10, 0, HttpStatusCode.BadRequest)]
    [InlineData("login", 30, 129, 0, HttpStatusCode.BadRequest)]
    public async Task Auth_fields_are_length_checked(string endpoint, int email, int password, int name, HttpStatusCode expected)
    {
        using var api = new ApiFactory();
        var client = api.CreateApiClient();
        const string domain = "@example.test";

        var res = await client.PostAsJsonAsync($"/api/auth/{endpoint}", new
        {
            email = new string('e', email - domain.Length) + domain,
            password = "Aa1!" + new string('p', password - 4), // meets the Identity policy
            displayName = new string('n', name)
        });

        Assert.Equal(expected, res.StatusCode);
    }

    [Fact]
    public async Task Unknown_platform_is_rejected()
    {
        using var api = new ApiFactory();
        var client = api.CreateApiClient();

        var res = await client.PostAsJsonAsync("/api/devices/redeem",
            new { code = "123456", platform = 99, deviceName = "Phone" });

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
    }
}
