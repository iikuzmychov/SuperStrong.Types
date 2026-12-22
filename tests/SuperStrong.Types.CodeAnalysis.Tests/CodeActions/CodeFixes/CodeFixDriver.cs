using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Diagnostics;
using SuperStrong.Types.CodeAnalysis.Generators;
using SuperStrong.Types.CodeAnalysis.Tests.Analyzers;

namespace SuperStrong.Types.CodeAnalysis.Tests.CodeActions.CodeFixes;

internal static class CodeFixDriver
{
    public static async Task<string> ApplyAsync(DiagnosticAnalyzer analyzer, CodeFixProvider codeFix, string source)
    {
        var document = TestWorkspace.CreateDocument(new StrongTypeGenerator(), source);
        var diagnostic = Assert.Single(await AnalyzerDriver.GetDiagnosticsAsync(analyzer, document));

        Assert.Contains(diagnostic.Id, codeFix.FixableDiagnosticIds);

        var actions = new List<CodeAction>();
        var context = new CodeFixContext(
            document,
            diagnostic,
            (action, _) => actions.Add(action),
            TestContext.Current.CancellationToken);

        await codeFix.RegisterCodeFixesAsync(context);

        return await CodeActionDriver.ApplyAsync(document, Assert.Single(actions));
    }
}
