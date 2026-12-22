using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;

namespace SuperStrong.Types.CodeAnalysis.Tests.CodeActions;

internal static class CodeActionDriver
{
    public static async Task<string> ApplyAsync(Document document, CodeAction action)
    {
        var cancellationToken = TestContext.Current.CancellationToken;

        var operations = await action.GetOperationsAsync(cancellationToken);
        var applyChanges = operations.OfType<ApplyChangesOperation>().Single();
        var changedDocument = applyChanges.ChangedSolution.GetDocument(document.Id)!;
        var changedText = await changedDocument.GetTextAsync(cancellationToken);

        return changedText.ToString();
    }
}
