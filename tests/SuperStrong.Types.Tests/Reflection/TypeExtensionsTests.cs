using SuperStrong.Types.Reflection;
using System.Reflection;
using System.Reflection.Emit;

namespace SuperStrong.Types.Tests.Reflection;

public sealed partial class TypeExtensionsTests
{
    [Fact]
    public void GetStrongTypeInfo_throws_for_null()
    {
        Assert.Throws<ArgumentNullException>(() => ((Type)null!).GetStrongTypeInfo());
    }

    [Theory]
    [InlineData(typeof(int))]
    [InlineData(typeof(int?))]
    [InlineData(typeof(string))]
    [InlineData(typeof(NotAStrongType))]
    public void GetStrongTypeInfo_returns_null_for_non_strong_type(Type type)
    {
        Assert.Null(type.GetStrongTypeInfo());
    }

    public static TheoryData<Type, Type, Type?, StrongTypeDefinition> StrongTypeFixtures => new()
    {
        { typeof(StrongIntClass), typeof(int), null, StrongType.GetDefinition<StrongIntClass, int>() },
        { typeof(StrongStringClass), typeof(string), null, StrongType.GetDefinition<StrongStringClass, string>() },
        { typeof(StrongTemplatedIntClass), typeof(int), typeof(StrongIntTemplate), StrongType.GetDefinition<StrongTemplatedIntClass, int>() },
    };

    [Theory]
    [MemberData(nameof(StrongTypeFixtures))]
    public void GetStrongTypeInfo_returns_expected_info(
        Type type,
        Type expectedPrimitiveType,
        Type? expectedTemplateType,
        StrongTypeDefinition expectedDefinition)
    {
        var info = type.GetStrongTypeInfo();

        Assert.NotNull(info);
        Assert.Equal(type, info.ClrType);
        Assert.Equal(expectedPrimitiveType, info.PrimitiveType);
        Assert.Equal(expectedTemplateType, info.TemplateType);
        Assert.Same(expectedDefinition, info.Definition);
    }

    [Fact]
    public void GetStrongTypeInfo_throws_for_multiple_attributes()
    {
        var type = CreateType(typeof(StrongTypeAttribute<int>), typeof(StrongTypeAttribute<int, StrongIntTemplate>));

        Assert.Throws<InvalidOperationException>(() => type.GetStrongTypeInfo());
    }

    [Fact]
    public void GetStrongTypeInfo_throws_when_the_interface_is_not_implemented()
    {
        var type = CreateType(typeof(StrongTypeAttribute<int>));

        Assert.Throws<InvalidOperationException>(() => type.GetStrongTypeInfo());
    }

    // the generator never lets such types compile, so they have to be built at run time
    private static Type CreateType(params Type[] attributeTypes)
    {
        var typeBuilder = AssemblyBuilder
            .DefineDynamicAssembly(new AssemblyName("InvalidStrongTypes"), AssemblyBuilderAccess.Run)
            .DefineDynamicModule("InvalidStrongTypes")
            .DefineType("InvalidStrongType");

        foreach (var attributeType in attributeTypes)
        {
            typeBuilder.SetCustomAttribute(new CustomAttributeBuilder(attributeType.GetConstructor(Type.EmptyTypes)!, []));
        }

        return typeBuilder.CreateType();
    }

    private sealed class NotAStrongType;

    [StrongType<int>]
    private sealed partial class StrongIntClass
    {
        public static partial StrongTypeDefinition<int> Define() => StrongType.Define<int>().HasMinValue(1);
    }

    [StrongType<string>]
    private sealed partial class StrongStringClass
    {
        public static partial StrongTypeDefinition<string> Define() => StrongType.Define<string>().HasMinLength(1);
    }

    [StrongType<int, StrongIntTemplate>]
    private sealed partial class StrongTemplatedIntClass;

    private sealed class StrongIntTemplate : IStrongTypeTemplate<int>
    {
        public static StrongTypeDefinition<int> Define() => StrongType.Define<int>().HasMinValue(3);
    }
}
