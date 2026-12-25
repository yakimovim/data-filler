using Microsoft.CodeAnalysis;
using System.Collections.Immutable;

namespace DataFiller.Generation.Models;

internal interface ITypeDefinition
{
  string TypeName { get; }

  ImmutableArray<ITypeParameterSymbol> GenericParameters { get; }

  string TypeDefinition { get; }
}
