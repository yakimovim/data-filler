namespace DataFiller.Tests.Generation;

public class IEntityTests : GeneratorTestBase
{
  [Fact]
  public async Task PropertiesOfSimpleTypes()
  {
    await VerifyReadOnlyInterface(@"
using DataFiller;

namespace SomeNamespace
{
    [Entity]
    public partial class Product
    {
        public AutoVariable<long> Id { get; set; }
        public Variable<string> Name { get; set; }
        public BindableVariable<long> CategoryId { get; set; }
    }
}
");
  }
}
