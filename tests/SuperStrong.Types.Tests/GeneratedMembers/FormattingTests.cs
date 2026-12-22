using System.Globalization;
using System.Text;

namespace SuperStrong.Types.Tests.GeneratedMembers;

public abstract class FormattingTests<TStrongType, TPrimitive, TValidPrimitiveSamples>
    where TStrongType : class, IStrongType<TStrongType, TPrimitive>, ISpanFormattable, IUtf8SpanFormattable
    where TPrimitive : notnull, ISpanFormattable, IUtf8SpanFormattable
    where TValidPrimitiveSamples : notnull, TheoryData<TPrimitive>, new()
{
    public static TheoryData<TPrimitive> ValidPrimitiveSamples { get; } = new TValidPrimitiveSamples();

    [Theory]
    [MemberData(nameof(ValidPrimitiveSamples))]
    public void Strong_type_formats_like_its_primitive(TPrimitive primitive)
    {
        var strongType = TStrongType.From(primitive);
        var expected = primitive.ToString(format: null, CultureInfo.InvariantCulture);

        Assert.Equal(primitive.ToString(), strongType.ToString());
        Assert.Equal(expected, strongType.ToString(format: null, CultureInfo.InvariantCulture));

        var chars = new char[512];
        Assert.True(strongType.TryFormat(chars, out var charsWritten, format: default, CultureInfo.InvariantCulture));
        Assert.Equal(expected, new string(chars, 0, charsWritten));

        var bytes = new byte[512];
        Assert.True(strongType.TryFormat(bytes, out var bytesWritten, format: default, CultureInfo.InvariantCulture));
        Assert.Equal(expected, Encoding.UTF8.GetString(bytes, 0, bytesWritten));
    }

    [Theory]
    [MemberData(nameof(ValidPrimitiveSamples))]
    public void Strong_type_does_not_format_into_a_too_short_buffer(TPrimitive primitive)
    {
        var strongType = TStrongType.From(primitive);

        Assert.False(strongType.TryFormat(Span<char>.Empty, out _, format: default, CultureInfo.InvariantCulture));
        Assert.False(strongType.TryFormat(Span<byte>.Empty, out _, format: default, CultureInfo.InvariantCulture));
    }
}

public sealed partial class FormatStringTests
{
    [StrongType<string>]
    private sealed partial class Password
    {
        public override string ToString() => "secret";
    }

    [Fact]
    public void Formatting_honors_the_format_and_the_provider()
    {
        var strongType = StrongDecimal.From(1234.5m);

        Assert.Equal("1.234,50", strongType.ToString("N2", CultureInfo.GetCultureInfo("de-DE")));
        Assert.Equal("1,234.50", string.Create(CultureInfo.InvariantCulture, $"{strongType:N2}"));
    }

    [Fact]
    public void ToString_returns_the_primitive_when_it_is_not_formattable()
    {
        Assert.Equal("hello", StrongString.From("hello").ToString());
        Assert.Equal("True", StrongBool.From(true).ToString());
    }

    [Fact]
    public void ToString_uses_the_custom_implementation()
    {
        Assert.Equal("secret", Password.From("123456").ToString());
    }
}

// bool and string are not formattable, so their strong types are not either

public sealed class ByteFormattingTests
    : FormattingTests<StrongByte, byte, StrongByte.ValidPrimitiveSamples>;

public sealed class SByteFormattingTests
    : FormattingTests<StrongSByte, sbyte, StrongSByte.ValidPrimitiveSamples>;

public sealed class ShortFormattingTests
    : FormattingTests<StrongShort, short, StrongShort.ValidPrimitiveSamples>;

public sealed class UShortFormattingTests
    : FormattingTests<StrongUShort, ushort, StrongUShort.ValidPrimitiveSamples>;

public sealed class IntFormattingTests
    : FormattingTests<StrongInt, int, StrongInt.ValidPrimitiveSamples>;

public sealed class UIntFormattingTests
    : FormattingTests<StrongUInt, uint, StrongUInt.ValidPrimitiveSamples>;

public sealed class LongFormattingTests
    : FormattingTests<StrongLong, long, StrongLong.ValidPrimitiveSamples>;

public sealed class ULongFormattingTests
    : FormattingTests<StrongULong, ulong, StrongULong.ValidPrimitiveSamples>;

public sealed class FloatFormattingTests
    : FormattingTests<StrongFloat, float, StrongFloat.ValidPrimitiveSamples>;

public sealed class DoubleFormattingTests
    : FormattingTests<StrongDouble, double, StrongDouble.ValidPrimitiveSamples>;

public sealed class DecimalFormattingTests
    : FormattingTests<StrongDecimal, decimal, StrongDecimal.ValidPrimitiveSamples>;

public sealed class CharFormattingTests
    : FormattingTests<StrongChar, char, StrongChar.ValidPrimitiveSamples>;

public sealed class GuidFormattingTests
    : FormattingTests<StrongGuid, Guid, StrongGuid.ValidPrimitiveSamples>;

public sealed class DateTimeFormattingTests
    : FormattingTests<StrongDateTime, DateTime, StrongDateTime.ValidPrimitiveSamples>;

public sealed class DateTimeOffsetFormattingTests
    : FormattingTests<StrongDateTimeOffset, DateTimeOffset, StrongDateTimeOffset.ValidPrimitiveSamples>;

public sealed class DateOnlyFormattingTests
    : FormattingTests<StrongDateOnly, DateOnly, StrongDateOnly.ValidPrimitiveSamples>;

public sealed class TimeOnlyFormattingTests
    : FormattingTests<StrongTimeOnly, TimeOnly, StrongTimeOnly.ValidPrimitiveSamples>;

public sealed class TimeSpanFormattingTests
    : FormattingTests<StrongTimeSpan, TimeSpan, StrongTimeSpan.ValidPrimitiveSamples>;
