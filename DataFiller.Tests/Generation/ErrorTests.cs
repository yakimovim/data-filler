namespace DataFiller.Tests.Generation;

public class ErrorTests : GeneratorTestBase
{
  [Fact]
  public async Task GenerationForNonPartialClass()
  {
    await VerifyError(@"
using DataFiller;

namespace SomeNamespace;

[Entity]
public class SimpleClass
{
    public AutoVariable<long> Id { get; set; }
}
");
  }

  [Fact]
  public async Task GenerationForNonPartialContainer()
  {
    await VerifyError(@"
using DataFiller;

namespace SomeNamespace;

public class Container
{
    [Entity]
    public partial class SimpleClass
    {
        public AutoVariable<long> Id { get; set; }
    }
}
");
  }
}
