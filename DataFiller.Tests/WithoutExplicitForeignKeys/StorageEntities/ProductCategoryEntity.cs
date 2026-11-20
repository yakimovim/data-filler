namespace DataFiller.Tests.WithoutExplicitForeignKeys.StorageEntities;

internal class ProductCategoryEntity : IEntity, IKeyedEntity<int>
{
  public AutoVariable<int> Id { get; } = new();
  public Variable<string> Name { get; } = new();

  public int GetKeyValue() => Id.GetValue();

  public IEnumerable<IVariable> GetVariables()
  {
    yield return Id;
    yield return Name;
  }
}
