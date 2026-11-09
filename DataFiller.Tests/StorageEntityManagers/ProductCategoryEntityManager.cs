using Bogus;
using DataFiller.Tests.Storage;
using DataFiller.Tests.StorageEntities;

namespace DataFiller.Tests.StorageEntityManagers;

internal class ProductCategoryEntityManager : EntityManager<ProductCategoryEntity>
{
  private readonly Faker _faker = new();
  private readonly StorageContext _db;

  public ProductCategoryEntityManager(StorageContext db)
  {
    _db = db ?? throw new ArgumentNullException(nameof(db));
  }

  public override async Task InitializeAsync(ProductCategoryEntity entity, CancellationToken cancellationToken)
  {
    entity.Name.SetIfNecessary(_faker.Commerce.Categories(1)[0]);
  }

  public override async Task CreateAsync(ProductCategoryEntity entity, CancellationToken cancellationToken)
  {
    ProductCategory productCategory = new()
    {
      Name = entity.Name.GetValue()
    };

    _db.ProductCategories.Add(productCategory);

    await _db.SaveChangesAsync(cancellationToken);

    entity.Id.Set(productCategory.Id);
  }

  public override async Task DeleteAsync(ProductCategoryEntity entity, CancellationToken cancellationToken)
  {
    var productCategory = await _db.ProductCategories.FindAsync([entity.Id.GetValue()], cancellationToken);

    if (productCategory != null) 
    {
      _db.ProductCategories.Remove(productCategory);

      await _db.SaveChangesAsync(cancellationToken);
    }
  }
}
