using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace Mola.Api.Tests;

public class TurkishValidationTests
{
    private record Problem(string title, Dictionary<string, string[]> errors);

    private static async Task<Problem> ProblemAsync(HttpResponseMessage res)
    {
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        var problem = (await res.Content.ReadFromJsonAsync<Problem>())!;
        Assert.Equal("Gönderilen bilgiler geçersiz.", problem.title);
        return problem;
    }

    private static string[] Messages(Problem p) => p.errors.Values.SelectMany(v => v).Order(StringComparer.Ordinal).ToArray();

    private static void AssertMessages(Problem p, params string[] expected) =>
        Assert.Equal(expected.Order(StringComparer.Ordinal), Messages(p));

    [Theory]
    [InlineData("register")]
    [InlineData("login")]
    public async Task Auth_field_messages_are_Turkish(string endpoint)
    {
        using var api = new ApiFactory();
        var client = api.CreateApiClient();

        AssertMessages(await ProblemAsync(await client.PostAsJsonAsync($"/api/auth/{endpoint}", new { })),
            "E-posta adresi gerekli.", "Parola gerekli.");
        AssertMessages(await ProblemAsync(await client.PostAsJsonAsync($"/api/auth/{endpoint}",
                new { email = new string('e', 257), password = new string('p', 129) })),
            "E-posta adresi en fazla 256 karakter olabilir.", "Parola en fazla 128 karakter olabilir.");
    }

    [Fact]
    public async Task Child_and_device_field_messages_are_Turkish()
    {
        using var api = new ApiFactory();
        var client = api.CreateApiClient();
        await client.CreateChildAsync();

        AssertMessages(await ProblemAsync(await client.PostAsJsonAsync("/api/auth/register",
                new { email = "a@example.test", password = "Passw0rd!x", displayName = new string('n', 101) })),
            "Görünen ad en fazla 100 karakter olabilir.");
        AssertMessages(await ProblemAsync(await client.PostAsJsonAsync("/api/children", new { })), "Ad gerekli.");
        AssertMessages(await ProblemAsync(await client.PostAsJsonAsync("/api/children",
                new { name = new string('a', 101), avatarColor = new string('c', 21) })),
            "Ad en fazla 100 karakter olabilir.", "Renk en fazla 20 karakter olabilir.");
        AssertMessages(await ProblemAsync(await client.PostAsJsonAsync("/api/devices/redeem", new { })),
            "Cihaz adı gerekli.", "Geçersiz cihaz türü.", "Kod gerekli.");
        AssertMessages(await ProblemAsync(await client.PostAsJsonAsync("/api/devices/redeem",
                new { code = new string('1', 13), platform = 1, deviceName = new string('d', 201) })),
            "Cihaz adı en fazla 200 karakter olabilir.", "Kod en fazla 12 karakter olabilir.");
    }

    [Theory]
    [InlineData("")]
    [InlineData("null")]
    [InlineData("{ not json")]
    [InlineData("{\"email\": 5}")]
    public async Task Unreadable_body_messages_are_Turkish(string body)
    {
        using var api = new ApiFactory();
        var client = api.CreateApiClient();

        var problem = await ProblemAsync(await client.PostAsync("/api/auth/login",
            new StringContent(body, Encoding.UTF8, "application/json")));

        Assert.All(Messages(problem), m => Assert.Equal("Gönderilen veri okunamadı.", m));
        Assert.NotEmpty(Messages(problem));
    }
}
