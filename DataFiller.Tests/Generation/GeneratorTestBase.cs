using DataFiller.Generation;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace DataFiller.Tests.Generation;

public abstract class GeneratorTestBase : VerifyBase
{
  public Type[] TypesForAdditionalAssemblies { get; set; } = Array.Empty<Type>();

  protected GeneratorTestBase()
    : base()
  {
    TypesForAdditionalAssemblies = [
      typeof(EntityAttribute)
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

    driver = driver.RunGeneratorsAndUpdateCompilation(compilation, out _, out _);

    return driver.GetRunResult();
  }

  protected async Task VerifyReadOnlyInterface(params string[] sourceCodes)
  {
    await VerifyReadOnlyInterface(0, sourceCodes);
  }

  protected async Task VerifyReadOnlyInterface(int index, params string[] sourceCodes)
  {
    await VerifyReadOnlyInterface(index, true, sourceCodes);
  }

  protected async Task VerifyReadOnlyInterface(int index, bool checkErrors = true, params string[] sourceCodes)
  {
    var generationResults = GetGenerationResult(sourceCodes);

    generationResults.Results[0].GeneratedSources.Should().HaveCountGreaterThan(0, "Source code of IEntity interface was not generated");

    if (checkErrors)
    {
      generationResults.Results[0].Diagnostics.Should().BeEmpty();
    }

    await Verify(generationResults.Results[0].GeneratedSources[index].SourceText.ToString());
  }

  protected async Task VerifyError(params string[] sourceCodes)
  {
    var generationResults = GetGenerationResult(sourceCodes);

    await Verify(generationResults.Results[0].Diagnostics);
  }

  protected void VerifyInterfaceWasNotGenerated(params string[] sourceCodes)
  {
    var generationResults = GetGenerationResult(sourceCodes);

    // only attributes
    generationResults.Results[0].GeneratedSources.Should().HaveCount(2);
  }

  protected static async Task Verify(object item)
  {
    await Verifier.Verify(item).UseDirectory("Snapshots");
  }
}
