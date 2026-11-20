namespace DataFiller.Tests.WithoutExplicitForeignKeys.StorageEntities;

internal class ProductEntity : IEntity, IKeyedEntity<int>
{
  public AutoVariable<int> Id { get; set; } = new();
  public Variable<string> Name { get; set; } = new();
  public OptionalVariable<int?> CategoryId { get; set; } = new();
  public Variable<decimal> Price { get; set; } = new();

  public int GetKeyValue() => Id.GetValue();

  public IEnumerable<IVariable> GetVariables()
  {
    yield return Id;
    yield return Name;
    yield return CategoryId;
    yield return Price;
  }
}
