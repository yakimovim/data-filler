namespace DataFiller.Tests.WithoutExplicitForeignKeys.StorageEntities;

internal class OrderItemEntity : IEntity, IKeyedEntity<int>
{
  public AutoVariable<int> Id { get; set; } = new();
  public Variable<long> OrderId { get; set; } = new();
  public Variable<int> ProductId { get; set; } = new();
  public Variable<int> Quantity { get; set; } = new();

  public int GetKeyValue() => Id.GetValue();

  public IEnumerable<IVariable> GetVariables()
  {
    yield return Id;
    yield return OrderId;
    yield return ProductId;
    yield return Quantity;
  }
}
