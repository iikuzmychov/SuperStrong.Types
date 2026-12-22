using HotChocolate.Types;
using SuperStrong.Types.Tests;

namespace SuperStrong.Types.HotChocolate.Tests.Schema;

public sealed class AddressInput
{
    public StrongString City { get; set; } = null!;
}

public sealed class Query
{
    public int Value(StrongInt input)
    {
        return input.AsPrimitive();
    }

    public bool Exists(StrongGuid id)
    {
        return id.AsPrimitive() != Guid.Empty;
    }

    public string Describe(AddressInput input)
    {
        return input.City.AsPrimitive();
    }

    public StrongInt[] Array(StrongInt[] input)
    {
        return input;
    }

    public List<StrongInt?> NullableItems(List<StrongInt?> input)
    {
        return input;
    }

    public StrongInt? Nullable(StrongInt? input)
    {
        return input;
    }

    public IProduct? AnyProduct()
    {
        return null;
    }

    public Product? Product()
    {
        return null;
    }
}

[InterfaceType]
public interface IProduct
{
    StrongGuid Id { get; }

    IReadOnlyList<StrongString> FindTags(StrongInt limit);
}

public sealed class Product : IProduct
{
    public StrongGuid Id { get; set; } = null!;

    public IReadOnlyList<StrongString> FindTags(StrongInt limit)
    {
        return [];
    }
}

public sealed class StrongTypeSchemaTests
{
    [Theory]
    [InlineData("StrongInt", "Int")]
    [InlineData("StrongGuid", "UUID")]
    [InlineData("StrongString", "String")]
    public async Task A_strong_type_is_exposed_as_a_scalar_with_the_strong_type_directive(string scalar, string primitiveScalar)
    {
        var executor = await GraphQLTest.GetExecutorAsync<Query>(StrongTypeGraphQLRepresentation.StrongType);

        var schema = executor.Schema.ToString();

        Assert.Contains($"scalar {scalar} @strongType(primitiveType: \"{primitiveScalar}\")", schema);
    }

    [Fact]
    public async Task Lists_nullability_and_interface_fields_keep_the_strong_type()
    {
        var executor = await GraphQLTest.GetExecutorAsync<Query>(StrongTypeGraphQLRepresentation.StrongType);

        var schema = executor.Schema.ToString();

        Assert.Contains("array(input: [StrongInt!]!): [StrongInt!]!", schema);
        Assert.Contains("nullableItems(input: [StrongInt]!): [StrongInt]!", schema);
        Assert.Contains("nullable(input: StrongInt): StrongInt", schema);
        Assert.Contains("interface IProduct {\n  findTags(limit: StrongInt!): [StrongString!]!\n  id: StrongGuid!\n}", schema.ReplaceLineEndings("\n"));
    }

    [Fact]
    public async Task A_strong_type_reachable_only_through_an_input_object_is_a_scalar_not_an_object()
    {
        var executor = await GraphQLTest.GetExecutorAsync<Query>(StrongTypeGraphQLRepresentation.StrongType);

        var schema = executor.Schema.ToString();

        Assert.Contains("input AddressInput", schema);
        Assert.Contains("scalar StrongString", schema);
        Assert.DoesNotContain("type StrongString", schema);
        Assert.DoesNotContain("input StrongString", schema);
    }
}

public sealed class PrimitiveTypeSchemaTests
{
    [Fact]
    public async Task A_strong_type_is_exposed_as_its_primitive_scalar()
    {
        var executor = await GraphQLTest.GetExecutorAsync<Query>(StrongTypeGraphQLRepresentation.PrimitiveType);

        var schema = executor.Schema.ToString();

        Assert.Contains("value(input: Int!): Int!", schema);
        Assert.DoesNotContain("StrongInt", schema);
        Assert.DoesNotContain("@strongType", schema);
    }

    [Fact]
    public async Task A_Guid_strong_type_maps_to_the_UUID_scalar()
    {
        var executor = await GraphQLTest.GetExecutorAsync<Query>(StrongTypeGraphQLRepresentation.PrimitiveType);

        var schema = executor.Schema.ToString();

        Assert.Contains("exists(id: UUID!): Boolean!", schema);
        Assert.DoesNotContain("StrongGuid", schema);
    }

    [Fact]
    public async Task A_strong_type_inside_an_input_object_is_exposed_as_its_primitive_scalar()
    {
        var executor = await GraphQLTest.GetExecutorAsync<Query>(StrongTypeGraphQLRepresentation.PrimitiveType);

        var schema = executor.Schema.ToString();

        Assert.Contains("input AddressInput", schema);
        Assert.Contains("city: String!", schema);
        Assert.DoesNotContain("StrongString", schema);
    }

    [Fact]
    public async Task Lists_nullability_and_interface_fields_are_exposed_with_the_primitive_scalar()
    {
        var executor = await GraphQLTest.GetExecutorAsync<Query>(StrongTypeGraphQLRepresentation.PrimitiveType);

        var schema = executor.Schema.ToString();

        Assert.Contains("array(input: [Int!]!): [Int!]!", schema);
        Assert.Contains("nullableItems(input: [Int]!): [Int]!", schema);
        Assert.Contains("nullable(input: Int): Int", schema);
        Assert.Contains("interface IProduct {\n  findTags(limit: Int!): [String!]!\n  id: UUID!\n}", schema.ReplaceLineEndings("\n"));
    }
}
