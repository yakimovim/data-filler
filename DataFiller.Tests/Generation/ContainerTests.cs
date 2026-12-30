namespace DataFiller.Tests.Generation;

public class ContainerTests : GeneratorTestBase
{
  [Fact]
  public async Task SimpleClass()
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
  public async Task SimpleStruct()
  {
    await VerifyGeneratedCode(@"
using DataFiller;

namespace SomeNamespace
{
    [Entity]
    public partial struct Product
    {
        public AutoVariable<long> Id { get; set; }
        public Variable<string> Name { get; set; }
        public BindableVariable<long> CategoryId { get; set; }
    }
}
");
  }

  [Fact]
  public async Task SimpleRecord()
  {
    await VerifyGeneratedCode(@"
using DataFiller;

namespace SomeNamespace
{
    [Entity]
    public partial record Product
    {
        public AutoVariable<long> Id { get; set; }
        public Variable<string> Name { get; set; }
        public BindableVariable<long> CategoryId { get; set; }
    }
}
");
  }

  [Fact]
  public async Task GenericClass()
  {
    await VerifyGeneratedCode(@"
using DataFiller;

namespace SomeNamespace
{
    [Entity]
    public partial class Product<T>
    {
        public AutoVariable<long> Id { get; set; }
        public Variable<T> Name { get; set; }
        public BindableVariable<long> CategoryId { get; set; }
    }
}
");
  }

  [Fact]
  public async Task InnerClass()
  {
    await VerifyGeneratedCode(@"
using DataFiller;

namespace SomeNamespace
{
    public partial class Container
    {
        [Entity]
        public partial class Product
        {
            public AutoVariable<long> Id { get; set; }
            public Variable<string> Name { get; set; }
            public BindableVariable<long> CategoryId { get; set; }
        }
    }
}
");
  }
}
