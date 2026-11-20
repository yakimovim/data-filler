using Bogus;
using DataFiller.Tests.WithExplicitForeignKeys.Storage;
using DataFiller.Tests.WithExplicitForeignKeys.StorageEntities;

namespace DataFiller.Tests.WithExplicitForeignKeys.StorageEntityManagers;

internal class CustomerEntityManager : EntityManager<CustomerEntity>
{
  private readonly StorageContext _db;

  public CustomerEntityManager(StorageContext db)
  {
    _db = db ?? throw new ArgumentNullException(nameof(db));
  }

  public override async Task InitializeAsync(CustomerEntity entity, EntitiesInitializationContext context, CancellationToken cancellationToken)
  {
    var faker = new Faker();

    entity.Name.SetIfNecessary(faker.Person.UserName);
  }

  public override async Task CreateAsync(CustomerEntity entity, EntitiesCreationContext context, CancellationToken cancellationToken)
  {
    Customer customer = new()
    {
      Name = entity.Name.GetValue(),
    };

    _db.Customers.Add(customer);

    await _db.SaveChangesAsync(cancellationToken);

    entity.Id.Set(customer.Id);
  }

  public override async Task DeleteAsync(CustomerEntity entity, EntitiesDeletingContext context, CancellationToken cancellationToken)
  {
    var customer = await _db.Customers.FindAsync([entity.Id.GetValue()], cancellationToken);

    if (customer != null) 
    {
      _db.Customers.Remove(customer);

      await _db.SaveChangesAsync(cancellationToken);
    }
  }
}
