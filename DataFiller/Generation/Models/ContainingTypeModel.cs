using Microsoft.CodeAnalysis;
using System.Collections.Immutable;

namespace DataFiller.Generation.Models;

internal record ContainingTypeModel : ITypeDefinition
{
  public ContainingTypeModel(
      string typeName,
      string typeDefinition,
      ImmutableArray<ITypeParameterSymbol> genericParameters
      )
  {
    TypeName = typeName;
    TypeDefinition = typeDefinition;
    GenericParameters = genericParameters;
  }

  public string TypeName { get; }

  public ImmutableArray<ITypeParameterSymbol> GenericParameters { get; }

  public string TypeDefinition { get; }
}
