namespace Trarizon.Library.Functional.GeneratorServices;

/// <summary>
/// Marked on a type that is only for internal use by generators.
/// </summary>
[AttributeUsage(AttributeTargets.All)]
public sealed class GeneratorUseOnlyAttribute : Attribute
{
}
