namespace SuperStrong.Types.Tests;

public sealed class StrongTypeClassExtensionsTests
{
    [Fact]
    public void FromNullable_propagates_null()
    {
        Assert.Null(StrongInt.FromNullable(null));
        Assert.Null(StrongString.FromNullable(null));
    }

    [Fact]
    public void FromNullable_wraps_a_valid_primitive()
    {
        Assert.Equal(StrongInt.From(1), StrongInt.FromNullable(1));
        Assert.Equal(StrongString.From("a"), StrongString.FromNullable("a"));
    }

    [Fact]
    public void FromNullable_throws_for_an_invalid_primitive()
    {
        Assert.Throws<StrongTypeValidationException>(() => StrongInt.FromNullable(StrongInt.ForbiddenValue));
        Assert.Throws<StrongTypeValidationException>(() => StrongString.FromNullable(StrongString.ForbiddenValue));
    }

    [Fact]
    public void TryFromNullable_propagates_null()
    {
        Assert.True(StrongInt.TryFromNullable(null, out var strongInt));
        Assert.Null(strongInt);

        Assert.True(StrongString.TryFromNullable(null, out var strongString));
        Assert.Null(strongString);
    }

    [Fact]
    public void TryFromNullable_wraps_a_valid_primitive()
    {
        Assert.True(StrongInt.TryFromNullable(1, out var strongInt));
        Assert.Equal(StrongInt.From(1), strongInt);

        Assert.True(StrongString.TryFromNullable("a", out var strongString));
        Assert.Equal(StrongString.From("a"), strongString);
    }

    [Fact]
    public void TryFromNullable_returns_false_for_an_invalid_primitive()
    {
        Assert.False(StrongInt.TryFromNullable(StrongInt.ForbiddenValue, out var strongInt));
        Assert.Null(strongInt);

        Assert.False(StrongString.TryFromNullable(StrongString.ForbiddenValue, out var strongString));
        Assert.Null(strongString);
    }
}
