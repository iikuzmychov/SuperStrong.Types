using SuperStrong.Types.Validators;

namespace SuperStrong.Types.Tests;

public sealed class StrongTypeDefinitionTests
{
    [Fact]
    public void Define_starts_without_validators()
    {
        Assert.Empty(StrongType.Define<int>().Validators);
    }

    [Fact]
    public void WithValidator_appends_the_validator_and_keeps_the_original_definition_unchanged()
    {
        var first = new MinValueValidator<int>(1);
        var second = new MaxValueValidator<int>(5);

        var original = StrongType.Define<int>().WithValidator(first);
        var extended = original.WithValidator(second);

        Assert.Equal([first], original.Validators);
        Assert.Equal([first, second], extended.Validators);
    }

    [Fact]
    public void Untyped_definition_exposes_the_same_validators()
    {
        var definition = StrongType.Define<int>().HasMinValue(1).HasMaxValue(5);

        Assert.Equal<StrongTypeValidator>(definition.Validators, ((StrongTypeDefinition)definition).Validators);
    }

    [Fact]
    public void WithValidator_throws_for_null()
    {
        Assert.Throws<ArgumentNullException>(() => StrongType.Define<int>().WithValidator(null!));
    }
}
