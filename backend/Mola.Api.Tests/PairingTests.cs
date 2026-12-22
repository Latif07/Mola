using System.Net;
using Microsoft.EntityFrameworkCore;
using Mola.Api.Models;
using Mola.Api.Security;

namespace Mola.Api.Tests;

public class PairingTests
{
    private sealed class SequenceCodes(params string[] codes) : PairingCodeGenerator
    {
        private int _index;
        public override string Next() => codes[Math.Min(_index++, codes.Length - 1)];
    }

    [Fact]
    public async Task Code_is_six_digits_and_expires_in_ten_minutes()
    {
        using var api = new ApiFactory();
        var client = api.CreateApiClient();

        var pairing = await client.CreateCodeAsync(await client.CreateChildAsync());

        Assert.Matches("^[0-9]{6}$", pairing.Code);
        Assert.InRange(pairing.ExpiresAt - DateTimeOffset.UtcNow, TimeSpan.FromMinutes(9), TimeSpan.FromMinutes(10));
    }

    [Fact]
    public async Task Active_code_is_never_issued_twice()
    {
        using var api = new ApiFactory { Codes = new SequenceCodes("111111", "111111", "222222") };
        var client = api.CreateApiClient();
        var child = await client.CreateChildAsync();

        Assert.Equal("111111", (await client.CreateCodeAsync(child)).Code);
        Assert.Equal("222222", (await client.CreateCodeAsync(child)).Code);
    }

    [Fact]
    public async Task Gives_up_with_503_when_no_free_code_is_found()
    {
        using var api = new ApiFactory { Codes = new SequenceCodes("111111") };
        var client = api.CreateApiClient();
        var child = await client.CreateChildAsync();
        await client.CreateCodeAsync(child);

        var res = await client.PostAsync($"/api/children/{child}/pairing-code", null);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, res.StatusCode);
    }

    [Fact]
    public async Task Database_rejects_two_unused_rows_with_the_same_code()
    {
        using var api = new ApiFactory();
        var client = api.CreateApiClient();
        var child = await client.CreateChildAsync();
        var first = await client.CreateCodeAsync(child);
        var sibling = await client.AddChildAsync("Can");

        Assert.Throws<DbUpdateException>(() => api.WithDb(db =>
        {
            db.PairingCodes.Add(new PairingCode { ChildId = sibling, Code = first.Code, ExpiresAt = first.ExpiresAt });
            return db.SaveChanges();
        }));
    }

    [Fact]
    public async Task New_code_cancels_only_that_childs_earlier_code()
    {
        using var api = new ApiFactory { Codes = new SequenceCodes("111111", "222222", "333333") };
        var client = api.CreateApiClient();
        var child = await client.CreateChildAsync();
        var sibling = await client.AddChildAsync("Can");
        await client.CreateCodeAsync(sibling);
        await client.CreateCodeAsync(child);
        await client.CreateCodeAsync(child);

        Assert.Equal(HttpStatusCode.BadRequest, (await client.RedeemAsync("222222")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.RedeemAsync("333333")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.RedeemAsync("111111")).StatusCode);
    }

    [Fact]
    public async Task Parallel_code_requests_leave_one_unused_code_per_child()
    {
        using var api = new ApiFactory();
        var client = api.CreateApiClient();
        var child = await client.CreateChildAsync();

        await Task.WhenAll(Enumerable.Range(0, 8)
            .Select(_ => Task.Run(() => client.PostAsync($"/api/children/{child}/pairing-code", null))));

        Assert.Equal(1, api.WithDb(db => db.PairingCodes.Count(p => p.UsedAt == null)));
    }

    [Fact]
    public async Task Expired_code_is_refused_and_can_be_reused()
    {
        using var api = new ApiFactory { Codes = new SequenceCodes("333333") };
        var client = api.CreateApiClient();
        var child = await client.CreateChildAsync();
        await client.CreateCodeAsync(child);
        var past = DateTimeOffset.UtcNow.AddSeconds(-1);
        api.WithDb(db => db.PairingCodes.ExecuteUpdate(s => s.SetProperty(p => p.ExpiresAt, past)));

        Assert.Equal(HttpStatusCode.BadRequest, (await client.RedeemAsync("333333")).StatusCode);
        Assert.Equal("333333", (await client.CreateCodeAsync(child)).Code);
        Assert.Equal(HttpStatusCode.OK, (await client.RedeemAsync("333333")).StatusCode);
    }

    [Fact]
    public async Task Code_cannot_be_redeemed_twice()
    {
        using var api = new ApiFactory();
        var client = api.CreateApiClient();
        var pairing = await client.CreateCodeAsync(await client.CreateChildAsync());

        Assert.Equal(HttpStatusCode.OK, (await client.RedeemAsync(pairing.Code)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.RedeemAsync(pairing.Code)).StatusCode);
    }

    [Fact]
    public async Task Parallel_redeems_create_exactly_one_device()
    {
        using var api = new ApiFactory();
        var client = api.CreateApiClient();
        var pairing = await client.CreateCodeAsync(await client.CreateChildAsync());

        var results = await Task.WhenAll(Enumerable.Range(0, 20)
            .Select(_ => Task.Run(() => client.RedeemAsync(pairing.Code))));

        Assert.Single(results, r => r.StatusCode == HttpStatusCode.OK);
        Assert.Equal(19, results.Count(r => r.StatusCode == HttpStatusCode.BadRequest));
        Assert.Equal(1, api.WithDb(db => db.Devices.Count()));
    }

    // Deterministic version of the race: both contexts read the code before either saves.
    [Fact]
    public async Task Stale_redeem_is_rolled_back_together_with_its_device()
    {
        using var api = new ApiFactory();
        var client = api.CreateApiClient();
        var child = await client.CreateChildAsync();
        await client.CreateCodeAsync(child);

        using var first = new SqliteMolaDbContext(api.DbOptions);
        using var second = new SqliteMolaDbContext(api.DbOptions);
        var a = await first.PairingCodes.SingleAsync();
        var b = await second.PairingCodes.SingleAsync();

        a.UsedAt = DateTimeOffset.UtcNow;
        await first.SaveChangesAsync();
        b.UsedAt = DateTimeOffset.UtcNow;
        second.Devices.Add(new Device { ChildId = child, DeviceName = "late" });

        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => second.SaveChangesAsync());
        Assert.Equal(0, api.WithDb(db => db.Devices.Count()));
    }
}
