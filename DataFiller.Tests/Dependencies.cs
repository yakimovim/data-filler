using DataFiller.Tests.Storage;
using DataFiller.Tests.StorageEntities;
using DataFiller.Tests.StorageEntityManagers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace DataFiller.Tests
{
  internal static class Dependencies
  {
    private readonly static object _lock = new object();

    private static IServiceProvider? _serviceProvider;

    public static IServiceProvider Services
    {
      get
      {
        if (_serviceProvider == null)
        {
          lock(_lock)
          {
            if (_serviceProvider == null)
            {
              _serviceProvider = RegisteredServices();
            }
          }
        }

        return _serviceProvider!;
      }
    }

    private static IServiceProvider? RegisteredServices()
    {
      var collection = new ServiceCollection();

      collection.AddDbContext<StorageContext>(ServiceLifetime.Scoped);

      collection.AddTransient<EntityManager<ProductCategoryEntity>, ProductCategoryEntityManager>();
      collection.AddTransient<EntityManager<ProductEntity>, ProductEntityManager>();
      collection.AddTransient<EntityManager<CustomerEntity>, CustomerEntityManager>();
      collection.AddTransient<EntityManager<OrderEntity>, OrderEntityManager>();
      collection.AddTransient<EntityManager<OrderItemEntity>, OrderItemEntityManager>();

      collection.AddScoped<FakeTimeProvider>();
      collection.AddScoped<TimeProvider>(services => services.GetRequiredService<FakeTimeProvider>());

      collection.AddScoped<TestStore>();

      var serviceProvider = collection.BuildServiceProvider();

      using var scope = serviceProvider.CreateScope();

      var db = scope.ServiceProvider.GetRequiredService<StorageContext>();

      db.Database.EnsureDeleted();
      db.Database.EnsureCreated();

      return serviceProvider;
    }
  }
}
