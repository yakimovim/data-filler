namespace DataFiller.Tests.WithoutExplicitForeignKeys.StorageEntities;

internal class CustomerEntity : IEntity, IKeyedEntity<long>
{
  public AutoVariable<long> Id { get; set; } = new();
  public Variable<string> Name { get; set; } = new();

  public long GetKeyValue() => Id.GetValue();

  public IEnumerable<IVariable> GetVariables()
  {
    yield return Id;
    yield return Name;
  }
}
