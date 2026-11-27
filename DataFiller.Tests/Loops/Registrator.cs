using DataFiller.Tests.Loops.Storage;
using DataFiller.Tests.Loops.StorageEntities;
using DataFiller.Tests.Loops.StorageEntityManagers;
using Microsoft.Extensions.DependencyInjection;

namespace DataFiller.Tests.Loops;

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
