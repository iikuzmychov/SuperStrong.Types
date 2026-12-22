namespace SuperStrong.Types.Tests;

public sealed partial class PartialMembersTests
{
    [StrongType<string>]
    private sealed partial class CaseInsensitiveSecret
    {
        public override partial string ToString() => "secret";

        public partial bool Equals(CaseInsensitiveSecret? other) =>
            other is not null &&
            string.Equals(_value, other._value, StringComparison.OrdinalIgnoreCase);

        public override partial int GetHashCode() => _value.GetHashCode(StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void ToString_uses_partial_implementation()
    {
        object value = CaseInsensitiveSecret.From("123456");

        Assert.Equal("secret", value.ToString());
    }

    [Fact]
    public void Equality_uses_partial_implementation()
    {
        var left = CaseInsensitiveSecret.From("USD");
        var right = CaseInsensitiveSecret.From("usd");

        Assert.True(left == right);
        Assert.True(left.Equals((object)right));
    }

    [Fact]
    public void GetHashCode_uses_partial_implementation()
    {
        object left = CaseInsensitiveSecret.From("USD");
        object right = CaseInsensitiveSecret.From("usd");

        Assert.Equal(left.GetHashCode(), right.GetHashCode());
    }
}
