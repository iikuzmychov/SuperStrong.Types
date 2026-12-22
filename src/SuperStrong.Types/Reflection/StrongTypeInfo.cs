using System.Diagnostics.CodeAnalysis;

namespace SuperStrong.Types.Reflection;

public sealed class StrongTypeInfo
{
    public Type ClrType { get; }
    public Type PrimitiveType { get; }

    [Experimental(ExperimentalDiagnosticIds.Templates)]
    public Type? TemplateType { get; }

    public StrongTypeDefinition Definition { get; }

    internal StrongTypeInfo(Type clrType, Type primitiveType, Type? templateType, StrongTypeDefinition definition)
    {
        ClrType = clrType ?? throw new ArgumentNullException(nameof(clrType));
        PrimitiveType = primitiveType ?? throw new ArgumentNullException(nameof(primitiveType));
#pragma warning disable SSTEXP001 // Templates are experimental
        TemplateType = templateType;
#pragma warning restore SSTEXP001
        Definition = definition ?? throw new ArgumentNullException(nameof(definition));
    }
}
