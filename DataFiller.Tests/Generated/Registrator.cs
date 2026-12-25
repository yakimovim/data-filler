using DataFiller.Tests.Generated.Storage;
using DataFiller.Tests.Generated.StorageEntities;
using DataFiller.Tests.Generated.StorageEntityManagers;
using Microsoft.Extensions.DependencyInjection;

namespace DataFiller.Tests.Generated;

internal static class Registrator
{
  public static ServiceCollection RegisteredServices(ServiceCollection collection)
  {
    collection.AddDbContext<StorageContext>(ServiceLifetime.Scoped);

    collection.AddTransient<EntityManager<UserEntity>, UserEntityManager>();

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
