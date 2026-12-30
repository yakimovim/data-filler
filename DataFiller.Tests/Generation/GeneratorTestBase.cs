using DataFiller.Generation;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System.ComponentModel.DataAnnotations;

namespace DataFiller.Tests.Generation;

public abstract class GeneratorTestBase : VerifyBase
{
  public Type[] TypesForAdditionalAssemblies { get; set; } = Array.Empty<Type>();

  protected GeneratorTestBase()
    : base()
  {
    TypesForAdditionalAssemblies = [
      typeof(EntityAttribute),
      typeof(KeyAttribute),
    ];
  }

  protected CSharpCompilation CreateCompilation(params string[] sourceCodes)
  {
    SyntaxTree[] syntaxTrees = sourceCodes
        .Select(code => CSharpSyntaxTree.ParseText(code))
        .ToArray();

    IEnumerable<PortableExecutableReference> references = new[]
    {
        MetadataReference.CreateFromFile(typeof(object).Assembly.Location),
    }
    .Concat(TypesForAdditionalAssemblies.Select(t => MetadataReference.CreateFromFile(t.Assembly.Location)));

    CSharpCompilation compilation = CSharpCompilation.Create(
        assemblyName: "Tests",
        syntaxTrees: syntaxTrees,
        references: references,
        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
    );

    return compilation;
  }

  protected GeneratorDriverRunResult GetGenerationResult(params string[] sourceCodes)
  {
    var compilation = CreateCompilation(sourceCodes);

    var generator = new EntityGenerator();

    GeneratorDriver driver = CSharpGeneratorDriver.Create(generator);

    driver = driver.RunGeneratorsAndUpdateCompilation(compilation, out var outputCompilation, out var diagnostics);

    return driver.GetRunResult();
  }

  protected async Task VerifyGeneratedCode(params string[] sourceCodes)
  {
    await VerifyGeneratedCode(0, sourceCodes);
  }

  protected async Task VerifyGeneratedCode(int index, params string[] sourceCodes)
  {
    await VerifyGeneratedCode(index, true, sourceCodes);
  }

  protected async Task VerifyGeneratedCode(int index, bool checkErrors = true, params string[] sourceCodes)
  {
    var generationResults = GetGenerationResult(sourceCodes);

    generationResults.Results[0].GeneratedSources.Should().HaveCountGreaterThan(0, "Source code of IEntity interface was not generated");

    if (checkErrors)
    {
      generationResults.Results[0].Diagnostics.Should().BeEmpty();
    }

    await Verify(generationResults.Results[0].GeneratedSources[index].SourceText);
  }

  protected async Task VerifyError(params string[] sourceCodes)
  {
    var generationResults = GetGenerationResult(sourceCodes);

    await Verify(generationResults.Results[0].Diagnostics);
  }

  protected static async Task Verify(object item)
  {
    await Verifier.Verify(item).UseDirectory("Snapshots");
  }
}
