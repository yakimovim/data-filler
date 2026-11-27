namespace DataFiller.Tests.Loops.StorageEntities;

internal class UserEntity : IEntity, IKeyedEntity<long>
{
  public AutoVariable<long> Id { get; set; } = new();
  public Variable<string> Name { get; set; } = new();
  public OptionalVariable<long?> ParentId { get; set; } = new();

  public long GetKeyValue() => Id.GetValue();

  public IEnumerable<IVariable> GetVariables()
  {
    yield return Id;
    yield return Name;
    yield return ParentId;
  }
}
