using SuperStrong.Types.CodeAnalysis.Generators;

namespace SuperStrong.Types.CodeAnalysis.Tests.Generators;

public sealed class DiagnosticTests
{
    [Fact]
    public Task Generates_SST001_when_StrongType_attributes_conflict()
    {
        var source = """
            using SuperStrong.Types;

            namespace Sample;

            public sealed class TestTemplate : IStrongTypeTemplate<int>
            {
                public static StrongTypeDefinition<int> Define() => StrongType.Define<int>();
            }

            [StrongType<int>]
            [StrongType<int, TestTemplate>]
            public sealed partial class TestStrongType;
            """;

        return VerifyDiagnostics(source);
    }

    [Fact]
    public Task Generates_SST002_when_strong_type_is_not_partial()
    {
        var source = """
            using SuperStrong.Types;

            namespace Sample;

            [StrongType<int>]
            public sealed class TestStrongType;
            """;

        return VerifyDiagnostics(source);
    }

    [Fact]
    public Task Generates_SST003_when_strong_type_is_a_record()
    {
        var source = """
            using SuperStrong.Types;

            namespace Sample;

            [StrongType<int>]
            public sealed partial record TestStrongType;
            """;

        return VerifyDiagnostics(source);
    }

    [Fact]
    public Task Generates_SST004_when_strong_type_has_base_type()
    {
        var source = """
            using SuperStrong.Types;

            namespace Sample;

            public abstract class TestBaseClass;

            [StrongType<int>]
            public sealed partial class TestStrongType : TestBaseClass;
            """;

        return VerifyDiagnostics(source);
    }

    [Fact]
    public Task Generates_SST006_when_strong_type_is_abstract()
    {
        var source = """
            using SuperStrong.Types;

            namespace Sample;

            [StrongType<int>]
            public abstract partial class TestStrongType;
            """;

        return VerifyDiagnostics(source);
    }

    private static SettingsTask VerifyDiagnostics(string source)
    {
        return Verify(SourceGeneratorDriver.Run(new StrongTypeGenerator(), source))
            .IgnoreGeneratedResult(SourceGeneratorDriver.IsPostInitializationSource);
    }
}
