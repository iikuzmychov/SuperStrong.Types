using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeRefactorings;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using SuperStrong.Types.CodeAnalysis.Shared;

namespace SuperStrong.Types.CodeAnalysis.CodeActions;

internal sealed class GenerateToStringCodeRefactoringProvider : CodeRefactoringProvider
{
    public override async Task ComputeRefactoringsAsync(CodeRefactoringContext context)
    {
        if (await CodeActionHelpers.TryResolveStrongTypeAsync(context) is not { } target)
        {
            return;
        }

        if (StrongTypeDetection.DeclaresToString(target.Symbol))
        {
            return;
        }

        context.RegisterRefactoring(
            CodeAction.Create(
                "Generate ToString()",
                cancellationToken => GenerateToStringAsync(context.Document, target.ClassDeclaration, cancellationToken),
                equivalenceKey: nameof(GenerateToStringCodeRefactoringProvider),
                priority: CodeActionPriority.High));
    }

    private static Task<Document> GenerateToStringAsync(
        Document document,
        ClassDeclarationSyntax classDeclaration,
        CancellationToken cancellationToken)
    {
        var memberDeclaration = SyntaxFactory.ParseMemberDeclaration(
            "public override partial string ToString() => _value.ToString();")!;

        var newClassDeclaration = classDeclaration
            .EnsureBlockBody()
            .AddMembers(memberDeclaration.WithElasticSpacing());

        return CodeActionHelpers.ReplaceClassAndFormatAsync(
            document,
            classDeclaration,
            newClassDeclaration,
            cancellationToken);
    }
}
