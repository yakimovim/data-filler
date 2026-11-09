namespace DataFiller.Tests.StorageEntities;

internal class ProductCategoryEntity : IEntity
{
  public AutoVariable<int> Id { get; } = new();
  public Variable<string> Name { get; } = new();

  public IEnumerable<IVariable> GetVariables()
  {
    yield return Id;
    yield return Name;
  }
}
