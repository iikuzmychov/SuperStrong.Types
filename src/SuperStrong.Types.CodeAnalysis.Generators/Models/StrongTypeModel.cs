using System.Collections.Immutable;
using System.Text;

namespace SuperStrong.Types.CodeAnalysis.Generators.Models;

internal sealed record StrongTypeModel
{
    public required string? Namespace { get; init; }
    public required string TypeName { get; init; }
    public required string TypeMetadataName { get; init; }
    public required ImmutableArray<AncestorInfo> Ancestors { get; init; }
    public required string PrimitiveTypeName { get; init; }
    public required string? TemplateTypeName { get; init; }
    public required bool UserDeclaresDefineImplicitly { get; init; }
    public required bool UserDeclaresDefineExplicitly { get; init; }
    public required bool UserOverridesToString { get; init; }
    public required bool UserDeclaresEquals { get; init; }
    public required bool UserOverridesGetHashCode { get; init; }
    public required ImmutableArray<OptionalFeatureState> OptionalFeatures { get; init; }

    public string HintName
    {
        get
        {
            var builder = new StringBuilder();

            if (!string.IsNullOrEmpty(Namespace))
            {
                builder.Append(ToHintNamePart(Namespace!.Replace("@", string.Empty)).Replace('.', '_'));
                builder.Append('_');
            }

            foreach (var ancestor in Ancestors)
            {
                builder.Append(ToHintNamePart(ancestor.MetadataName));
                builder.Append('_');
            }

            builder.Append(ToHintNamePart(TypeMetadataName));
            builder.Append(".g.cs");

            return builder.ToString();
        }
    }

    // "_" separates the parts of a hint name, so an underscore inside a part becomes "-", which no identifier can contain
    private static string ToHintNamePart(string name) => name.Replace('_', '-');
}
