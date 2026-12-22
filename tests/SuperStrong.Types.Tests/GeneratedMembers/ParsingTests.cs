using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;

namespace SuperStrong.Types.Tests.GeneratedMembers;

public abstract class ParsingTests<TStrongType, TPrimitive, TValidPrimitiveSamples, TInvalidPrimitiveSamples>
    where TStrongType : class, IStrongType<TStrongType, TPrimitive>, ISpanParsable<TStrongType>
    where TPrimitive : notnull, ISpanParsable<TPrimitive>
    where TValidPrimitiveSamples : notnull, TheoryData<TPrimitive>, new()
    where TInvalidPrimitiveSamples : notnull, TheoryData<TPrimitive>, new()
{
    public static TheoryData<string> ValidTextSamples { get; } = CreateTextSamples(new TValidPrimitiveSamples());
    public static TheoryData<string> InvalidTextSamples { get; } = CreateTextSamples(new TInvalidPrimitiveSamples());

    private static TheoryData<string> CreateTextSamples(TheoryData<TPrimitive> primitiveSamples)
    {
        return new(primitiveSamples.Select(row => ToText(row.Data)));
    }

    private static string ToText(TPrimitive primitive)
    {
        // the default format of the date and time types drops the seconds
        var format = primitive is DateTime or DateTimeOffset or DateOnly or TimeOnly ? "{0:O}" : "{0}";

        return string.Format(CultureInfo.InvariantCulture, format, primitive);
    }

    // The span overloads of ISpanParsable<T> win over the string overloads of IParsable<T> on a type parameter,
    // even for a string argument, so the string overloads are only reachable through IParsable<T> itself.
    private static T ParseString<T>(string text)
        where T : IParsable<T>
    {
        return T.Parse(text, CultureInfo.InvariantCulture);
    }

    private static bool TryParseString<T>(string? text, [MaybeNullWhen(false)] out T result)
        where T : IParsable<T>
    {
        return T.TryParse(text, CultureInfo.InvariantCulture, out result);
    }

    [Theory]
    [MemberData(nameof(ValidTextSamples))]
    public void Strong_type_parses_like_its_primitive(string text)
    {
        var primitive = ParseString<TPrimitive>(text);

        Assert.Equal(primitive, ParseString<TStrongType>(text).AsPrimitive());
        Assert.Equal(primitive, TStrongType.Parse(text.AsSpan(), CultureInfo.InvariantCulture).AsPrimitive());

        Assert.True(TryParseString<TStrongType>(text, out var fromString));
        Assert.Equal(primitive, fromString.AsPrimitive());

        Assert.True(TStrongType.TryParse(text.AsSpan(), CultureInfo.InvariantCulture, out var fromSpan));
        Assert.Equal(primitive, fromSpan.AsPrimitive());
    }

    [Theory(SkipTestWithoutData = true)]
    [MemberData(nameof(InvalidTextSamples))]
    public void Strong_type_does_not_parse_from_an_invalid_primitive(string text)
    {
        Assert.Throws<StrongTypeValidationException>(() => ParseString<TStrongType>(text));
        Assert.Throws<StrongTypeValidationException>(() => TStrongType.Parse(text.AsSpan(), CultureInfo.InvariantCulture));

        Assert.False(TryParseString<TStrongType>(text, out var fromString));
        Assert.Null(fromString);

        Assert.False(TStrongType.TryParse(text.AsSpan(), CultureInfo.InvariantCulture, out var fromSpan));
        Assert.Null(fromSpan);
    }

    [Fact]
    public void Strong_type_does_not_parse_from_null()
    {
        Assert.Throws<ArgumentNullException>(() => ParseString<TStrongType>(null!));

        Assert.False(TryParseString<TStrongType>(null, out var strongType));
        Assert.Null(strongType);
    }
}

public sealed class MalformedTextParsingTests
{
    [Fact]
    public void Strong_type_does_not_parse_from_text_its_primitive_can_not_parse()
    {
        Assert.Throws<FormatException>(() => StrongInt.Parse("abc", CultureInfo.InvariantCulture));
        Assert.Throws<FormatException>(() => StrongInt.Parse("abc".AsSpan(), CultureInfo.InvariantCulture));
        Assert.Throws<FormatException>(() => StrongInt.Parse("abc"u8, CultureInfo.InvariantCulture));

        Assert.False(StrongInt.TryParse("abc", CultureInfo.InvariantCulture, out _));
        Assert.False(StrongInt.TryParse("abc".AsSpan(), CultureInfo.InvariantCulture, out _));
        Assert.False(StrongInt.TryParse("abc"u8, CultureInfo.InvariantCulture, out _));
    }

    [Fact]
    public void Parsing_honors_the_format_provider()
    {
        var culture = CultureInfo.GetCultureInfo("de-DE");

        Assert.Equal(1.5m, StrongDecimal.Parse("1,5", culture).AsPrimitive());
        Assert.Equal(1.5m, StrongDecimal.Parse("1,5".AsSpan(), culture).AsPrimitive());
        Assert.Equal(1.5m, StrongDecimal.Parse(Encoding.UTF8.GetBytes("1,5"), culture).AsPrimitive());
    }

    [Fact]
    public void Utf8_text_is_parsed_and_validated()
    {
        Assert.Equal(42, StrongInt.Parse("42"u8, CultureInfo.InvariantCulture).AsPrimitive());

        Assert.True(StrongInt.TryParse("42"u8, CultureInfo.InvariantCulture, out var strongType));
        Assert.Equal(42, strongType.AsPrimitive());

        Assert.False(StrongInt.TryParse("123456789"u8, CultureInfo.InvariantCulture, out _));
        Assert.Throws<StrongTypeValidationException>(() => StrongInt.Parse("123456789"u8, CultureInfo.InvariantCulture));
    }
}

public sealed class BoolParsingTests
    : ParsingTests<StrongBool, bool, StrongBool.ValidPrimitiveSamples, StrongBool.InvalidPrimitiveSamples>;

public sealed class ByteParsingTests
    : ParsingTests<StrongByte, byte, StrongByte.ValidPrimitiveSamples, StrongByte.InvalidPrimitiveSamples>;

public sealed class SByteParsingTests
    : ParsingTests<StrongSByte, sbyte, StrongSByte.ValidPrimitiveSamples, StrongSByte.InvalidPrimitiveSamples>;

public sealed class ShortParsingTests
    : ParsingTests<StrongShort, short, StrongShort.ValidPrimitiveSamples, StrongShort.InvalidPrimitiveSamples>;

public sealed class UShortParsingTests
    : ParsingTests<StrongUShort, ushort, StrongUShort.ValidPrimitiveSamples, StrongUShort.InvalidPrimitiveSamples>;

public sealed class IntParsingTests
    : ParsingTests<StrongInt, int, StrongInt.ValidPrimitiveSamples, StrongInt.InvalidPrimitiveSamples>;

public sealed class UIntParsingTests
    : ParsingTests<StrongUInt, uint, StrongUInt.ValidPrimitiveSamples, StrongUInt.InvalidPrimitiveSamples>;

public sealed class LongParsingTests
    : ParsingTests<StrongLong, long, StrongLong.ValidPrimitiveSamples, StrongLong.InvalidPrimitiveSamples>;

public sealed class ULongParsingTests
    : ParsingTests<StrongULong, ulong, StrongULong.ValidPrimitiveSamples, StrongULong.InvalidPrimitiveSamples>;

public sealed class FloatParsingTests
    : ParsingTests<StrongFloat, float, StrongFloat.ValidPrimitiveSamples, StrongFloat.InvalidPrimitiveSamples>;

public sealed class DoubleParsingTests
    : ParsingTests<StrongDouble, double, StrongDouble.ValidPrimitiveSamples, StrongDouble.InvalidPrimitiveSamples>;

public sealed class DecimalParsingTests
    : ParsingTests<StrongDecimal, decimal, StrongDecimal.ValidPrimitiveSamples, StrongDecimal.InvalidPrimitiveSamples>;

public sealed class StringParsingTests
    : ParsingTests<StrongString, string, StrongString.ValidPrimitiveSamples, StrongString.InvalidPrimitiveSamples>;

public sealed class CharParsingTests
    : ParsingTests<StrongChar, char, StrongChar.ValidPrimitiveSamples, StrongChar.InvalidPrimitiveSamples>;

public sealed class GuidParsingTests
    : ParsingTests<StrongGuid, Guid, StrongGuid.ValidPrimitiveSamples, StrongGuid.InvalidPrimitiveSamples>;

public sealed class DateTimeParsingTests
    : ParsingTests<StrongDateTime, DateTime, StrongDateTime.ValidPrimitiveSamples, StrongDateTime.InvalidPrimitiveSamples>;

public sealed class DateTimeOffsetParsingTests
    : ParsingTests<StrongDateTimeOffset, DateTimeOffset, StrongDateTimeOffset.ValidPrimitiveSamples, StrongDateTimeOffset.InvalidPrimitiveSamples>;

public sealed class DateOnlyParsingTests
    : ParsingTests<StrongDateOnly, DateOnly, StrongDateOnly.ValidPrimitiveSamples, StrongDateOnly.InvalidPrimitiveSamples>;

public sealed class TimeOnlyParsingTests
    : ParsingTests<StrongTimeOnly, TimeOnly, StrongTimeOnly.ValidPrimitiveSamples, StrongTimeOnly.InvalidPrimitiveSamples>;

public sealed class TimeSpanParsingTests
    : ParsingTests<StrongTimeSpan, TimeSpan, StrongTimeSpan.ValidPrimitiveSamples, StrongTimeSpan.InvalidPrimitiveSamples>;
