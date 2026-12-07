using DataFiller.Tests.WithoutExplicitForeignKeys.Storage;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics;

namespace DataFiller.Tests.WithoutExplicitForeignKeys;

internal class TestStore : Store
{
  private readonly IServiceProvider _serviceProvider;

  public TestStore(IServiceProvider serviceProvider)
  {
    _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
  }

  protected override EntityManager GetEntityManager(IEntity entity)
  {
    Debug.Assert(entity != null);

    var entityType = entity.GetType();

    var genericEntityManagerType = typeof(EntityManager<>);

    var entityManagerType = genericEntityManagerType.MakeGenericType(entityType);

    return (EntityManager)_serviceProvider.GetRequiredService(entityManagerType);
  }

  protected override async Task OnEntitiesCreatedAsync(EntitiesCreationContext context, CancellationToken cancellationToken)
  {
    var db = _serviceProvider.GetRequiredService<StorageContext>();

    await db.SaveChangesAsync(cancellationToken);
  }

  protected override async Task OnEntitiesDeletedAsync(EntitiesDeletingContext context, CancellationToken cancellationToken)
  {
    var db = _serviceProvider.GetRequiredService<StorageContext>();

    await db.SaveChangesAsync(cancellationToken);
  }
}
