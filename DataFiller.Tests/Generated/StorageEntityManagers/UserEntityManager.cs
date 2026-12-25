using Bogus;
using DataFiller.Tests.Generated.Storage;
using DataFiller.Tests.Generated.StorageEntities;

namespace DataFiller.Tests.Generated.StorageEntityManagers;

internal class UserEntityManager : EntityManager<UserEntity>
{
  private readonly StorageContext _db;

  public UserEntityManager(StorageContext db)
  {
    _db = db ?? throw new ArgumentNullException(nameof(db));
  }

  public override async Task InitializeAsync(UserEntity entity, EntitiesInitializationContext context, CancellationToken cancellationToken)
  {
    var faker = new Faker();

    entity.Name.SetIfNecessary(faker.Person.UserName);
  }

  public override async Task CreateAsync(UserEntity entity, EntitiesCreationContext context, CancellationToken cancellationToken)
  {
    User user = new()
    {
      Name = entity.Name.GetValue(),
      ParentId = entity.ParentId.GetValue()
    };

    _db.Users.Add(user);

    await _db.SaveChangesAsync(cancellationToken);

    entity.Id.Set(user.Id);
  }

  public override async Task DeleteAsync(UserEntity entity, EntitiesDeletingContext context, CancellationToken cancellationToken)
  {
    var customer = await _db.Users.FindAsync([entity.Id.GetValue()], cancellationToken);

    if (customer != null) 
    {
      _db.Users.Remove(customer);

      await _db.SaveChangesAsync(cancellationToken);
    }
  }
}
