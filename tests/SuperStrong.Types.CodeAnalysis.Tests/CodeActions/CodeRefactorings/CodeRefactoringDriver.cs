using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeRefactorings;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using SuperStrong.Types.CodeAnalysis.Generators;

namespace SuperStrong.Types.CodeAnalysis.Tests.CodeActions.CodeRefactorings;

internal static class CodeRefactoringDriver
{
    public static async Task<string> ApplyAsync(CodeRefactoringProvider refactoring, string source, string? actionTitle = null)
    {
        var document = TestWorkspace.CreateDocument(new StrongTypeGenerator(), source);
        var actions = await GetActionsAsync(refactoring, document);
        var action = Assert.Single(actions, action => actionTitle is null || action.Title == actionTitle);

        return await CodeActionDriver.ApplyAsync(document, action);
    }

    public static Task<IReadOnlyList<CodeAction>> GetActionsAsync(CodeRefactoringProvider refactoring, string source)
    {
        return GetActionsAsync(refactoring, TestWorkspace.CreateDocument(new StrongTypeGenerator(), source));
    }

    private static async Task<IReadOnlyList<CodeAction>> GetActionsAsync(CodeRefactoringProvider refactoring, Document document)
    {
        var classDeclaration = await FindTargetClassAsync(document);
        var actions = new List<CodeAction>();

        var context = new CodeRefactoringContext(
            document,
            classDeclaration.Identifier.Span,
            registerRefactoring: actions.Add,
            TestContext.Current.CancellationToken);

        await refactoring.ComputeRefactoringsAsync(context);

        return actions;
    }

    private static async Task<ClassDeclarationSyntax> FindTargetClassAsync(Document document)
    {
        var root = await document.GetSyntaxRootAsync(TestContext.Current.CancellationToken);
        var classes = root!.DescendantNodes().OfType<ClassDeclarationSyntax>().ToList();

        return classes.FirstOrDefault(IsMarkedAsStrongType) ?? classes.First();
    }

    private static bool IsMarkedAsStrongType(ClassDeclarationSyntax classDeclaration)
    {
        return classDeclaration.AttributeLists
            .SelectMany(list => list.Attributes)
            .Any(attribute => attribute.Name.ToString().Contains("StrongType"));
    }
}
