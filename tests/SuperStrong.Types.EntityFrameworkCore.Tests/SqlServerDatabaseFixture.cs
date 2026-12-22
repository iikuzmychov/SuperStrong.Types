using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Respawn;
using System.Data.Common;

namespace SuperStrong.Types.EntityFrameworkCore.Tests;

public sealed class SqlServerDatabaseFixture(SqlServerContainerFixture container) : DatabaseFixture(container)
{
    protected override IDbAdapter DbAdapter => Respawn.DbAdapter.SqlServer;

    public override void Configure(DbContextOptionsBuilder builder) => builder.UseSqlServer(ConnectionString);

    protected override DbConnection CreateConnection() => new SqlConnection(ConnectionString);

    protected override string GetDatabaseConnectionString(string serverConnectionString, string databaseName)
    {
        var builder = new SqlConnectionStringBuilder(serverConnectionString)
        {
            InitialCatalog = databaseName,
        };

        return builder.ToString();
    }

    protected override void ClearConnectionPool()
    {
        using var connection = new SqlConnection(ConnectionString);

        SqlConnection.ClearPool(connection);
    }
}
