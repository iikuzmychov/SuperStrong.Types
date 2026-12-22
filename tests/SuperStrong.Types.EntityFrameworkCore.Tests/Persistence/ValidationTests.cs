using Microsoft.EntityFrameworkCore;
using SuperStrong.Types.Tests;

namespace SuperStrong.Types.EntityFrameworkCore.Tests.Persistence;

public abstract class ValidationTests(DatabaseFixture database)
    : RelationalTest<ValidationTests.Context>(database)
{
    public sealed class Entity
    {
        public int Id { get; set; }
        public StrongString Value { get; set; } = null!;
    }

    public sealed class Context(DbContextOptions<Context> options) : DbContext(options)
    {
        public DbSet<Entity> Entities => Set<Entity>();
    }

    [Fact]
    public async Task Reading_an_invalid_stored_value_throws()
    {
        await using var context = CreateDbContext();

        await context.Database.ExecuteSqlAsync(
            $"""insert into "Entities" ("Value") values ({StrongString.ForbiddenValue})""",
            TestContext.Current.CancellationToken);

        var exception = await Assert.ThrowsAsync<StrongTypeValidationException>(
            () => context.Entities.SingleAsync(TestContext.Current.CancellationToken));

        Assert.Equal(typeof(StrongString), exception.StrongType);
        Assert.Equal(StrongString.ForbiddenValue, exception.Value);
    }
}

public sealed class ValidationNpgsqlTests(NpgsqlDatabaseFixture database)
    : ValidationTests(database), IClassFixture<NpgsqlDatabaseFixture>;

public sealed class ValidationSqlServerTests(SqlServerDatabaseFixture database)
    : ValidationTests(database), IClassFixture<SqlServerDatabaseFixture>;
