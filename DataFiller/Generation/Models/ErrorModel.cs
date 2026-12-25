using Microsoft.CodeAnalysis;

namespace DataFiller.Generation.Models;

internal record ErrorModel : IGenerationModel
{
  public ErrorModel(Diagnostic diagnostic)
  {
    Diagnostic = diagnostic;
  }

  public Diagnostic Diagnostic { get; }
}
