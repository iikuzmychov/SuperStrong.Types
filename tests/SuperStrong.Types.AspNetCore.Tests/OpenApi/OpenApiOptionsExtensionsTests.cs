using Microsoft.AspNetCore.OpenApi;
using SuperStrong.Types.AspNetCore.OpenApi;

namespace SuperStrong.Types.AspNetCore.Tests.OpenApi;

public sealed class OpenApiOptionsExtensionsTests
{
    [Fact]
    public void AddStrongTypes_throws_for_null_options()
    {
        Assert.Throws<ArgumentNullException>(
            () => ((OpenApiOptions)null!).AddStrongTypes(StrongTypeOpenApiRepresentation.StrongType));
    }

    [Fact]
    public void AddStrongTypes_throws_for_an_undefined_representation()
    {
        Assert.Throws<ArgumentException>(() => new OpenApiOptions().AddStrongTypes((StrongTypeOpenApiRepresentation)(-1)));
    }
}
