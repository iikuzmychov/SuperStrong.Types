using SuperStrong.Types.CodeAnalysis.CodeActions;

namespace SuperStrong.Types.CodeAnalysis.Tests.CodeActions.CodeRefactorings;

public sealed class StrongTypeCodeRefactoringProviderTests
{
    [Fact]
    public async Task Offers_the_actions_of_every_refactoring()
    {
        var source = """
            using SuperStrong.Types;

            namespace Sample;

            [StrongType<int>]
            public sealed partial class TestStrongType;
            """;

        var actions = await CodeRefactoringDriver.GetActionsAsync(new StrongTypeCodeRefactoringProvider(), source);

        Assert.Equal(
            ["Implement Define()", "Implement Define() explicitly", "Generate Equals(T) and GetHashCode()", "Generate ToString()"],
            actions.Select(action => action.Title));
    }

    [Fact]
    public async Task Does_not_offer_refactoring_for_non_strong_type_class()
    {
        var source = """
            namespace Sample;

            public sealed partial class NotAStrongType;
            """;

        var actions = await CodeRefactoringDriver.GetActionsAsync(new StrongTypeCodeRefactoringProvider(), source);

        Assert.Empty(actions);
    }
}
