using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using SuperStrong.Types.CodeAnalysis.Generators;

namespace SuperStrong.Types.CodeAnalysis.Tests.Generators;

public sealed class ExperimentalTemplatesTests
{
    private const string TemplatesDiagnosticId = "SSTEXP001";

    [Theory]
    [InlineData("public sealed class Sample : IStrongTypeTemplate<int> { public static StrongTypeDefinition<int> Define() => StrongType.Define<int>(); }")]
    [InlineData("[StrongType<int, Template>] public sealed partial class Sample;")]
    [InlineData("public static class Sample { public static object Get() => StrongType.GetTemplateDefinition<Template, int>(); }")]
    [InlineData("public static class Sample { public static object? Get(SuperStrong.Types.Reflection.StrongTypeInfo info) => info.TemplateType; }")]
    public void Reports_SSTEXP001_when_templates_api_is_used(string usage)
    {
        var diagnostics = GetDiagnostics($$"""
            using SuperStrong.Types;

            #pragma warning disable {{TemplatesDiagnosticId}}
            public sealed class Template : IStrongTypeTemplate<int>
            {
                public static StrongTypeDefinition<int> Define() => StrongType.Define<int>();
            }
            #pragma warning restore {{TemplatesDiagnosticId}}

            {{usage}}
            """);

        Assert.NotEmpty(diagnostics);

        Assert.All(diagnostics, diagnostic =>
        {
            Assert.Equal(TemplatesDiagnosticId, diagnostic.Id);
            Assert.Equal("Test.cs", diagnostic.Location.SourceTree?.FilePath);
        });
    }

    [Fact]
    public void Compiles_when_SSTEXP001_is_suppressed_in_user_code()
    {
        var diagnostics = GetDiagnostics($$"""
            #pragma warning disable {{TemplatesDiagnosticId}}
            using SuperStrong.Types;

            public sealed class Template : IStrongTypeTemplate<int>
            {
                public static StrongTypeDefinition<int> Define() => StrongType.Define<int>();
            }

            [StrongType<int, Template>]
            public sealed partial class Sample;
            """);

        Assert.Empty(diagnostics);
    }

    [Fact]
    public void Does_not_report_SSTEXP001_when_templates_are_not_used()
    {
        var diagnostics = GetDiagnostics("""
            using SuperStrong.Types;

            [StrongType<int>]
            public sealed partial class Sample;
            """);

        Assert.Empty(diagnostics);
    }

    private static IReadOnlyList<Diagnostic> GetDiagnostics(string source)
    {
        var syntaxTree = CSharpSyntaxTree.ParseText(
            source,
            new CSharpParseOptions(TestWorkspace.CSharpVersion),
            path: "Test.cs");

        var compilation = CSharpCompilation.Create(
            assemblyName: "GeneratorTests",
            syntaxTrees: [syntaxTree],
            references: TestWorkspace.References,
            options: new CSharpCompilationOptions(
                OutputKind.DynamicallyLinkedLibrary,
                nullableContextOptions: NullableContextOptions.Enable));

        CSharpGeneratorDriver
            .Create(new StrongTypeGenerator())
            .RunGeneratorsAndUpdateCompilation(compilation, out var outputCompilation, out _);

        return outputCompilation
            .GetDiagnostics()
            .Where(diagnostic => diagnostic.Severity >= DiagnosticSeverity.Warning)
            .ToList();
    }
}
