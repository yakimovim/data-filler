using DataFiller.Generation.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;

namespace DataFiller.Generation;

using static AttributeHelpers;
using static Diagnostics;
using static FileNameConstructor;
using static TypeNameConstructor;

[Generator]
public partial class EntityGenerator : IIncrementalGenerator
{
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

    INamedTypeSymbol typeSymbol = context.SemanticModel.GetDeclaredSymbol(typeDeclarationSyntax)!;

    var namespaceName = !typeSymbol.ContainingNamespace.IsGlobalNamespace
                ? typeSymbol.ContainingNamespace.ToDisplayString()
                : null;

    var accessibility = GetTypeAccessibility(typeSymbol.DeclaredAccessibility);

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

    ImmutableArray<PropertyModel> properties = GetProperties(context.SemanticModel.Compilation, typeSymbol);

    return new TypeModel(
      languageVersion,
      namespaceName,
      accessibility,
      typeName,
      typeDefinition,
      properties
    );
  }

  private static TypeAccessibility GetTypeAccessibility(Accessibility declaredAccessibility)
  {
    return declaredAccessibility switch
    {
      Accessibility.Public => TypeAccessibility.Public,
      Accessibility.Private => TypeAccessibility.Private,
      Accessibility.Protected => TypeAccessibility.Protected,
      Accessibility.Internal => TypeAccessibility.Internal,
      Accessibility.ProtectedOrInternal => TypeAccessibility.ProtectedInternal,
      Accessibility.ProtectedAndInternal => TypeAccessibility.ProtectedInternal,
      _ => TypeAccessibility.Public,
    };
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
        propertyMembers.Select(p => new PropertyModel(p.Type.ToString(), p.Name))
      );

      typeSymbol = typeSymbol.BaseType;
    }

    return properties.ToImmutableArray();
  }


  private void GenerateInterfaceImplementation(SourceProductionContext context, IGenerationModel generationModel)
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

  private void GenerateInterfaceImplementationCode(SourceProductionContext context, TypeModel typeModel)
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

  private string BuildInterfaceImplementationCode(TypeModel typeModel, int tabsCount)
  {
    var offsetController = new OffsetController(tabsCount);

    var codeBuilder = new StringBuilder();

    //foreach (var containingType in typeModel.ContainingTypes)
    //{
    //  offset = new string('\t', tabsCount);

    //  codeBuilder.AppendLine($"{offset}partial {containingType.TypeDefinition} {ConstructTypeName(containingType)} {{");

    //  tabsCount += 1;
    //}

    // Start class definition
    codeBuilder.AppendLine($"{offsetController.Offset}partial {typeModel.TypeDefinition} {ConstructTypeName(typeModel)} : DataFiller.IEntity");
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

    offsetController.Decrease();

    // End constructor definition
    codeBuilder.AppendLine($"{offsetController.Offset}}}");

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

    offsetController.Decrease();

    // End class definition
    codeBuilder.AppendLine($"{offsetController.Offset}}}");


    //var interfaceName = GetReadOnlyInterfaceName(typeModel);

    //var interfaceAccessibility = GetReadOnlyInterfaceAccessibility(typeModel);

    //codeBuilder.AppendLine($"{offset}{interfaceAccessibility} partial interface {interfaceName}");

    // InsertGenericConstraints(codeBuilder, typeModel.GenericParameters, tabsCount + 1);

    //codeBuilder.AppendLine($"{offset}{{");
    //codeBuilder.AppendLine(properties);
    //codeBuilder.AppendLine($"{offset}}}");

    //codeBuilder.AppendLine();

    //foreach (var _ in typeModel.ContainingTypes)
    //{
    //  tabsCount -= 1;

    //  offset = new string('\t', tabsCount);

    //  codeBuilder.AppendLine($"{offset}}}");
    //}

    return codeBuilder.ToString().TrimEnd();
  }
}
