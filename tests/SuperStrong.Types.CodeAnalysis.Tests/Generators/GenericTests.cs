using SuperStrong.Types.CodeAnalysis.Generators;

namespace SuperStrong.Types.CodeAnalysis.Tests.Generators;

public sealed class GenericTests
{
    [Fact]
    public Task Emits_embedded_strong_type_attributes()
    {
        var driver = SourceGeneratorDriver.Run(new StrongTypeGenerator(), string.Empty);

        return Verify(driver).IgnoreGeneratedResult(source => !SourceGeneratorDriver.IsPostInitializationSource(source));
    }

    [Theory]
    [InlineData("bool")]
    [InlineData("byte")]
    [InlineData("sbyte")]
    [InlineData("short")]
    [InlineData("ushort")]
    [InlineData("int")]
    [InlineData("uint")]
    [InlineData("long")]
    [InlineData("ulong")]
    [InlineData("decimal")]
    [InlineData("double")]
    [InlineData("float")]
    [InlineData("char")]
    [InlineData("string")]
    [InlineData("Guid")]
    [InlineData("DateTime")]
    [InlineData("DateTimeOffset")]
    [InlineData("DateOnly")]
    [InlineData("TimeOnly")]
    [InlineData("TimeSpan")]
    public Task Generates_strong_type(string primitive)
    {
        var source = $$"""
            using System;
            using SuperStrong.Types;

            namespace Sample;

            [StrongType<{{primitive}}>]
            public sealed partial class TestStrongType;
            """;

        return VerifyGeneratedSource(source).UseParameters(primitive);
    }

    [Theory]
    [InlineData("class")]
    [InlineData("struct")]
    [InlineData("record")]
    [InlineData("record struct")]
    [InlineData("interface")]
    public Task Generates_correct_keyword_for_nested_strong_type(string ancestorKeyword)
    {
        var source = $$"""
            using SuperStrong.Types;

            namespace Sample;

            public partial {{ancestorKeyword}} Container
            {
                [StrongType<int>]
                public sealed partial class TestStrongType;
            }
            """;

        return VerifyGeneratedSource(source).UseParameters(ancestorKeyword.Replace(' ', '_'));
    }

    [Fact]
    public Task Strong_type_with_template_uses_template_definition()
    {
        var source = """
            using SuperStrong.Types;

            namespace Sample;

            public sealed class TestTemplate : IStrongTypeTemplate<int>
            {
                public static StrongTypeDefinition<int> Define() => StrongType.Define<int>();
            }

            [StrongType<int, TestTemplate>]
            public sealed partial class TestStrongType;
            """;

        return VerifyGeneratedSource(source);
    }

    [Fact]
    public Task Uses_explicitly_implemented_Define()
    {
        var source = """
            using SuperStrong.Types;

            namespace Sample;

            [StrongType<int>]
            public sealed partial class TestStrongType
            {
                static StrongTypeDefinition<int> IStrongType<TestStrongType, int>.Define() => StrongType.Define<int>();
            }
            """;

        return VerifyGeneratedSource(source);
    }

    [Fact]
    public Task Emits_defining_declaration_for_partial_Define()
    {
        var source = """
            using SuperStrong.Types;

            namespace Sample;

            [StrongType<int>]
            public sealed partial class TestStrongType
            {
                public static partial StrongTypeDefinition<int> Define() => StrongType.Define<int>();
            }
            """;

        return VerifyGeneratedSource(source);
    }

    [Fact]
    public Task Emits_defining_declaration_for_non_partial_Define_so_it_does_not_compile()
    {
        var source = """
            using SuperStrong.Types;

            namespace Sample;

            [StrongType<int>]
            public sealed partial class TestStrongType
            {
                public static StrongTypeDefinition<int> Define() => StrongType.Define<int>();
            }
            """;

        return VerifyGeneratedSource(source, "CS0111", "CS8795");
    }

    [Fact]
    public Task Emits_defining_declaration_for_partial_Equals()
    {
        var source = """
            using System;
            using SuperStrong.Types;

            namespace Sample;

            [StrongType<string>]
            public sealed partial class TestStrongType
            {
                public partial bool Equals(TestStrongType? other)
                {
                    // custom equality logic
                    throw new NotImplementedException();
                }
            }
            """;

        return VerifyGeneratedSource(source);
    }

    [Fact]
    public Task Emits_defining_declaration_for_non_partial_Equals_so_it_does_not_compile()
    {
        var source = """
            using System;
            using SuperStrong.Types;

            namespace Sample;

            [StrongType<string>]
            public sealed partial class TestStrongType
            {
                public bool Equals(TestStrongType? other)
                {
                    // custom equality logic
                    throw new NotImplementedException();
                }
            }
            """;

        return VerifyGeneratedSource(source, "CS0111", "CS0121", "CS8795");
    }

    [Fact]
    public Task Skips_GetHashCode_generating_when_user_declares_it()
    {
        var source = """
            using System;
            using SuperStrong.Types;

            namespace Sample;

            [StrongType<string>]
            public sealed partial class TestStrongType
            {
                public override int GetHashCode()
                {
                    // custom hash code logic
                    throw new NotImplementedException();
                }
            }
            """;

        return VerifyGeneratedSource(source);
    }

    [Fact]
    public Task Generates_strong_type_in_global_namespace()
    {
        var source = """
            using SuperStrong.Types;

            [StrongType<int>]
            public sealed partial class TestStrongType;
            """;

        return VerifyGeneratedSource(source);
    }

    [Fact]
    public void Generates_strong_types_whose_names_differ_only_in_separators()
    {
        var source = """
            using SuperStrong.Types;

            namespace Sample.A_Z
            {
                [StrongType<int>]
                public sealed partial class TestStrongType;
            }

            namespace Sample_A.Z
            {
                [StrongType<int>]
                public sealed partial class TestStrongType;
            }

            namespace Sample.A
            {
                public partial class Z
                {
                    [StrongType<int>]
                    public sealed partial class TestStrongType;
                }
            }
            """;

        Assert.Empty(SourceGeneratorDriver.GetErrors(new StrongTypeGenerator(), source));
    }

    [Fact]
    public void Generates_strong_type_in_namespace_named_after_a_keyword()
    {
        var source = """
            using SuperStrong.Types;

            namespace Sample.@event;

            [StrongType<int>]
            public sealed partial class TestStrongType;
            """;

        Assert.Empty(SourceGeneratorDriver.GetErrors(new StrongTypeGenerator(), source));
    }

    [Fact]
    public void Generates_every_strong_type_when_containers_differ_only_in_arity()
    {
        var source = """
            using SuperStrong.Types;

            namespace Sample;

            public partial class Container
            {
                [StrongType<int>]
                public sealed partial class TestStrongType;
            }

            public partial class Container<T>
            {
                [StrongType<int>]
                public sealed partial class TestStrongType;
            }
            """;

        var driver = SourceGeneratorDriver.Run(new StrongTypeGenerator(), source);
        var result = driver.GetRunResult().Results.Single();

        Assert.Null(result.Exception);
        Assert.Equal(
            2,
            result.GeneratedSources.Count(generated => !SourceGeneratorDriver.IsPostInitializationSource(generated)));
    }

    [Theory]
    [InlineData("StrongTypeAttribute<int>")]
    [InlineData("SuperStrong.Types.StrongType<int>")]
    [InlineData("global::SuperStrong.Types.StrongTypeAttribute<int>")]
    public void Recognizes_every_spelling_of_the_attribute(string attribute)
    {
        var source = $$"""
            using SuperStrong.Types;

            namespace Sample;

            [{{attribute}}]
            public sealed partial class TestStrongType;

            public static class Usage
            {
                public static int RoundTrip(int value) => TestStrongType.From(value).AsPrimitive();
            }
            """;

        Assert.Empty(SourceGeneratorDriver.GetErrors(new StrongTypeGenerator(), source));
    }

    [Fact]
    public void Ignores_an_attribute_with_the_same_name_from_another_namespace()
    {
        var source = """
            using System;

            namespace Sample;

            public sealed class StrongTypeAttribute<TPrimitive> : Attribute;

            [StrongType<int>]
            public sealed partial class NotAStrongType;
            """;

        var driver = SourceGeneratorDriver.Run(new StrongTypeGenerator(), source);

        var generatedSources = driver.GetRunResult().Results.Single().GeneratedSources;
        Assert.All(generatedSources, generated => Assert.True(SourceGeneratorDriver.IsPostInitializationSource(generated)));
    }

    private static SettingsTask VerifyGeneratedSource(string source, params string[] expectedErrorIds)
    {
        var generator = new StrongTypeGenerator();
        var errorIds = SourceGeneratorDriver.GetErrors(generator, source).Select(error => error.Id).Distinct().Order();

        Assert.Equal(expectedErrorIds, errorIds);

        return Verify(SourceGeneratorDriver.Run(generator, source))
            .IgnoreGeneratedResult(SourceGeneratorDriver.IsPostInitializationSource);
    }
}
