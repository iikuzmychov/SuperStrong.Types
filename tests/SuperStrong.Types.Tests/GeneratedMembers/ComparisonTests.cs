using System.Numerics;

namespace SuperStrong.Types.Tests.GeneratedMembers;

public abstract class ComparisonTests<TStrongType, TPrimitive, TValidPrimitiveSamples>
    where TStrongType : class, IStrongType<TStrongType, TPrimitive>, IComparable<TStrongType>
    where TPrimitive : notnull, IComparable<TPrimitive>
    where TValidPrimitiveSamples : notnull, TheoryData<TPrimitive>, new()
{
    public static TheoryData<TPrimitive, TPrimitive> PrimitivePairSamples { get; } = CreatePrimitivePairSamples();

    private static TheoryData<TPrimitive, TPrimitive> CreatePrimitivePairSamples()
    {
        var primitives = new TValidPrimitiveSamples().Select(row => row.Data).ToList();

        return new(primitives.SelectMany(_ => primitives, (left, right) => (left, right)));
    }

    [Theory]
    [MemberData(nameof(PrimitivePairSamples))]
    public void Strong_types_compare_like_their_primitives(TPrimitive leftPrimitive, TPrimitive rightPrimitive)
    {
        var left = TStrongType.From(leftPrimitive);
        var right = TStrongType.From(rightPrimitive);

        Assert.Equal(Math.Sign(leftPrimitive.CompareTo(rightPrimitive)), Math.Sign(left.CompareTo(right)));
    }

    [Theory]
    [MemberData(nameof(PrimitivePairSamples))]
    public void A_strong_type_is_greater_than_null(TPrimitive primitive, TPrimitive _)
    {
        Assert.True(TStrongType.From(primitive).CompareTo(null) > 0);
    }
}

public abstract class ComparisonOperatorsTests<TStrongType, TPrimitive, TValidPrimitiveSamples>
    : ComparisonTests<TStrongType, TPrimitive, TValidPrimitiveSamples>
    where TStrongType : class, IStrongType<TStrongType, TPrimitive>, IComparable<TStrongType>, IComparisonOperators<TStrongType, TStrongType, bool>
    where TPrimitive : notnull, IComparable<TPrimitive>, IComparisonOperators<TPrimitive, TPrimitive, bool>
    where TValidPrimitiveSamples : notnull, TheoryData<TPrimitive>, new()
{
    [Theory]
    [MemberData(nameof(PrimitivePairSamples))]
    public void Comparison_operators_behave_like_those_of_the_primitives(TPrimitive leftPrimitive, TPrimitive rightPrimitive)
    {
        var left = TStrongType.From(leftPrimitive);
        var right = TStrongType.From(rightPrimitive);

        Assert.Equal(leftPrimitive < rightPrimitive, left < right);
        Assert.Equal(leftPrimitive <= rightPrimitive, left <= right);
        Assert.Equal(leftPrimitive > rightPrimitive, left > right);
        Assert.Equal(leftPrimitive >= rightPrimitive, left >= right);
    }

    [Fact]
    public void Comparison_operators_throw_for_null()
    {
        var strongType = TStrongType.From(new TValidPrimitiveSamples().First().Data);

        Assert.Throws<ArgumentNullException>(() => strongType < null!);
        Assert.Throws<ArgumentNullException>(() => strongType <= null!);
        Assert.Throws<ArgumentNullException>(() => strongType > null!);
        Assert.Throws<ArgumentNullException>(() => strongType >= null!);
        Assert.Throws<ArgumentNullException>(() => null! < strongType);
        Assert.Throws<ArgumentNullException>(() => null! <= strongType);
        Assert.Throws<ArgumentNullException>(() => null! > strongType);
        Assert.Throws<ArgumentNullException>(() => null! >= strongType);
    }
}

// The operators are generated only for primitives that implement IComparisonOperators<,,>, which leaves out
// bool, string, Guid and the date and time types.

public sealed class BoolComparisonTests
    : ComparisonTests<StrongBool, bool, StrongBool.ValidPrimitiveSamples>;

public sealed class StringComparisonTests
    : ComparisonTests<StrongString, string, StrongString.ValidPrimitiveSamples>;

public sealed class GuidComparisonTests
    : ComparisonTests<StrongGuid, Guid, StrongGuid.ValidPrimitiveSamples>;

public sealed class DateTimeComparisonTests
    : ComparisonTests<StrongDateTime, DateTime, StrongDateTime.ValidPrimitiveSamples>;

public sealed class DateTimeOffsetComparisonTests
    : ComparisonTests<StrongDateTimeOffset, DateTimeOffset, StrongDateTimeOffset.ValidPrimitiveSamples>;

public sealed class DateOnlyComparisonTests
    : ComparisonTests<StrongDateOnly, DateOnly, StrongDateOnly.ValidPrimitiveSamples>;

public sealed class TimeOnlyComparisonTests
    : ComparisonTests<StrongTimeOnly, TimeOnly, StrongTimeOnly.ValidPrimitiveSamples>;

public sealed class TimeSpanComparisonTests
    : ComparisonTests<StrongTimeSpan, TimeSpan, StrongTimeSpan.ValidPrimitiveSamples>;

public sealed class ByteComparisonOperatorsTests
    : ComparisonOperatorsTests<StrongByte, byte, StrongByte.ValidPrimitiveSamples>;

public sealed class SByteComparisonOperatorsTests
    : ComparisonOperatorsTests<StrongSByte, sbyte, StrongSByte.ValidPrimitiveSamples>;

public sealed class ShortComparisonOperatorsTests
    : ComparisonOperatorsTests<StrongShort, short, StrongShort.ValidPrimitiveSamples>;

public sealed class UShortComparisonOperatorsTests
    : ComparisonOperatorsTests<StrongUShort, ushort, StrongUShort.ValidPrimitiveSamples>;

public sealed class IntComparisonOperatorsTests
    : ComparisonOperatorsTests<StrongInt, int, StrongInt.ValidPrimitiveSamples>;

public sealed class UIntComparisonOperatorsTests
    : ComparisonOperatorsTests<StrongUInt, uint, StrongUInt.ValidPrimitiveSamples>;

public sealed class LongComparisonOperatorsTests
    : ComparisonOperatorsTests<StrongLong, long, StrongLong.ValidPrimitiveSamples>;

public sealed class ULongComparisonOperatorsTests
    : ComparisonOperatorsTests<StrongULong, ulong, StrongULong.ValidPrimitiveSamples>;

public sealed class FloatComparisonOperatorsTests
    : ComparisonOperatorsTests<StrongFloat, float, StrongFloat.ValidPrimitiveSamples>;

public sealed class DoubleComparisonOperatorsTests
    : ComparisonOperatorsTests<StrongDouble, double, StrongDouble.ValidPrimitiveSamples>;

public sealed class DecimalComparisonOperatorsTests
    : ComparisonOperatorsTests<StrongDecimal, decimal, StrongDecimal.ValidPrimitiveSamples>;

public sealed class CharComparisonOperatorsTests
    : ComparisonOperatorsTests<StrongChar, char, StrongChar.ValidPrimitiveSamples>;
