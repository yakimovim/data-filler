using DataFiller.Generation.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;

namespace DataFiller.Generation;

using static AttributeHelpers;
using static MarkerAttributeRegistrator;
using static Diagnostics;
using static FileNameConstructor;
using static TypeNameConstructor;

[Generator]
public partial class EntityGenerator : IIncrementalGenerator
{
  private static readonly ImmutableArray<ContainingTypeModel> NoParents = new ImmutableArray<ContainingTypeModel>();

  public void Initialize(IncrementalGeneratorInitializationContext context)
  {
    var types = context.SyntaxProvider.ForAttributeWithMetadataName(
               MarkerAttributeFullName,
               predicate: static (node, _) => node is TypeDeclarationSyntax,
               transform: static (ctx, _) => BuildModel(ctx)
           )
           .Where(model => model != null)
           .Collect()
           .SelectMany((types, _) => types.Distinct());

    context.RegisterSourceOutput(
        types,
        (ctx, source) => GenerateInterfaceImplementation(ctx, source!)
    );

    context.RegisterPostInitializationOutput(
      static (ctx) => RegisterMarkerAttribute(ctx)
    );
  }

  private static IGenerationModel? BuildModel(GeneratorAttributeSyntaxContext context)
  {
    var typeDeclarationSyntax = (TypeDeclarationSyntax)context.TargetNode;

    // Generate nothing for types with errors.
    if (typeDeclarationSyntax.GetDiagnostics().Any(d => d.Severity == DiagnosticSeverity.Error))
    {
      return null;
    }

    if (!typeDeclarationSyntax.Modifiers.Any(SyntaxKind.PartialKeyword))
    {
      return new ErrorModel(
          Diagnostic.Create(
              TypeMustBePartialToImplementEntity,
              typeDeclarationSyntax.Identifier.GetLocation(),
              typeDeclarationSyntax.Identifier.ToString()
          ));
    }

    AttributeData markerAttribute = GetMarkerAttribute(context.Attributes)!;

    MarkerAttributeModel markerAttributeModel = GetMarkerAttributeModel(markerAttribute);

    INamedTypeSymbol typeSymbol = context.SemanticModel.GetDeclaredSymbol(typeDeclarationSyntax)!;

    var namespaceName = !typeSymbol.ContainingNamespace.IsGlobalNamespace
                ? typeSymbol.ContainingNamespace.ToDisplayString()
                : null;

    LanguageVersion? languageVersion = context.SemanticModel.Compilation is CSharpCompilation cSharpCompilation
        ? cSharpCompilation.LanguageVersion
        : null;

    var typeName = typeSymbol.Name;
    var typeDefinition = GetTypeDefinition(typeSymbol);

    if (typeDefinition is null)
    {
      return new ErrorModel(
          Diagnostic.Create(
              UnsupportedTypeKind,
              typeDeclarationSyntax.Identifier.GetLocation(),
              typeDeclarationSyntax.Identifier.ToString()
          ));
    }

    var (containingTypes, containingTypesDiagnostic) = GetContainingTypes(typeSymbol);

    if (containingTypesDiagnostic is not null)
    {
      return new ErrorModel(containingTypesDiagnostic);
    }

    ImmutableArray<PropertyModel> properties = GetProperties(context.SemanticModel.Compilation, typeSymbol);

    if (!markerAttributeModel.SuppressKeyedEntityGeneration && properties.Count(p => p.IsKey) > 1)
    {
      return new ErrorModel(
          Diagnostic.Create(
              CompositeKey,
              typeDeclarationSyntax.Identifier.GetLocation(),
              typeDeclarationSyntax.Identifier.ToString()
          ));
    }

    return new TypeModel(
      languageVersion,
      namespaceName,
      containingTypes,
      typeName,
      typeDefinition,
      typeSymbol.TypeParameters,
      properties,
      markerAttributeModel
    );
  }

  private static MarkerAttributeModel GetMarkerAttributeModel(AttributeData markerAttribute)
  {
    var markerAttributeModel = new MarkerAttributeModel();

    var argumentPair = markerAttribute.NamedArguments.FirstOrDefault(a => a.Key == nameof(MarkerAttributeModel.SuppressKeyedEntityGeneration));

    if (argumentPair.Key is not null)
    {
      markerAttributeModel.SuppressKeyedEntityGeneration = Convert.ToBoolean(argumentPair.Value.Value);
    }

    return markerAttributeModel;
  }

  private static string? GetTypeDefinition(INamedTypeSymbol typeSymbol)
  {
    return typeSymbol.TypeKind switch
    {
      TypeKind.Class => typeSymbol.IsRecord ? "record" : "class",
      TypeKind.Struct => typeSymbol.IsRecord ? "record struct" : "struct",
      TypeKind.Interface => "interface",
      _ => null
    };
  }

  private static (ImmutableArray<ContainingTypeModel>, Diagnostic?) GetContainingTypes(INamedTypeSymbol typeSymbol)
  {
    var parentTypes = new LinkedList<ContainingTypeModel>();

    while (true)
    {
      if (typeSymbol.ContainingType is null)
      {
        break;
      }

      typeSymbol = typeSymbol.ContainingType;

      var typeDeclarationSyntaxes = typeSymbol
          .DeclaringSyntaxReferences
          .Select(s => s.GetSyntax())
          .Cast<TypeDeclarationSyntax>()
          .ToArray();

      var isPartial = typeDeclarationSyntaxes.Any(tds => tds.Modifiers.Any(SyntaxKind.PartialKeyword));
      if (!isPartial)
      {
        return (NoParents, Diagnostic.Create(
            TypeMustBePartialToContainImplementationOfEntity,
            typeDeclarationSyntaxes[0].Identifier.GetLocation(),
            typeSymbol.Name
            ));
      }

      var typeDefinition = GetTypeDefinition(typeSymbol);

      if (typeDefinition == null)
      {
        return (NoParents, Diagnostic.Create(
            UnsupportedTypeKind,
            typeDeclarationSyntaxes[0].Identifier.GetLocation(),
            typeSymbol.Name
            ));
      }

      parentTypes.AddFirst(new ContainingTypeModel(
          typeSymbol.Name,
          typeDefinition,
          typeSymbol.TypeParameters
          ));
    }

    return (parentTypes.ToImmutableArray(), null);
  }

  private static ImmutableArray<PropertyModel> GetProperties(Compilation compilation, INamedTypeSymbol? typeSymbol)
  {
    INamedTypeSymbol? targetInterface = compilation.GetTypeByMetadataName("DataFiller.IVariable");

    var properties = new List<PropertyModel>();

    while (typeSymbol != null)
    {
      var propertyMembers = typeSymbol.GetMembers()
          .OfType<IPropertySymbol>()
          .Where(p => !p.IsWriteOnly)
          .Where(p => p.Type.AllInterfaces.Any(i => SymbolEqualityComparer.Default.Equals(i, targetInterface)));

      properties.AddRange(
        propertyMembers.Select(p => new PropertyModel(p.Type, p.Name, HasKeyAttribute(p)))
      );

      typeSymbol = typeSymbol.BaseType;
    }

    return properties.ToImmutableArray();
  }

  private static bool HasKeyAttribute(IPropertySymbol propertySymbol)
  {
    return propertySymbol.GetAttributes().Any(a => a.AttributeClass?.ToDisplayString() == "System.ComponentModel.DataAnnotations.KeyAttribute");
  }

  private static void GenerateInterfaceImplementation(SourceProductionContext context, IGenerationModel generationModel)
  {
    switch (generationModel)
    {
      case ErrorModel errorModel:
        context.ReportDiagnostic(errorModel.Diagnostic);
        break;
      case TypeModel typeModel:
        GenerateInterfaceImplementationCode(context, typeModel);
        break;
    }
  }

  private static void GenerateInterfaceImplementationCode(SourceProductionContext context, TypeModel typeModel)
  {
    var fileName = GetFileName(typeModel);

    var sourceCode = BuildInterfaceImplementationCode(typeModel, typeModel.Namespace is null ? 0 : 1);

    var sourceFileCode = typeModel.Namespace is null
        ? sourceCode
        : @$"namespace {typeModel.Namespace}
{{
{sourceCode}
}}";

    if (typeModel.LanguageVersion.HasValue && typeModel.LanguageVersion.Value >= LanguageVersion.CSharp8)
    {
      sourceFileCode = $@"#nullable enable

{sourceFileCode}";
    }

    context.AddSource(fileName, sourceFileCode);
  }

  private static string BuildInterfaceImplementationCode(TypeModel typeModel, int tabsCount)
  {
    var offsetController = new OffsetController(tabsCount);

    var codeBuilder = new StringBuilder();

    foreach (var containingType in typeModel.ContainingTypes)
    {
      codeBuilder.AppendLine($"{offsetController.Offset}partial {containingType.TypeDefinition} {ConstructTypeName(containingType)}");
      codeBuilder.AppendLine($"{offsetController.Offset}{{");

      offsetController.Increase();
    }

    var keyProperty = typeModel.MarkerAttributeModel.SuppressKeyedEntityGeneration
      ? null
      : typeModel.Properties.SingleOrDefault(p => p.IsKey);
    var keyedValueInterface = keyProperty != null ? $", DataFiller.IKeyedValue<{keyProperty.Type}>" : null;

    // Start class definition
    codeBuilder.AppendLine($"{offsetController.Offset}partial {typeModel.TypeDefinition} {ConstructTypeName(typeModel)} : DataFiller.IEntity{keyedValueInterface}");
    codeBuilder.AppendLine($"{offsetController.Offset}{{");

    offsetController.Increase();

    // Start constructor definition
    codeBuilder.AppendLine($"{offsetController.Offset}public {typeModel.TypeName}()");
    codeBuilder.AppendLine($"{offsetController.Offset}{{");

    offsetController.Increase();

    foreach (var property in typeModel.Properties)
    {
      codeBuilder.AppendLine($"{offsetController.Offset}{property.Name} = new {property.Type}(\"{property.Name}\");");
    }

    codeBuilder.AppendLine();
    codeBuilder.AppendLine($"{offsetController.Offset}OnConstructing();");

    offsetController.Decrease();

    // End constructor definition
    codeBuilder.AppendLine($"{offsetController.Offset}}}");

    codeBuilder.AppendLine();

    codeBuilder.AppendLine($"{offsetController.Offset}partial void OnConstructing();");

    codeBuilder.AppendLine();

    // Start GetVariables definition
    codeBuilder.AppendLine($"{offsetController.Offset}public System.Collections.Generic.IEnumerable<DataFiller.IVariable> GetVariables()");
    codeBuilder.AppendLine($"{offsetController.Offset}{{");

    offsetController.Increase();

    foreach (var property in typeModel.Properties)
    {
      codeBuilder.AppendLine($"{offsetController.Offset}yield return {property.Name};");
    }

    offsetController.Decrease();

    // End GetVariables definition
    codeBuilder.AppendLine($"{offsetController.Offset}}}");

    // Implement IKeyedEntity interface
    if (!typeModel.MarkerAttributeModel.SuppressKeyedEntityGeneration && keyProperty is not null)
    {
      codeBuilder.AppendLine();

      codeBuilder.AppendLine($"{offsetController.Offset}{keyProperty.BaseType} DataFiller.IKeyedEntity<{keyProperty.BaseType}>.GetKeyValue() => {keyProperty.Name}.GetValue();");
    }

    offsetController.Decrease();

    // End class definition
    codeBuilder.AppendLine($"{offsetController.Offset}}}");

    foreach (var _ in typeModel.ContainingTypes)
    {
      offsetController.Decrease();

      codeBuilder.AppendLine($"{offsetController.Offset}}}");
    }

    return codeBuilder.ToString().TrimEnd();
  }
}
