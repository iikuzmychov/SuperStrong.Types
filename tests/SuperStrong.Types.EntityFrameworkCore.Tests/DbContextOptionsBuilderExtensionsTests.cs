using Microsoft.EntityFrameworkCore;

namespace SuperStrong.Types.EntityFrameworkCore.Tests;

public sealed class DbContextOptionsBuilderExtensionsTests
{
    [Fact]
    public void UseStrongTypes_returns_the_same_builder()
    {
        var builder = new DbContextOptionsBuilder();
        var typedBuilder = new DbContextOptionsBuilder<DbContext>();

        Assert.Same(builder, builder.UseStrongTypes());
        Assert.Same(typedBuilder, typedBuilder.UseStrongTypes());
    }

    [Fact]
    public void UseStrongTypes_throws_for_null_builder()
    {
        Assert.Throws<ArgumentNullException>(() => ((DbContextOptionsBuilder)null!).UseStrongTypes());
        Assert.Throws<ArgumentNullException>(() => ((DbContextOptionsBuilder<DbContext>)null!).UseStrongTypes());
    }
}
