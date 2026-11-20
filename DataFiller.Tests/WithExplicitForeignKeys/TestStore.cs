using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics;

namespace DataFiller.Tests.WithExplicitForeignKeys;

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

    return (EntityManager) _serviceProvider.GetRequiredService(entityManagerType);
  }
}
