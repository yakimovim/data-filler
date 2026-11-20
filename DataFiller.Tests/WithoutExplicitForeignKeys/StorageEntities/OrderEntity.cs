namespace DataFiller.Tests.WithoutExplicitForeignKeys.StorageEntities;

internal class OrderEntity : IEntity, IKeyedEntity<long>
{
  public AutoVariable<long> Id { get; set; } = new();
  public Variable<long> CustomerId { get; set; } = new();
  public Variable<DateTimeOffset> Date { get; set; } = new();

  public long GetKeyValue() => Id.GetValue();

  public IEnumerable<IVariable> GetVariables()
  {
    yield return Id;
    yield return CustomerId;
    yield return Date;
  }
}
