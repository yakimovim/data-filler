namespace DataFiller.Tests.Generation;

public class IKeyedEntityTests : GeneratorTestBase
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

  [Fact]
  public async Task SeveralKeys_NoKeyedEntityGeneration()
  {
    await VerifyGeneratedCode(@"
using DataFiller;
using System.ComponentModel.DataAnnotations;

namespace SomeNamespace
{
    [Entity(SuppressKeyedEntityGeneration = true)]
    public partial class UserGroup
    {
        [Key]
        public BindableVariable<long> UserId { get; set; }
        [Key]
        public BindableVariable<long> GroupId { get; set; }
    }
}
");
  }
}
