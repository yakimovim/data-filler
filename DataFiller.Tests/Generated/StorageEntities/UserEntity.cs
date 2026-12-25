namespace DataFiller.Tests.Generated.StorageEntities;

[Entity]
internal partial class UserEntity : IKeyedEntity<long>
{
  public AutoVariable<long> Id { get; set; }
  public Variable<string> Name { get; set; }
  public OptionalVariable<long?> ParentId { get; set; }

  public long GetKeyValue() => Id.GetValue();
}
