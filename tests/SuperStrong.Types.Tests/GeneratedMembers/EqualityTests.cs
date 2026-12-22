using System.Numerics;

namespace SuperStrong.Types.Tests.GeneratedMembers;

public abstract class EqualityTests<TStrongType, TPrimitive, TValidPrimitiveSamples>
    where TStrongType : class, IStrongType<TStrongType, TPrimitive>, IEquatable<TStrongType>, IEqualityOperators<TStrongType, TStrongType, bool>
    where TPrimitive : notnull
    where TValidPrimitiveSamples : notnull, TheoryData<TPrimitive>, new()
{
    public static TheoryData<TPrimitive> ValidPrimitiveSamples { get; } = new TValidPrimitiveSamples();
    public static TheoryData<TPrimitive, TPrimitive> DistinctPrimitiveSamples { get; } = CreateDistinctPrimitiveSamples();

    private static TheoryData<TPrimitive, TPrimitive> CreateDistinctPrimitiveSamples()
    {
        var primitives = ValidPrimitiveSamples.Select(row => row.Data).ToList();

        return new(primitives.Zip(primitives.Skip(1)));
    }

    [Theory]
    [MemberData(nameof(ValidPrimitiveSamples))]
    public void Strong_types_with_the_same_primitive_are_equal(TPrimitive primitive)
    {
        var left = TStrongType.From(primitive);
        var right = TStrongType.From(primitive);

        Assert.NotSame(left, right);
        Assert.True(left.Equals(right));
        Assert.True(left.Equals((object)right));
        Assert.True(left == right);
        Assert.False(left != right);
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
    }

    [Theory]
    [MemberData(nameof(DistinctPrimitiveSamples))]
    public void Strong_types_with_different_primitives_are_not_equal(TPrimitive leftPrimitive, TPrimitive rightPrimitive)
    {
        var left = TStrongType.From(leftPrimitive);
        var right = TStrongType.From(rightPrimitive);

        Assert.False(left.Equals(right));
        Assert.False(left.Equals((object)right));
        Assert.False(left == right);
        Assert.True(left != right);
    }

    [Theory]
    [MemberData(nameof(ValidPrimitiveSamples))]
    public void A_strong_type_is_not_equal_to_null_or_its_primitive(TPrimitive primitive)
    {
        var strongType = TStrongType.From(primitive);

        Assert.False(strongType.Equals((TStrongType?)null));
        Assert.False(strongType.Equals((object?)null));
        Assert.False(strongType.Equals((object)primitive));
        Assert.False(strongType == null);
        Assert.False(null == strongType);
        Assert.True(strongType != null);
    }

    [Fact]
    public void Null_strong_types_are_equal()
    {
        TStrongType? left = null;
        TStrongType? right = null;

        Assert.True(left == right);
        Assert.False(left != right);
    }
}

public sealed partial class CustomEqualityTests
{
    [StrongType<string>]
    private sealed partial class Currency
    {
        public partial bool Equals(Currency? other)
        {
            return other is not null && string.Equals(_value, other._value, StringComparison.OrdinalIgnoreCase);
        }

        public override int GetHashCode() => _value.GetHashCode(StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Every_equality_member_uses_the_custom_implementation()
    {
        var left = Currency.From("USD");
        var right = Currency.From("usd");

        Assert.True(left.Equals(right));
        Assert.True(left.Equals((object)right));
        Assert.True(left == right);
        Assert.False(left != right);
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
    }
}

public sealed class BoolEqualityTests
    : EqualityTests<StrongBool, bool, StrongBool.ValidPrimitiveSamples>;

public sealed class ByteEqualityTests
    : EqualityTests<StrongByte, byte, StrongByte.ValidPrimitiveSamples>;

public sealed class SByteEqualityTests
    : EqualityTests<StrongSByte, sbyte, StrongSByte.ValidPrimitiveSamples>;

public sealed class ShortEqualityTests
    : EqualityTests<StrongShort, short, StrongShort.ValidPrimitiveSamples>;

public sealed class UShortEqualityTests
    : EqualityTests<StrongUShort, ushort, StrongUShort.ValidPrimitiveSamples>;

public sealed class IntEqualityTests
    : EqualityTests<StrongInt, int, StrongInt.ValidPrimitiveSamples>;

public sealed class UIntEqualityTests
    : EqualityTests<StrongUInt, uint, StrongUInt.ValidPrimitiveSamples>;

public sealed class LongEqualityTests
    : EqualityTests<StrongLong, long, StrongLong.ValidPrimitiveSamples>;

public sealed class ULongEqualityTests
    : EqualityTests<StrongULong, ulong, StrongULong.ValidPrimitiveSamples>;

public sealed class FloatEqualityTests
    : EqualityTests<StrongFloat, float, StrongFloat.ValidPrimitiveSamples>;

public sealed class DoubleEqualityTests
    : EqualityTests<StrongDouble, double, StrongDouble.ValidPrimitiveSamples>;

public sealed class DecimalEqualityTests
    : EqualityTests<StrongDecimal, decimal, StrongDecimal.ValidPrimitiveSamples>;

public sealed class StringEqualityTests
    : EqualityTests<StrongString, string, StrongString.ValidPrimitiveSamples>;

public sealed class CharEqualityTests
    : EqualityTests<StrongChar, char, StrongChar.ValidPrimitiveSamples>;

public sealed class GuidEqualityTests
    : EqualityTests<StrongGuid, Guid, StrongGuid.ValidPrimitiveSamples>;

public sealed class DateTimeEqualityTests
    : EqualityTests<StrongDateTime, DateTime, StrongDateTime.ValidPrimitiveSamples>;

public sealed class DateTimeOffsetEqualityTests
    : EqualityTests<StrongDateTimeOffset, DateTimeOffset, StrongDateTimeOffset.ValidPrimitiveSamples>;

public sealed class DateOnlyEqualityTests
    : EqualityTests<StrongDateOnly, DateOnly, StrongDateOnly.ValidPrimitiveSamples>;

public sealed class TimeOnlyEqualityTests
    : EqualityTests<StrongTimeOnly, TimeOnly, StrongTimeOnly.ValidPrimitiveSamples>;

public sealed class TimeSpanEqualityTests
    : EqualityTests<StrongTimeSpan, TimeSpan, StrongTimeSpan.ValidPrimitiveSamples>;
