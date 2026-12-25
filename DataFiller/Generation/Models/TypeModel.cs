using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System.Collections.Immutable;

namespace DataFiller.Generation.Models;

internal record TypeModel : ITypeDefinition, IGenerationModel
{
  public TypeModel(
    LanguageVersion? languageVersion,
    string? @namespace,
    TypeAccessibility typeAccessibility,
    string typeName,
    string typeDefinition,
    ImmutableArray<PropertyModel> properties
  )
  {
    LanguageVersion = languageVersion;
    Namespace = @namespace;
    Accessibility = typeAccessibility;
    TypeName = typeName;
    TypeDefinition = typeDefinition;
    Properties = properties;
  }

  public LanguageVersion? LanguageVersion { get; }
  public string? Namespace { get; }
  public TypeAccessibility Accessibility { get; }
  public string TypeName { get; }
  public string TypeDefinition { get; }
  public ImmutableArray<PropertyModel> Properties { get; }
  public ImmutableArray<ITypeParameterSymbol> GenericParameters => ImmutableArray<ITypeParameterSymbol>.Empty;
}
