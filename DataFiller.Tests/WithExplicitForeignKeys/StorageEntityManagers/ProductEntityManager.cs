using Bogus;
using DataFiller.Tests.WithExplicitForeignKeys.Storage;
using DataFiller.Tests.WithExplicitForeignKeys.StorageEntities;

namespace DataFiller.Tests.WithExplicitForeignKeys.StorageEntityManagers;

internal class ProductEntityManager : EntityManager<ProductEntity>
{
  private readonly Faker _faker = new();
  private readonly StorageContext _db;

  public ProductEntityManager(StorageContext db)
  {
    _db = db ?? throw new ArgumentNullException(nameof(db));
  }

  public override async Task InitializeAsync(ProductEntity entity, EntitiesInitializationContext context, CancellationToken cancellationToken)
  {
    entity.Name.SetIfNecessary(_faker.Commerce.Product());
    entity.Price.SetIfNecessary(10.0M);
  }

  public override async Task CreateAsync(ProductEntity entity, EntitiesCreationContext context, CancellationToken cancellationToken)
  {
    Product product = new()
    {
      Name = entity.Name.GetValue(),
      CategoryId = entity.CategoryId.GetValue(),
      Price = entity.Price.GetValue(),
    };

    _db.Products.Add(product);

    await _db.SaveChangesAsync(cancellationToken);

    entity.Id.Set(product.Id);
  }

  public override async Task DeleteAsync(ProductEntity entity, EntitiesDeletingContext context, CancellationToken cancellationToken)
  {
    var product = await _db.Products.FindAsync([entity.Id.GetValue()], cancellationToken);

    if (product != null) 
    {
      _db.Products.Remove(product);

      await _db.SaveChangesAsync(cancellationToken);
    }
  }
}
