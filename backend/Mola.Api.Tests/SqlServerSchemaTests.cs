using Microsoft.EntityFrameworkCore;
using Mola.Api.Data;

namespace Mola.Api.Tests;

public class SqlServerSchemaTests
{
    // Generates the SQL Server script offline; no server is contacted.
    [Fact]
    public void Script_has_filtered_unique_indexes_on_pairing_codes()
    {
        var options = new DbContextOptionsBuilder<MolaDbContext>().UseSqlServer("Server=unused;Database=unused").Options;
        using var db = new MolaDbContext(options);

        var script = db.Database.GenerateCreateScript();

        Assert.Contains("CREATE UNIQUE INDEX [IX_PairingCodes_Code] ON [PairingCodes] ([Code]) WHERE [UsedAt] IS NULL", script);
        Assert.Contains("CREATE UNIQUE INDEX [IX_PairingCodes_ChildId] ON [PairingCodes] ([ChildId]) WHERE [UsedAt] IS NULL", script);
    }
}
