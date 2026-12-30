using Microsoft.CodeAnalysis;

namespace DataFiller.Generation.Models;

internal static class Diagnostics
{
  public static readonly DiagnosticDescriptor TypeMustBePartialToImplementEntity = new(
    "DFD0001",
    "Type must be partial to implement IEntity interface",
    "Type '{0}' must be partial to implement IEntity interface through generator",
    "Usage",
    DiagnosticSeverity.Error,
    true
    );

  public static readonly DiagnosticDescriptor TypeMustBePartialToContainImplementationOfEntity = new(
    "DFD0002",
    "Type must be partial to contain implementation of IEntity interface",
    "Type '{0}' must be partial to contain implementation of IEntity interface",
    "Usage",
    DiagnosticSeverity.Error,
    true
    );

  public static readonly DiagnosticDescriptor UnsupportedTypeKind = new(
    "DFD0003",
    "Unsupported type kind",
    "Unsupported kind of type '{0}'. Supported kinds are 'class', 'struct', 'record' and 'record struct'.",
    "Usage",
    DiagnosticSeverity.Error,
    true
    );

  public static readonly DiagnosticDescriptor CompositeKey = new(
    "DFD0004",
    "Composite keys are not supported",
    "Type '{0}' contains several properties with Key attribute. We do not support such situations.",
    "Usage",
    DiagnosticSeverity.Error,
    true
    );
}
