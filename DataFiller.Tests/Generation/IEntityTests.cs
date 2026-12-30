namespace DataFiller.Tests.Generation;

public class IEntityTests : GeneratorTestBase
{
  [Fact]
  public async Task PropertiesOfSimpleTypes()
  {
    await VerifyGeneratedCode(@"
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

  [Fact]
  public async Task PropertiesOfGenericTypes()
  {
    await VerifyGeneratedCode(@"
using DataFiller;
using System.Collections.Generic;

namespace SomeNamespace
{
    [Entity]
    public partial class Product
    {
        public AutoVariable<List<int>> Ids { get; set; }
        public Variable<Dictionary<string, HashSet<int>>> Values { get; set; }
    }
}
");
  }

  [Fact]
  public async Task NonVariableProperties()
  {
    await VerifyGeneratedCode(@"
using DataFiller;

namespace SomeNamespace
{
    [Entity]
    public partial class Product
    {
        public AutoVariable<long> Id { get; set; }
        public Variable<string> Name { get; set; }
        public BindableVariable<long> CategoryId { get; set; }
        public int Code { get; set; }
        public string Result { get; set; }
    }
}
");
  }
}
