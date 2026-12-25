using DataFiller.Generation.Models;

namespace DataFiller.Generation;

internal static class FileNameConstructor
{
  public static string GetFileName(TypeModel typeModel)
  {
    //var containingTypes = string.Join(".", typeModel.ContainingTypes.Select(ConstructFileName));

    //if (containingTypes.Length > 0)
    //{
    //  return $"{typeModel.Namespace}.{containingTypes}.{ConstructFileName(typeModel)}.g.cs";
    //}

    return $"{typeModel.Namespace}.{ConstructFileName(typeModel)}.g.cs";
  }

  private static string ConstructFileName(ITypeDefinition typeDefinition)
  {
    if (typeDefinition.GenericParameters.Length == 0)
    {
      return typeDefinition.TypeName;
    }

    return $"{typeDefinition.TypeName}`{typeDefinition.GenericParameters.Length}";
  }
}
