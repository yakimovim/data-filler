using System;
using System.Threading;
using System.Threading.Tasks;

namespace DataFiller;

public abstract class EntityManager
{
  private protected EntityManager() { }

  internal abstract Task InitializeEntityAsync(IEntity entity, EntitiesInitializationContext context, CancellationToken cancellationToken);
  internal abstract Task CreateEntityAsync(IEntity entity, EntitiesCreationContext context, CancellationToken cancellationToken);
  internal abstract Task CreatedEntityAsync(IEntity entity, EntitiesCreationContext context, CancellationToken cancellationToken);
  internal abstract Task DeleteEntityAsync(IEntity entity, EntitiesDeletingContext context, CancellationToken cancellationToken);
  internal abstract Task DeletedEntityAsync(IEntity entity, EntitiesDeletingContext context, CancellationToken cancellationToken);
}

public abstract class EntityManager<TEntity> : EntityManager
  where TEntity : IEntity
{
  protected EntityManager() : base() { }

  public abstract Task InitializeAsync(TEntity entity, EntitiesInitializationContext context, CancellationToken cancellationToken);
  public abstract Task CreateAsync(TEntity entity, EntitiesCreationContext context, CancellationToken cancellationToken);
  public virtual Task CreatedAsync(TEntity entity, EntitiesCreationContext context, CancellationToken cancellationToken)
    => Task.CompletedTask;

  public abstract Task DeleteAsync(TEntity entity, EntitiesDeletingContext context, CancellationToken cancellationToken);
  public virtual Task DeletedAsync(TEntity entity, EntitiesDeletingContext context, CancellationToken cancellationToken)
    => Task.CompletedTask;

  internal override async Task InitializeEntityAsync(IEntity entity, EntitiesInitializationContext context, CancellationToken cancellationToken)
  {
    await InitializeAsync(GetTypedEntity(entity), context, cancellationToken);
  }

  internal override async Task CreateEntityAsync(IEntity entity, EntitiesCreationContext context, CancellationToken cancellationToken)
  {
    await CreateAsync(GetTypedEntity(entity), context, cancellationToken);
  }

  internal override async Task CreatedEntityAsync(IEntity entity, EntitiesCreationContext context, CancellationToken cancellationToken)
  {
    await CreatedAsync(GetTypedEntity(entity), context, cancellationToken);
  }

  internal override async Task DeleteEntityAsync(IEntity entity, EntitiesDeletingContext context, CancellationToken cancellationToken)
  {
    await DeleteAsync(GetTypedEntity(entity), context, cancellationToken);
  }

  internal override async Task DeletedEntityAsync(IEntity entity, EntitiesDeletingContext context, CancellationToken cancellationToken)
  {
    await DeletedAsync(GetTypedEntity(entity), context, cancellationToken);
  }

  private static TEntity GetTypedEntity(IEntity entity)
  {
    if (entity is null)
    {
      throw new ArgumentNullException(nameof(entity));
    }
    if (entity is not TEntity typedEntity)
    {
      throw new ArgumentException($"Entity is not of type {typeof(TEntity).Name}", nameof(entity));
    }

    return typedEntity;
  }
}
