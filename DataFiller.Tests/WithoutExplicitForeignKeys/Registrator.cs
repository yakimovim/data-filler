using DataFiller.Tests.WithoutExplicitForeignKeys.Storage;
using DataFiller.Tests.WithoutExplicitForeignKeys.StorageEntities;
using DataFiller.Tests.WithoutExplicitForeignKeys.StorageEntityManagers;
using Microsoft.Extensions.DependencyInjection;

namespace DataFiller.Tests.WithoutExplicitForeignKeys;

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
