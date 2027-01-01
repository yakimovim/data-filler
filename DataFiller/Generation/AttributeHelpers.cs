using Microsoft.CodeAnalysis;
using System.Collections.Immutable;

namespace DataFiller.Generation;

using static MarkerAttributeRegistrator;

internal static class AttributeHelpers
{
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
