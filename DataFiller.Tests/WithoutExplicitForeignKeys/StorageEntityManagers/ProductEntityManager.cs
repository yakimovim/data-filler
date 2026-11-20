using Bogus;
using DataFiller.Tests.WithoutExplicitForeignKeys.Storage;
using DataFiller.Tests.WithoutExplicitForeignKeys.StorageEntities;

namespace DataFiller.Tests.WithoutExplicitForeignKeys.StorageEntityManagers;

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
    var productCategory = context.GetForBinding<ProductCategory>(entity.CategoryId);

    Product product = new()
    {
      Name = entity.Name.GetValue(),
      Category = productCategory,
      Price = entity.Price.GetValue(),
    };

    _db.Products.Add(product);

    context.Items[entity] = product;

  }

  public override async Task CreatedAsync(ProductEntity entity, EntitiesCreationContext context, CancellationToken cancellationToken)
  {
    var product = context.Get<Product>(entity);

    entity.Id.Set(product.Id);
  }

  public override async Task DeleteAsync(ProductEntity entity, EntitiesDeletingContext context, CancellationToken cancellationToken)
  {
    var product = await _db.Products.FindAsync([entity.Id.GetValue()], cancellationToken);

    if (product != null) 
    {
      _db.Products.Remove(product);
    }
  }
}
