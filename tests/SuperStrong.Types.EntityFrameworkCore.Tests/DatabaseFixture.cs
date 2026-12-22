using Microsoft.EntityFrameworkCore;
using Respawn;
using System.Data.Common;

namespace SuperStrong.Types.EntityFrameworkCore.Tests;

/// <summary>
/// Gives a test class its own database. The database is never dropped: it goes away together with its container.
/// </summary>
public abstract class DatabaseFixture(ContainerFixture container) : IAsyncLifetime
{
    private readonly string _databaseName = $"db_{Guid.NewGuid():N}";
    private bool _isCreated;
    private Respawner? _respawner;

    protected string ConnectionString { get; private set; } = null!;

    protected abstract IDbAdapter DbAdapter { get; }

    public abstract void Configure(DbContextOptionsBuilder builder);

    protected abstract DbConnection CreateConnection();

    protected abstract string GetDatabaseConnectionString(string serverConnectionString, string databaseName);

    protected abstract void ClearConnectionPool();

    public async ValueTask InitializeAsync()
    {
        ConnectionString = GetDatabaseConnectionString(await container.GetConnectionStringAsync(), _databaseName);
    }

    /// <summary>
    /// Creates the database for the first test of the class and empties it for each of the following ones.
    /// </summary>
    public async Task PrepareAsync(DbContext context, CancellationToken cancellationToken)
    {
        if (!_isCreated)
        {
            await context.Database.EnsureCreatedAsync(cancellationToken);
            _isCreated = true;

            return;
        }

        await using var connection = CreateConnection();
        await connection.OpenAsync(cancellationToken);

        _respawner ??= await Respawner.CreateAsync(
            connection,
            new RespawnerOptions
            {
                DbAdapter = DbAdapter,
                WithReseed = true,
            });

        await _respawner.ResetAsync(connection);
    }

    public ValueTask DisposeAsync()
    {
        GC.SuppressFinalize(this);

        // idle pooled connections of finished classes would otherwise add up to the server's connection limit
        ClearConnectionPool();

        return ValueTask.CompletedTask;
    }
}
