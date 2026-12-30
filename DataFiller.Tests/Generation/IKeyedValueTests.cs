namespace DataFiller.Tests.Generation;

public class IKeyedValueTests : GeneratorTestBase
{
  [Fact]
  public async Task SingleKey()
  {
    await VerifyGeneratedCode(@"
using DataFiller;
using System.ComponentModel.DataAnnotations;

namespace SomeNamespace
{
    [Entity]
    public partial class Product
    {
        [Key]
        public AutoVariable<long> Id { get; set; }
        public Variable<string> Name { get; set; }
        public BindableVariable<long> CategoryId { get; set; }
    }
}
");
  }

}
