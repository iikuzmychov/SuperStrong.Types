using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using SuperStrong.Types.CodeAnalysis.Generators;

namespace SuperStrong.Types.CodeAnalysis.Tests.Generators;

internal static class SourceGeneratorDriver
{
    private static readonly CSharpParseOptions _parseOptions = new(TestWorkspace.CSharpVersion);

    public static bool IsPostInitializationSource(GeneratedSourceResult source)
    {
        return IsStrongTypeAttributesSource(source) || IsEmbeddedAttributeSource(source);
    }

    public static bool IsEmbeddedAttributeSource(GeneratedSourceResult source)
    {
        return source.HintName is "Microsoft.CodeAnalysis.EmbeddedAttribute.cs";
    }

    public static bool IsStrongTypeAttributesSource(GeneratedSourceResult source)
    {
        return source.HintName is EmbeddedSources.StrongTypeAttributesHintName;
    }

    public static GeneratorDriver Run(IIncrementalGenerator generator, string source)
    {
        return CSharpGeneratorDriver
            .Create(generator)
            .RunGenerators(CreateCompilation(source), TestContext.Current.CancellationToken);
    }

    public static IReadOnlyList<Diagnostic> GetErrors(IIncrementalGenerator generator, string source)
    {
        var cancellationToken = TestContext.Current.CancellationToken;

        CSharpGeneratorDriver
            .Create([generator.AsSourceGenerator()], parseOptions: _parseOptions)
            .RunGeneratorsAndUpdateCompilation(
                CreateCompilation(source),
                out var compilation,
                out var generatorDiagnostics,
                cancellationToken);

        // a crash inside a generator is only a warning, so its diagnostics are kept regardless of the severity
        return
        [
            .. generatorDiagnostics,
            .. compilation
                .GetDiagnostics(cancellationToken)
                .Where(diagnostic => diagnostic.Severity is DiagnosticSeverity.Error),
        ];
    }

    private static CSharpCompilation CreateCompilation(string source)
    {
        return CSharpCompilation.Create(
            assemblyName: "GeneratorTests",
            syntaxTrees: [CSharpSyntaxTree.ParseText(source, _parseOptions)],
            references: TestWorkspace.References,
            options: new CSharpCompilationOptions(
                OutputKind.DynamicallyLinkedLibrary,
                nullableContextOptions: NullableContextOptions.Enable));
    }
}
