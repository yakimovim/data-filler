using DataFiller.Tests.WithExplicitForeignKeys.Storage;
using DataFiller.Tests.WithExplicitForeignKeys.StorageEntities;
using DataFiller.Tests.WithExplicitForeignKeys.StorageEntityManagers;
using Microsoft.Extensions.DependencyInjection;

namespace DataFiller.Tests.WithExplicitForeignKeys;

internal static class Registrator
{
  public static ServiceCollection RegisteredServices(ServiceCollection collection)
  {
    collection.AddDbContext<StorageContext>(ServiceLifetime.Scoped);

    collection.AddTransient<EntityManager<ProductCategoryEntity>, ProductCategoryEntityManager>();
    collection.AddTransient<EntityManager<ProductEntity>, ProductEntityManager>();
    collection.AddTransient<EntityManager<CustomerEntity>, CustomerEntityManager>();
    collection.AddTransient<EntityManager<OrderEntity>, OrderEntityManager>();
    collection.AddTransient<EntityManager<OrderItemEntity>, OrderItemEntityManager>();

    collection.AddScoped<TestStore>();

    return collection;
  }

  public static void InitializeServices(IServiceProvider serviceProvider)
  {
    using var scope = serviceProvider.CreateScope();

    var db = scope.ServiceProvider.GetRequiredService<StorageContext>();

    db.Database.EnsureDeleted();
    db.Database.EnsureCreated();
  }
}
