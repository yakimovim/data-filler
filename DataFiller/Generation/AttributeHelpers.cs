using Microsoft.CodeAnalysis;
using System.Collections.Immutable;

namespace DataFiller.Generation;

internal static class AttributeHelpers
{
  public readonly static string MarkerAttributeNamespace = "DataFiller";
  public readonly static string MarkerAttributeName = "EntityAttribute";
  public readonly static string MarkerAttributeFullName = $"{MarkerAttributeNamespace}.{MarkerAttributeName}";

  public static AttributeData? GetMarkerAttribute(ImmutableArray<AttributeData> attributes)
  {
    foreach (var attribute in attributes)
    {
      if (attribute.AttributeClass?.ToDisplayString() == MarkerAttributeFullName)
      {
        return attribute;
      }
    }

    return null;
  }

  public static AttributeData? GetMarkerAttribute(ITypeSymbol typeSymbol)
  {
    var attributes = typeSymbol.GetAttributes();

    return GetMarkerAttribute(attributes);
  }
}
