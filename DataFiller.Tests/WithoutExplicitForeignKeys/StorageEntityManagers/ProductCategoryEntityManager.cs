using Bogus;
using DataFiller.Tests.WithoutExplicitForeignKeys.Storage;
using DataFiller.Tests.WithoutExplicitForeignKeys.StorageEntities;

namespace DataFiller.Tests.WithoutExplicitForeignKeys.StorageEntityManagers;

internal class ProductCategoryEntityManager : EntityManager<ProductCategoryEntity>
{
  private readonly Faker _faker = new();
  private readonly StorageContext _db;

  public ProductCategoryEntityManager(StorageContext db)
  {
    _db = db ?? throw new ArgumentNullException(nameof(db));
  }

  public override async Task InitializeAsync(ProductCategoryEntity entity, EntitiesInitializationContext context, CancellationToken cancellationToken)
  {
    entity.Name.SetIfNecessary(_faker.Commerce.Categories(1)[0]);
  }

  public override async Task CreateAsync(ProductCategoryEntity entity, EntitiesCreationContext context, CancellationToken cancellationToken)
  {
    ProductCategory productCategory = new()
    {
      Name = entity.Name.GetValue()
    };

    _db.ProductCategories.Add(productCategory);

    context.Items[entity] = productCategory;

    entity.Id.Set(productCategory.Id);
  }

  public override async Task CreatedAsync(ProductCategoryEntity entity, EntitiesCreationContext context, CancellationToken cancellationToken)
  {
    var productCategory = context.Get<ProductCategory>(entity);

    entity.Id.Set(productCategory!.Id);
  }

  public override async Task DeleteAsync(ProductCategoryEntity entity, EntitiesDeletingContext context, CancellationToken cancellationToken)
  {
    var productCategory = await _db.ProductCategories.FindAsync([entity.Id.GetValue()], cancellationToken);

    if (productCategory != null) 
    {
      _db.ProductCategories.Remove(productCategory);
    }
  }
}
