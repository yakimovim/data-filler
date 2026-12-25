using DataFiller.Generation.Models;
using System.Linq;

namespace DataFiller.Generation;

internal static class TypeNameConstructor
{
  public static string ConstructTypeName(ITypeDefinition typeDefinition)
  {
    if (typeDefinition.GenericParameters.Length == 0)
    {
      return typeDefinition.TypeName;
    }

    return $"{typeDefinition.TypeName}<{string.Join(", ", typeDefinition.GenericParameters.Select(p => p.Name))}>";
  }
}

