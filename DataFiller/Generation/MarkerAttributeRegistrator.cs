using DataFiller.Generation.Models;
using Microsoft.CodeAnalysis;

namespace DataFiller.Generation;

internal static class MarkerAttributeRegistrator
{
  public readonly static string MarkerAttributeNamespace = "DataFiller";
  public readonly static string MarkerAttributeName = "EntityAttribute";
  public readonly static string MarkerAttributeFullName = $"{MarkerAttributeNamespace}.{MarkerAttributeName}";

  public static void RegisterMarkerAttribute(IncrementalGeneratorPostInitializationContext context)
  {
    context.AddSource(
        $"{MarkerAttributeFullName}.g.cs",
        @$"namespace {MarkerAttributeNamespace}
{{
    using System;

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false)]
    internal class {MarkerAttributeName} : Attribute
    {{
        public string Prefix {{ get; set; }}

        /// <summary>
        /// Suppress generation of <see cref=""IKeyedEntity{{TKeyType}}""/> interface.
        /// </summary>
        public bool {nameof(MarkerAttributeModel.SuppressKeyedEntityGeneration)} {{ get; set; }} = false;
    }}
}}"
    );
  }
}

