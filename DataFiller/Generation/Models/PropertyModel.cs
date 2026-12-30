using Microsoft.CodeAnalysis;

namespace DataFiller.Generation.Models;

internal record PropertyModel
{
  public PropertyModel(
    ITypeSymbol type,
    string name,
    bool hasKeyAttribute
    )
  {
    Type = type.ToString();
    Name = name;

    var namedType = type as INamedTypeSymbol;
    if (namedType is not null)
    {
      if (namedType.TypeArguments.Length == 1)
      {
        BaseType = namedType.TypeArguments[0].ToString();
      }
    }

    IsKey = hasKeyAttribute && !string.IsNullOrWhiteSpace(BaseType);
  }

  public string Type { get; }
  public string? BaseType { get; }
  public string Name { get; }
  public bool IsKey { get; }
}
