using Microsoft.CodeAnalysis.CSharp;

namespace Trarizon.Library.Functional.Generators.TypeUnion;

public record struct EnvApis(
    bool MaybeNullAttr,
    bool UnscopedRefAttr,
    bool UnionAttr
);

internal sealed record class Env(
    EnvApis Apis,
    string? TargetFramework,
    LanguageVersion LanguageVersion
)
{
    public bool AllowsRefStruct
    {
        get
        {
            if (TargetFramework is null)
                return false;
#if CSHARP_13
            if (LanguageVersion < LanguageVersion.CSharp13)
                return false;
#endif
            if (TargetFramework.StartsWith("net"))
            {
                if (Version.TryParse(TargetFramework[3..], out var v))
                    return v.Major >= 9;
            }
            return false;
        }
    }

    public bool GenericMath
    {
        get
        {
            if (TargetFramework is null)
                return false;
            if (TargetFramework.StartsWith("net"))
            {
                if (Version.TryParse(TargetFramework[3..], out var v))
                    return v.Major >= 7;
            }
            return false;
        }
    }

    public bool CollectionExpression
    {
        get
        {
            if (TargetFramework is null)
                return false;
#if CSHARP_12
            if (LanguageVersion > LanguageVersion.CSharp12)
                return true;
#endif
            return false;
        }
    }
}

