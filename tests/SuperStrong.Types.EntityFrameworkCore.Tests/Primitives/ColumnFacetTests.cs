using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SuperStrong.Types.Tests;

namespace SuperStrong.Types.EntityFrameworkCore.Tests.Primitives;

// Only the model is inspected, so no database is needed.
public abstract class ColumnFacetTests
{
    private sealed class Entity
    {
        public int Id { get; set; }
        public StrongString StrongText { get; set; } = null!;
        public string Text { get; set; } = null!;
        public StrongDecimal StrongNumber { get; set; } = null!;
        public decimal Number { get; set; }
    }

    private sealed class Context(DbContextOptions options, Action<PropertyBuilder> configure, bool isIndexed) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Entity>(entity =>
            {
                configure(entity.Property(item => item.StrongText));
                configure(entity.Property(item => item.Text));
                configure(entity.Property(item => item.StrongNumber));
                configure(entity.Property(item => item.Number));

                if (isIndexed)
                {
                    entity.HasIndex(item => item.StrongText);
                    entity.HasIndex(item => item.Text);
                }
            });
        }
    }

    protected abstract void UseProvider(DbContextOptionsBuilder builder);

    [Fact]
    public void Default_column_type_matches_the_primitive() => AssertSameColumnTypes(_ => { });

    [Fact]
    public void Indexed_column_type_matches_the_primitive() => AssertSameColumnTypes(_ => { }, isIndexed: true);

    [Fact]
    public void Max_length_applies_like_to_the_primitive() => AssertSameColumnTypes(property => property.HasMaxLength(32));

    [Fact]
    public void Fixed_length_applies_like_to_the_primitive()
    {
        AssertSameColumnTypes(property => property.HasMaxLength(32).IsFixedLength());
    }

    [Fact]
    public void Unicode_applies_like_to_the_primitive() => AssertSameColumnTypes(property => property.IsUnicode(false));

    [Fact]
    public void Precision_and_scale_apply_like_to_the_primitive()
    {
        AssertSameColumnTypes(property => property.HasPrecision(10, 4));
    }

    private void AssertSameColumnTypes(Action<PropertyBuilder> configure, bool isIndexed = false)
    {
        var builder = new DbContextOptionsBuilder()
            .UseStrongTypes()
            // every test configures the same context type differently
            .EnableServiceProviderCaching(false);

        UseProvider(builder);

        using var context = new Context(builder.Options, configure, isIndexed);
        var entityType = context.Model.FindEntityType(typeof(Entity))!;

        Assert.Equal(GetColumnType(nameof(Entity.Text)), GetColumnType(nameof(Entity.StrongText)));
        Assert.Equal(GetColumnType(nameof(Entity.Number)), GetColumnType(nameof(Entity.StrongNumber)));

        string GetColumnType(string propertyName) => entityType.FindProperty(propertyName)!.GetColumnType();
    }
}

public sealed class ColumnFacetNpgsqlTests : ColumnFacetTests
{
    protected override void UseProvider(DbContextOptionsBuilder builder) => builder.UseNpgsql();
}

public sealed class ColumnFacetSqlServerTests : ColumnFacetTests
{
    protected override void UseProvider(DbContextOptionsBuilder builder) => builder.UseSqlServer();
}
