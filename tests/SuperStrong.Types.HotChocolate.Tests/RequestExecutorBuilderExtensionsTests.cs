using HotChocolate.Execution.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace SuperStrong.Types.HotChocolate.Tests;

public sealed class RequestExecutorBuilderExtensionsTests
{
    [Fact]
    public void AddStrongTypes_throws_for_null_builder()
    {
        Assert.Throws<ArgumentNullException>(
            () => ((IRequestExecutorBuilder)null!).AddStrongTypes(StrongTypeGraphQLRepresentation.StrongType));
    }

    [Fact]
    public void AddStrongTypes_throws_for_an_undefined_representation()
    {
        var builder = new ServiceCollection().AddGraphQL();

        Assert.Throws<ArgumentException>(() => builder.AddStrongTypes((StrongTypeGraphQLRepresentation)(-1)));
    }
}
