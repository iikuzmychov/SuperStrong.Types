namespace SuperStrong.Types.Tests.GeneratedMembers;

public abstract class CreationTests<TStrongType, TPrimitive, TValidPrimitiveSamples, TInvalidPrimitiveSamples>
    where TStrongType : class, IStrongType<TStrongType, TPrimitive>
    where TPrimitive : notnull
    where TValidPrimitiveSamples : notnull, TheoryData<TPrimitive>, new()
    where TInvalidPrimitiveSamples : notnull, TheoryData<TPrimitive>, new()
{
    public static TheoryData<TPrimitive> ValidPrimitiveSamples { get; } = new TValidPrimitiveSamples();
    public static TheoryData<TPrimitive> InvalidPrimitiveSamples { get; } = new TInvalidPrimitiveSamples();

    [Theory]
    [MemberData(nameof(ValidPrimitiveSamples))]
    public void From_wraps_a_valid_primitive(TPrimitive primitive)
    {
        Assert.Equal(primitive, TStrongType.From(primitive).AsPrimitive());
    }

    [Theory]
    [MemberData(nameof(ValidPrimitiveSamples))]
    public void TryFrom_wraps_a_valid_primitive(TPrimitive primitive)
    {
        Assert.True(TStrongType.TryFrom(primitive, out var strongType));
        Assert.Equal(primitive, strongType.AsPrimitive());
    }

    [Theory(SkipTestWithoutData = true)]
    [MemberData(nameof(InvalidPrimitiveSamples))]
    public void From_throws_for_an_invalid_primitive(TPrimitive primitive)
    {
        var exception = Assert.Throws<StrongTypeValidationException>(() => TStrongType.From(primitive));

        Assert.Equal(typeof(TStrongType), exception.StrongType);
        Assert.Equal(primitive, exception.Value);
    }

    [Theory(SkipTestWithoutData = true)]
    [MemberData(nameof(InvalidPrimitiveSamples))]
    public void TryFrom_returns_false_for_an_invalid_primitive(TPrimitive primitive)
    {
        Assert.False(TStrongType.TryFrom(primitive, out var strongType));
        Assert.Null(strongType);
    }
}

public sealed class NullCreationTests
{
    [Fact]
    public void From_throws_for_null()
    {
        Assert.Throws<ArgumentNullException>(() => StrongString.From(null!));
    }

    [Fact]
    public void TryFrom_returns_false_for_null()
    {
        Assert.False(StrongString.TryFrom(null, out var strongType));
        Assert.Null(strongType);
    }
}

public sealed class BoolCreationTests
    : CreationTests<StrongBool, bool, StrongBool.ValidPrimitiveSamples, StrongBool.InvalidPrimitiveSamples>;

public sealed class ByteCreationTests
    : CreationTests<StrongByte, byte, StrongByte.ValidPrimitiveSamples, StrongByte.InvalidPrimitiveSamples>;

public sealed class SByteCreationTests
    : CreationTests<StrongSByte, sbyte, StrongSByte.ValidPrimitiveSamples, StrongSByte.InvalidPrimitiveSamples>;

public sealed class ShortCreationTests
    : CreationTests<StrongShort, short, StrongShort.ValidPrimitiveSamples, StrongShort.InvalidPrimitiveSamples>;

public sealed class UShortCreationTests
    : CreationTests<StrongUShort, ushort, StrongUShort.ValidPrimitiveSamples, StrongUShort.InvalidPrimitiveSamples>;

public sealed class IntCreationTests
    : CreationTests<StrongInt, int, StrongInt.ValidPrimitiveSamples, StrongInt.InvalidPrimitiveSamples>;

public sealed class UIntCreationTests
    : CreationTests<StrongUInt, uint, StrongUInt.ValidPrimitiveSamples, StrongUInt.InvalidPrimitiveSamples>;

public sealed class LongCreationTests
    : CreationTests<StrongLong, long, StrongLong.ValidPrimitiveSamples, StrongLong.InvalidPrimitiveSamples>;

public sealed class ULongCreationTests
    : CreationTests<StrongULong, ulong, StrongULong.ValidPrimitiveSamples, StrongULong.InvalidPrimitiveSamples>;

public sealed class FloatCreationTests
    : CreationTests<StrongFloat, float, StrongFloat.ValidPrimitiveSamples, StrongFloat.InvalidPrimitiveSamples>;

public sealed class DoubleCreationTests
    : CreationTests<StrongDouble, double, StrongDouble.ValidPrimitiveSamples, StrongDouble.InvalidPrimitiveSamples>;

public sealed class DecimalCreationTests
    : CreationTests<StrongDecimal, decimal, StrongDecimal.ValidPrimitiveSamples, StrongDecimal.InvalidPrimitiveSamples>;

public sealed class StringCreationTests
    : CreationTests<StrongString, string, StrongString.ValidPrimitiveSamples, StrongString.InvalidPrimitiveSamples>;

public sealed class CharCreationTests
    : CreationTests<StrongChar, char, StrongChar.ValidPrimitiveSamples, StrongChar.InvalidPrimitiveSamples>;

public sealed class GuidCreationTests
    : CreationTests<StrongGuid, Guid, StrongGuid.ValidPrimitiveSamples, StrongGuid.InvalidPrimitiveSamples>;

public sealed class DateTimeCreationTests
    : CreationTests<StrongDateTime, DateTime, StrongDateTime.ValidPrimitiveSamples, StrongDateTime.InvalidPrimitiveSamples>;

public sealed class DateTimeOffsetCreationTests
    : CreationTests<StrongDateTimeOffset, DateTimeOffset, StrongDateTimeOffset.ValidPrimitiveSamples, StrongDateTimeOffset.InvalidPrimitiveSamples>;

public sealed class DateOnlyCreationTests
    : CreationTests<StrongDateOnly, DateOnly, StrongDateOnly.ValidPrimitiveSamples, StrongDateOnly.InvalidPrimitiveSamples>;

public sealed class TimeOnlyCreationTests
    : CreationTests<StrongTimeOnly, TimeOnly, StrongTimeOnly.ValidPrimitiveSamples, StrongTimeOnly.InvalidPrimitiveSamples>;

public sealed class TimeSpanCreationTests
    : CreationTests<StrongTimeSpan, TimeSpan, StrongTimeSpan.ValidPrimitiveSamples, StrongTimeSpan.InvalidPrimitiveSamples>;
