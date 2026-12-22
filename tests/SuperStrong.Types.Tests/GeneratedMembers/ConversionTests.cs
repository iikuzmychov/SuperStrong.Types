using System.Globalization;

namespace SuperStrong.Types.Tests.GeneratedMembers;

public sealed class ConversionTests
{
    [Fact]
    public void Numeric_strong_type_converts_to_every_number_like_its_primitive()
    {
        IConvertible strongType = StrongInt.From(65);
        var provider = CultureInfo.InvariantCulture;

        Assert.Equal(TypeCode.Int32, strongType.GetTypeCode());
        Assert.True(strongType.ToBoolean(provider));
        Assert.Equal((byte)65, strongType.ToByte(provider));
        Assert.Equal('A', strongType.ToChar(provider));
        Assert.Equal(65m, strongType.ToDecimal(provider));
        Assert.Equal(65d, strongType.ToDouble(provider));
        Assert.Equal((short)65, strongType.ToInt16(provider));
        Assert.Equal(65, strongType.ToInt32(provider));
        Assert.Equal(65L, strongType.ToInt64(provider));
        Assert.Equal((sbyte)65, strongType.ToSByte(provider));
        Assert.Equal(65f, strongType.ToSingle(provider));
        Assert.Equal("65", strongType.ToString(provider));
        Assert.Equal((ushort)65, strongType.ToUInt16(provider));
        Assert.Equal(65u, strongType.ToUInt32(provider));
        Assert.Equal(65ul, strongType.ToUInt64(provider));
        Assert.Equal(65L, strongType.ToType(typeof(long), provider));
    }

    [Fact]
    public void DateTime_strong_type_converts_to_DateTime()
    {
        var primitive = new DateTime(2024, 1, 2, 3, 4, 5);
        IConvertible strongType = StrongDateTime.From(primitive);

        Assert.Equal(primitive, strongType.ToDateTime(CultureInfo.InvariantCulture));
    }

    [Fact]
    public void Strong_type_throws_for_a_conversion_its_primitive_does_not_support()
    {
        IConvertible strongType = StrongInt.From(65);

        Assert.Throws<InvalidCastException>(() => strongType.ToDateTime(CultureInfo.InvariantCulture));
    }

    [Fact]
    public void Strong_type_is_not_convertible_when_its_primitive_is_not()
    {
        Assert.IsNotAssignableFrom<IConvertible>(StrongGuid.From(Guid.Empty));
    }
}
