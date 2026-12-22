using Newtonsoft.Json;
using SuperStrong.Types.NewtonsoftJson;
using System.Collections.Concurrent;
using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Collections.ObjectModel;

namespace SuperStrong.Types.Tests.Converters;

public abstract class NewtonsoftJsonStrongTypeTests<TStrongType, TPrimitive, TValidPrimitiveSamples, TInvalidPrimitiveSamples>
    where TStrongType : class, IStrongType<TStrongType, TPrimitive>
    where TPrimitive : notnull
    where TValidPrimitiveSamples : notnull, TheoryData<TPrimitive>, new()
    where TInvalidPrimitiveSamples : notnull, TheoryData<TPrimitive>, new()
{
    private static readonly JsonSerializerSettings _settings = CreateSettings();

    public static TheoryData<TPrimitive> ValidPrimitiveSamples { get; } = new TValidPrimitiveSamples();
    public static TheoryData<TPrimitive> InvalidPrimitiveSamples { get; } = new TInvalidPrimitiveSamples();
    public static TheoryData<TStrongType> StrongTypeSamples { get; } = CreateStrongTypeSamples();
    public static TheoryData<string> ValidJsonSamples { get; } = CreateJsonSamples(ValidPrimitiveSamples);
    public static TheoryData<string> InvalidJsonSamples { get; } = CreateJsonSamples(InvalidPrimitiveSamples);
    public static TheoryData<string> InvalidDictionaryJsonSamples { get; } = CreateDictionaryJsonSamples(InvalidPrimitiveSamples);
    public static TheoryData<string> DictionaryValueJsonSamples { get; } = CreateDictionaryValueJsonSamples();
    public static TheoryData<Type> StrongTypeKeyDictionaryTypeSamples { get; } = CreateDictionaryTypeSamples(typeof(TStrongType), typeof(object));
    public static TheoryData<Type> PrimitiveKeyDictionaryTypeSamples { get; } = CreateDictionaryTypeSamples(typeof(TPrimitive), typeof(object));
    public static TheoryData<Type> StrongTypeValueDictionaryTypeSamples { get; } = CreateDictionaryTypeSamples(typeof(object), typeof(TStrongType));
    public static TheoryData<Type, Type, string> DictionaryDeserializationSamples { get; } = CreateDictionaryDeserializationSamples();
    public static TheoryData<Type, Type, TStrongType> StrongTypeKeyDictionarySerializationSamples { get; } = CreateDictionarySerializationSamples(typeof(TPrimitive), typeof(object), typeof(TStrongType), typeof(object));
    public static TheoryData<Type, Type, TStrongType> StrongTypeValueDictionarySerializationSamples { get; } = CreateDictionarySerializationSamples(typeof(object), typeof(TPrimitive), typeof(object), typeof(TStrongType));

    private static JsonSerializerSettings CreateSettings()
    {
        return new JsonSerializerSettings
        {
            FloatParseHandling = typeof(TPrimitive) == typeof(decimal)
                ? FloatParseHandling.Decimal
                : default,
            Converters =
            {
                new JsonStrongTypeConverter(),
                new JsonStrongTypeDictionaryConverter()
            },
        };
    }

    private static TheoryData<TStrongType> CreateStrongTypeSamples()
    {
        return new(ValidPrimitiveSamples.Select(primitive => TStrongType.From(primitive)));
    }

    private static TheoryData<string> CreateJsonSamples(TheoryData<TPrimitive> primitiveSamples)
    {
        return new(primitiveSamples.Select(primitive => JsonConvert.SerializeObject((TPrimitive)primitive)));
    }

    private static TheoryData<string> CreateDictionaryJsonSamples(TheoryData<TPrimitive> primitiveSamples)
    {
        return new(
            primitiveSamples.Select(primitive =>
                JsonConvert.SerializeObject(
                    new Dictionary<TPrimitive, object> { [(TPrimitive)primitive] = "value" })));
    }

    private static TheoryData<string> CreateDictionaryValueJsonSamples()
    {
        return new(
            ValidPrimitiveSamples.Select(primitive =>
                JsonConvert.SerializeObject(
                    new Dictionary<string, TPrimitive> { ["key"] = (TPrimitive)primitive })));
    }

    private static Type[] CreateDictionaryTypeDefinitions()
    {
        return
        [
            typeof(Dictionary<,>),
            typeof(IDictionary<,>),
            typeof(SortedDictionary<,>),
            typeof(ConcurrentDictionary<,>),
            typeof(ReadOnlyDictionary<,>),
            typeof(IReadOnlyDictionary<,>),
            typeof(ImmutableDictionary<,>),
            typeof(ImmutableSortedDictionary<,>),
            typeof(IImmutableDictionary<,>),
            typeof(FrozenDictionary<,>),
        ];
    }

    private static TheoryData<Type> CreateDictionaryTypeSamples(Type keyType, Type valueType)
    {
        return new(CreateDictionaryTypeDefinitions().Select(definition => definition.MakeGenericType(keyType, valueType)));
    }

    private static TheoryData<Type, Type, string> CreateDictionaryDeserializationSamples()
    {
        var data = new TheoryData<Type, Type, string>();

        // Newtonsoft cannot materialize a primitive-keyed FrozenDictionary, so the primitive
        // reference stays a plain Dictionary; it only supplies the expected entry.
        var primitiveDictionaryType = typeof(Dictionary<TPrimitive, object>);

        var jsons = ValidPrimitiveSamples.Select(primitive =>
            JsonConvert.SerializeObject(
                new Dictionary<TPrimitive, object> { [(TPrimitive)primitive] = "value" }));

        foreach (var json in jsons)
        {
            foreach (var definition in CreateDictionaryTypeDefinitions())
            {
                var strongDictionaryType = definition.MakeGenericType(typeof(TStrongType), typeof(object));

                data.Add(primitiveDictionaryType, strongDictionaryType, json);
            }
        }

        return data;
    }

    private static TheoryData<Type, Type, TStrongType> CreateDictionarySerializationSamples(
        Type primitiveKeyType,
        Type primitiveValueType,
        Type strongTypeKeyType,
        Type strongTypeValueType)
    {
        var data = new TheoryData<Type, Type, TStrongType>();

        foreach (var definition in CreateDictionaryTypeDefinitions())
        {
            var primitiveDictionaryType = definition.MakeGenericType(primitiveKeyType, primitiveValueType);
            var strongDictionaryType = definition.MakeGenericType(strongTypeKeyType, strongTypeValueType);

            foreach (var strongTypeRow in StrongTypeSamples)
            {
                data.Add(primitiveDictionaryType, strongDictionaryType, strongTypeRow.Data);
            }
        }

        return data;
    }

    private static object CreateSingleEntryDictionary<TKey, TValue>(Type dictionaryType, TKey key, TValue value)
        where TKey : notnull
    {
        var dictionary = new Dictionary<TKey, TValue>
        {
            [key] = value
        };

        var definition = dictionaryType.GetGenericTypeDefinition();

        if (definition == typeof(ImmutableDictionary<,>) || definition == typeof(IImmutableDictionary<,>))
        {
            return dictionary.ToImmutableDictionary();
        }

        if (definition == typeof(ImmutableSortedDictionary<,>))
        {
            return dictionary.ToImmutableSortedDictionary();
        }

        if (definition == typeof(FrozenDictionary<,>))
        {
            return dictionary.ToFrozenDictionary();
        }

        if (definition == typeof(SortedDictionary<,>))
        {
            return new SortedDictionary<TKey, TValue>(dictionary);
        }

        if (definition == typeof(ConcurrentDictionary<,>))
        {
            return new ConcurrentDictionary<TKey, TValue>(dictionary);
        }

        if (definition == typeof(ReadOnlyDictionary<,>))
        {
            return new ReadOnlyDictionary<TKey, TValue>(dictionary);
        }

        return dictionary;
    }

    [Fact]
    public void Value_converter_can_convert_strong_type()
    {
        var converter = new JsonStrongTypeConverter();

        Assert.True(converter.CanConvert(typeof(TStrongType)));
    }

    [Fact]
    public void Value_converter_can_not_convert_primitive()
    {
        var converter = new JsonStrongTypeConverter();

        Assert.False(converter.CanConvert(typeof(TPrimitive)));
    }

    [Theory]
    [MemberData(nameof(StrongTypeKeyDictionaryTypeSamples))]
    public void Dictionary_converter_can_convert_dictionary_with_strong_type_key(Type dictionaryType)
    {
        var converter = new JsonStrongTypeDictionaryConverter();

        Assert.True(converter.CanConvert(dictionaryType));
    }

    [Theory]
    [MemberData(nameof(PrimitiveKeyDictionaryTypeSamples))]
    public void Dictionary_converter_can_not_convert_dictionary_with_primitive_key(Type dictionaryType)
    {
        var converter = new JsonStrongTypeDictionaryConverter();

        Assert.False(converter.CanConvert(dictionaryType));
    }

    [Theory]
    [MemberData(nameof(StrongTypeValueDictionaryTypeSamples))]
    public void Dictionary_converter_can_not_convert_dictionary_with_strong_type_value(Type dictionaryType)
    {
        var converter = new JsonStrongTypeDictionaryConverter();

        Assert.False(converter.CanConvert(dictionaryType));
    }

    [Fact]
    public void Dictionary_converter_can_not_convert_non_dictionary()
    {
        var converter = new JsonStrongTypeDictionaryConverter();

        Assert.False(converter.CanConvert(typeof(TStrongType)));
        Assert.False(converter.CanConvert(typeof(TPrimitive)));
    }

    [Fact]
    public void Null_strong_type_serializes_to_null()
    {
        Assert.Equal("null", JsonConvert.SerializeObject((TStrongType?)null, _settings));
    }

    [Fact]
    public void Null_strong_type_deserializes_from_null()
    {
        Assert.Null(JsonConvert.DeserializeObject<TStrongType>("null", _settings));
    }

    [Theory]
    [MemberData(nameof(StrongTypeSamples))]
    public void Strong_type_serializes_like_its_primitive(TStrongType strongType)
    {
        var primitiveJson = JsonConvert.SerializeObject(strongType.AsPrimitive(), _settings);
        var strongTypeJson = JsonConvert.SerializeObject(strongType, _settings);

        Assert.Equal(primitiveJson, strongTypeJson);
    }

    [Theory]
    [MemberData(nameof(ValidJsonSamples))]
    public void Strong_type_deserializes_like_its_primitive(string json)
    {
        var primitive = JsonConvert.DeserializeObject<TPrimitive>(json, _settings);
        var strongType = JsonConvert.DeserializeObject<TStrongType>(json, _settings)!;

        Assert.Equal(primitive, strongType.AsPrimitive());
    }

    [Theory(SkipTestWithoutData = true)]
    [MemberData(nameof(InvalidJsonSamples))]
    public void Strong_type_does_not_deserialize_from_an_invalid_primitive(string json)
    {
        var primitive = JsonConvert.DeserializeObject<TPrimitive>(json, _settings);

        var exception = Assert.Throws<JsonSerializationException>(
            () => JsonConvert.DeserializeObject<TStrongType>(json, _settings));

        var validationException = Assert.IsType<StrongTypeValidationException>(exception.InnerException);
        Assert.Equal(typeof(TStrongType), validationException.StrongType);
        Assert.Equal(primitive, validationException.Value);
        Assert.Equal(validationException.Message, exception.Message);
    }

    [Theory(SkipTestWithoutData = true)]
    [MemberData(nameof(InvalidDictionaryJsonSamples))]
    public void Strong_type_does_not_deserialize_from_an_invalid_dictionary_key(string json)
    {
        var primitiveKeysDictionaryEntry = Assert.Single(
            JsonConvert.DeserializeObject<Dictionary<TPrimitive, object>>(json, _settings)!);

        var exception = Assert.Throws<JsonSerializationException>(
            () => JsonConvert.DeserializeObject<Dictionary<TStrongType, object>>(json, _settings));

        var validationException = Assert.IsType<StrongTypeValidationException>(exception.InnerException);
        Assert.Equal(typeof(TStrongType), validationException.StrongType);
        Assert.Equal(primitiveKeysDictionaryEntry.Key, validationException.Value);
    }

    [Theory]
    [MemberData(nameof(StrongTypeKeyDictionarySerializationSamples))]
    public void Strong_type_serializes_as_dictionary_key_like_its_primitive(
        Type primitiveKeysDictionaryType,
        Type strongTypeKeysDictionaryType,
        TStrongType strongType)
    {
        var primitiveKeysDictionary = CreateSingleEntryDictionary<TPrimitive, object>(
            primitiveKeysDictionaryType, strongType.AsPrimitive(), "value");

        var strongTypeKeysDictionary = CreateSingleEntryDictionary<TStrongType, object>(
            strongTypeKeysDictionaryType, strongType, "value");

        var primitiveKeysDictionaryJson = JsonConvert.SerializeObject(primitiveKeysDictionary, _settings);
        var strongTypeKeysDictionaryJson = JsonConvert.SerializeObject(strongTypeKeysDictionary, _settings);

        Assert.Equal(primitiveKeysDictionaryJson, strongTypeKeysDictionaryJson);
    }

    [Theory]
    [MemberData(nameof(DictionaryDeserializationSamples))]
    public void Strong_type_deserializes_as_dictionary_key_like_its_primitive(
        Type primitiveKeysDictionaryType,
        Type strongTypeKeysDictionaryType,
        string json)
    {
        var primitiveKeysDictionary = (IEnumerable<KeyValuePair<TPrimitive, object>>)JsonConvert.DeserializeObject(
            json,
            primitiveKeysDictionaryType,
            _settings)!;

        var strongTypeKeysDictionary = (IEnumerable<KeyValuePair<TStrongType, object>>)JsonConvert.DeserializeObject(
            json,
            strongTypeKeysDictionaryType,
            _settings)!;

        Assert.IsAssignableFrom(primitiveKeysDictionaryType, primitiveKeysDictionary);
        Assert.IsAssignableFrom(strongTypeKeysDictionaryType, strongTypeKeysDictionary);

        var primitiveKeysDictionaryEntry = Assert.Single(primitiveKeysDictionary);
        var strongTypeKeysDictionaryEntry = Assert.Single(strongTypeKeysDictionary);

        Assert.Equal(primitiveKeysDictionaryEntry.Key, strongTypeKeysDictionaryEntry.Key.AsPrimitive());
        Assert.Equal(primitiveKeysDictionaryEntry.Value, strongTypeKeysDictionaryEntry.Value);
    }

    [Theory]
    [MemberData(nameof(StrongTypeValueDictionarySerializationSamples))]
    public void Strong_type_serializes_as_dictionary_value_like_its_primitive(
        Type primitiveValuesDictionaryType,
        Type strongTypeValuesDictionaryType,
        TStrongType strongType)
    {
        var primitiveValuesDictionary = CreateSingleEntryDictionary<object, TPrimitive>(
            primitiveValuesDictionaryType, "key", strongType.AsPrimitive());

        var strongTypeValuesDictionary = CreateSingleEntryDictionary<object, TStrongType>(
            strongTypeValuesDictionaryType, "key", strongType);

        var primitiveValuesDictionaryJson = JsonConvert.SerializeObject(primitiveValuesDictionary, _settings);
        var strongTypeValuesDictionaryJson = JsonConvert.SerializeObject(strongTypeValuesDictionary, _settings);

        Assert.Equal(primitiveValuesDictionaryJson, strongTypeValuesDictionaryJson);
    }

    [Theory]
    [MemberData(nameof(DictionaryValueJsonSamples))]
    public void Strong_type_deserializes_as_dictionary_value_like_its_primitive(string json)
    {
        var primitiveValuesDictionaryEntry = Assert.Single(
            JsonConvert.DeserializeObject<Dictionary<string, TPrimitive>>(json, _settings)!);

        var strongTypeValuesDictionaryEntry = Assert.Single(
            JsonConvert.DeserializeObject<Dictionary<string, TStrongType>>(json, _settings)!);

        Assert.Equal(primitiveValuesDictionaryEntry.Value, strongTypeValuesDictionaryEntry.Value.AsPrimitive());
    }
}

public sealed class NewtonsoftJsonStrongTypeDictionaryTests
{
    private static readonly JsonSerializerSettings _settings = new()
    {
        Converters = { new JsonStrongTypeConverter(), new JsonStrongTypeDictionaryConverter() },
    };

    public sealed class CustomDictionary : Dictionary<StrongInt, string>;

    public sealed class UnsupportedDictionary(int capacity) : Dictionary<StrongInt, string>(capacity);

    [Fact]
    public void Null_dictionary_deserializes_from_null()
    {
        Assert.Null(JsonConvert.DeserializeObject<Dictionary<StrongInt, string>>("null", _settings));
    }

    [Fact]
    public void Custom_dictionary_type_round_trips()
    {
        var dictionary = new CustomDictionary { [StrongInt.From(1)] = "a", [StrongInt.From(2)] = "b" };

        var json = JsonConvert.SerializeObject(dictionary, _settings);
        var deserialized = JsonConvert.DeserializeObject<CustomDictionary>(json, _settings);

        Assert.Equal("""{"1":"a","2":"b"}""", json);
        Assert.Equal(dictionary, Assert.IsType<CustomDictionary>(deserialized));
    }

    [Fact]
    public void Dictionary_type_that_can_not_be_created_is_rejected()
    {
        var exception = Assert.Throws<JsonSerializationException>(
            () => JsonConvert.DeserializeObject<UnsupportedDictionary>("""{"1":"a"}""", _settings));

        Assert.Equal($"Cannot create an instance of dictionary type '{typeof(UnsupportedDictionary)}'.", exception.Message);
    }
}

public sealed class BoolNewtonsoftJsonStrongTypeTests
    : NewtonsoftJsonStrongTypeTests<StrongBool, bool, StrongBool.ValidPrimitiveSamples, StrongBool.InvalidPrimitiveSamples>;

public sealed class ByteNewtonsoftJsonStrongTypeTests
    : NewtonsoftJsonStrongTypeTests<StrongByte, byte, StrongByte.ValidPrimitiveSamples, StrongByte.InvalidPrimitiveSamples>;

public sealed class SByteNewtonsoftJsonStrongTypeTests
    : NewtonsoftJsonStrongTypeTests<StrongSByte, sbyte, StrongSByte.ValidPrimitiveSamples, StrongSByte.InvalidPrimitiveSamples>;

public sealed class ShortNewtonsoftJsonStrongTypeTests
    : NewtonsoftJsonStrongTypeTests<StrongShort, short, StrongShort.ValidPrimitiveSamples, StrongShort.InvalidPrimitiveSamples>;

public sealed class UShortNewtonsoftJsonStrongTypeTests
    : NewtonsoftJsonStrongTypeTests<StrongUShort, ushort, StrongUShort.ValidPrimitiveSamples, StrongUShort.InvalidPrimitiveSamples>;

public sealed class IntNewtonsoftJsonStrongTypeTests
    : NewtonsoftJsonStrongTypeTests<StrongInt, int, StrongInt.ValidPrimitiveSamples, StrongInt.InvalidPrimitiveSamples>;

public sealed class UIntNewtonsoftJsonStrongTypeTests
    : NewtonsoftJsonStrongTypeTests<StrongUInt, uint, StrongUInt.ValidPrimitiveSamples, StrongUInt.InvalidPrimitiveSamples>;

public sealed class LongNewtonsoftJsonStrongTypeTests
    : NewtonsoftJsonStrongTypeTests<StrongLong, long, StrongLong.ValidPrimitiveSamples, StrongLong.InvalidPrimitiveSamples>;

public sealed class ULongNewtonsoftJsonStrongTypeTests
    : NewtonsoftJsonStrongTypeTests<StrongULong, ulong, StrongULong.ValidPrimitiveSamples, StrongULong.InvalidPrimitiveSamples>;

public sealed class FloatNewtonsoftJsonStrongTypeTests
    : NewtonsoftJsonStrongTypeTests<StrongFloat, float, StrongFloat.ValidPrimitiveSamples, StrongFloat.InvalidPrimitiveSamples>;

public sealed class DoubleNewtonsoftJsonStrongTypeTests
    : NewtonsoftJsonStrongTypeTests<StrongDouble, double, StrongDouble.ValidPrimitiveSamples, StrongDouble.InvalidPrimitiveSamples>;

public sealed class DecimalNewtonsoftJsonStrongTypeTests
    : NewtonsoftJsonStrongTypeTests<StrongDecimal, decimal, StrongDecimal.ValidPrimitiveSamples, StrongDecimal.InvalidPrimitiveSamples>;

public sealed class StringNewtonsoftJsonStrongTypeTests
    : NewtonsoftJsonStrongTypeTests<StrongString, string, StrongString.ValidPrimitiveSamples, StrongString.InvalidPrimitiveSamples>;

public sealed class CharNewtonsoftJsonStrongTypeTests
    : NewtonsoftJsonStrongTypeTests<StrongChar, char, StrongChar.ValidPrimitiveSamples, StrongChar.InvalidPrimitiveSamples>;

public sealed class GuidNewtonsoftJsonStrongTypeTests
    : NewtonsoftJsonStrongTypeTests<StrongGuid, Guid, StrongGuid.ValidPrimitiveSamples, StrongGuid.InvalidPrimitiveSamples>;

public sealed class DateTimeNewtonsoftJsonStrongTypeTests
    : NewtonsoftJsonStrongTypeTests<StrongDateTime, DateTime, StrongDateTime.ValidPrimitiveSamples, StrongDateTime.InvalidPrimitiveSamples>;

public sealed class DateTimeOffsetNewtonsoftJsonStrongTypeTests
    : NewtonsoftJsonStrongTypeTests<StrongDateTimeOffset, DateTimeOffset, StrongDateTimeOffset.ValidPrimitiveSamples, StrongDateTimeOffset.InvalidPrimitiveSamples>;

public sealed class DateOnlyNewtonsoftJsonStrongTypeTests
    : NewtonsoftJsonStrongTypeTests<StrongDateOnly, DateOnly, StrongDateOnly.ValidPrimitiveSamples, StrongDateOnly.InvalidPrimitiveSamples>;

public sealed class TimeOnlyNewtonsoftJsonStrongTypeTests
    : NewtonsoftJsonStrongTypeTests<StrongTimeOnly, TimeOnly, StrongTimeOnly.ValidPrimitiveSamples, StrongTimeOnly.InvalidPrimitiveSamples>;

public sealed class TimeSpanNewtonsoftJsonStrongTypeTests
    : NewtonsoftJsonStrongTypeTests<StrongTimeSpan, TimeSpan, StrongTimeSpan.ValidPrimitiveSamples, StrongTimeSpan.InvalidPrimitiveSamples>;
