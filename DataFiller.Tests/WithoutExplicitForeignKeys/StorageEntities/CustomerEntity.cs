namespace DataFiller.Tests.WithoutExplicitForeignKeys.StorageEntities;

internal class CustomerEntity : IEntity, IKeyedEntity<long>
{
  public AutoVariable<long> IdVar { get; set; } = new();
  public Variable<string> NameVar { get; set; } = new();

  public long Id { get => IdVar.GetValue(); }
  public string Name
  {
    get => NameVar.GetValue();
    set { NameVar.Set(value); }
  }

  public long GetKeyValue() => IdVar.GetValue();

  public IEnumerable<IVariable> GetVariables()
  {
    yield return IdVar;
    yield return NameVar;
  }
}
