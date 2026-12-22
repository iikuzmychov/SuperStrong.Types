using System.Diagnostics.CodeAnalysis;

namespace SuperStrong.Types;

[Experimental(ExperimentalDiagnosticIds.Templates)]
public interface IStrongTypeTemplate<TPrimitive>
    where TPrimitive : notnull
{
    public static abstract StrongTypeDefinition<TPrimitive> Define();
}
