using Microsoft.EntityFrameworkCore;
using Npgsql;
using Respawn;
using System.Data.Common;

namespace SuperStrong.Types.EntityFrameworkCore.Tests;

public sealed class NpgsqlDatabaseFixture(NpgsqlContainerFixture container) : DatabaseFixture(container)
{
    protected override IDbAdapter DbAdapter => Respawn.DbAdapter.Postgres;

    public override void Configure(DbContextOptionsBuilder builder) => builder.UseNpgsql(ConnectionString);

    protected override DbConnection CreateConnection() => new NpgsqlConnection(ConnectionString);

    protected override string GetDatabaseConnectionString(string serverConnectionString, string databaseName)
    {
        var builder = new NpgsqlConnectionStringBuilder(serverConnectionString)
        {
            Database = databaseName,
            IncludeErrorDetail = true,
        };

        return builder.ToString();
    }

    protected override void ClearConnectionPool()
    {
        using var connection = new NpgsqlConnection(ConnectionString);

        NpgsqlConnection.ClearPool(connection);
    }
}
