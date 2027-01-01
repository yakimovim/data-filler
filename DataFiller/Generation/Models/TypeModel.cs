using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System.Collections.Immutable;

namespace DataFiller.Generation.Models;

internal record TypeModel : ITypeDefinition, IGenerationModel
{
  public TypeModel(
    LanguageVersion? languageVersion,
    string? @namespace,
    ImmutableArray<ContainingTypeModel> containingTypes,
    string typeName,
    string typeDefinition,
    ImmutableArray<ITypeParameterSymbol> genericParameters,
    ImmutableArray<PropertyModel> properties,
    MarkerAttributeModel markerAttributeModel
  )
  {
    LanguageVersion = languageVersion;
    Namespace = @namespace;
    ContainingTypes = containingTypes;
    TypeName = typeName;
    TypeDefinition = typeDefinition;
    GenericParameters = genericParameters;
    Properties = properties;
    MarkerAttributeModel = markerAttributeModel;
  }

  public LanguageVersion? LanguageVersion { get; }
  public string? Namespace { get; }
  public ImmutableArray<ContainingTypeModel> ContainingTypes { get; }
  public string TypeName { get; }
  public string TypeDefinition { get; }
  public ImmutableArray<ITypeParameterSymbol> GenericParameters { get; }
  public ImmutableArray<PropertyModel> Properties { get; }
  public MarkerAttributeModel MarkerAttributeModel { get; }
}
