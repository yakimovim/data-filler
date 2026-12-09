using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DataFiller;

public abstract class Store : IDisposable
{
  protected readonly HashSet<IEntity> _entities = new HashSet<IEntity>();

  protected readonly Dictionary<IEntity, EntityManager> _managers = new Dictionary<IEntity, EntityManager>();

  protected readonly Dictionary<IEntity, HashSet<IEntity>> _dependencies = new Dictionary<IEntity, HashSet<IEntity>>();

  private bool _initializationFinished = false;
  private bool _isDisposed;

  private IEnumerable<IEntity>? _creationOrder;
  private EntitiesCreationContext? _entitiesCreationContext;

  protected void AddDependency(IEntity dependentEntity, IEntity dependencyEntity)
  {
    if (!_dependencies.ContainsKey(dependentEntity))
    {
      _dependencies[dependentEntity] = new HashSet<IEntity>();
    }

    _dependencies[dependentEntity].Add(dependencyEntity);
  }

  public TEntity Add<TEntity>(TEntity entity)
    where TEntity : IEntity
  {
    if (_isDisposed)
    {
      throw new InvalidOperationException("Store is already disposed");
    }
    if (_initializationFinished)
    {
      throw new InvalidOperationException($"You can't add more entities after {nameof(ApplyAsync)} is called");
    }

    if (entity is null)
    {
      throw new ArgumentNullException(nameof(entity));
    }

    _entities.Add(entity);

    return entity;
  }

  public TEntity Create<TEntity>()
    where TEntity : IEntity, new()
  {
    var entity = new TEntity();

    return Add(entity);
  }

  protected abstract EntityManager GetEntityManager(IEntity entity);

  public async Task ApplyAsync(CancellationToken cancellationToken)
  {
    if (_isDisposed)
    {
      throw new InvalidOperationException("Store is already disposed");
    }
    if (_initializationFinished)
    {
      return;
    }

    _initializationFinished = true;

    var initializationContext = new EntitiesInitializationContext();

    await OnEntitiesInitializingAsync(initializationContext, cancellationToken);

    await InitializeEntities(initializationContext, cancellationToken);

    await OnEntitiesInitializedAsync(initializationContext, cancellationToken);

    _creationOrder = GetCreationOrder();

    _entitiesCreationContext = new EntitiesCreationContext(
      _creationOrder.ToArray(),
      initializationContext.Items
    );

    await OnEntitiesCreatingAsync(_entitiesCreationContext, cancellationToken);

    await CreateEntities(_entitiesCreationContext, cancellationToken);

    await OnEntitiesCreatedAsync(_entitiesCreationContext, cancellationToken);

    await CreatedEntities(_entitiesCreationContext, cancellationToken);

    await OnAppliedAsync(_entitiesCreationContext, cancellationToken);
  }

  protected virtual Task OnEntitiesInitializingAsync(EntitiesInitializationContext initializationContext, CancellationToken cancellationToken)
    => Task.CompletedTask;

  private async Task InitializeEntities(
    EntitiesInitializationContext context,
    CancellationToken cancellationToken)
  {
    var queue = new Queue<IEntity>(_entities);

    while (queue.Count > 0)
    {
      var entity = queue.Dequeue();

      var manager = GetEntityManager(entity);

      if (manager is null)
      {
        throw new InvalidOperationException($"There is no manager for type {entity.GetType().Name}");
      }

      _managers[entity] = manager;

      await manager.InitializeEntityAsync(entity, context, cancellationToken);

      var variables = entity.GetVariables();

      var boundVariables = variables.Where(v => v.IsBound);

      var bindings = boundVariables.Select(v => v.Binding);

      var boundObjects = bindings.Select(b => b.GetBoundObject());

      var boundEntities = boundObjects.OfType<IEntity>();

      foreach (var boundEntity in boundEntities)
      {
        AddDependency(entity, boundEntity);

        if (_entities.Add(boundEntity))
        {
          queue.Enqueue(boundEntity);
        }
      }
    }

  }

  protected virtual Task OnEntitiesInitializedAsync(EntitiesInitializationContext initializationContext, CancellationToken cancellationToken)
    => Task.CompletedTask;

  private IEnumerable<IEntity> GetCreationOrder()
  {
    var nodes = new HashSet<IEntity>(_entities);

    var edges = new Dictionary<IEntity, HashSet<IEntity>>(
      _dependencies.ToDictionary(
        p => p.Key,
        p => new HashSet<IEntity>(p.Value)
      )
    );

    try
    {
      return TopologicalSorter.Sort<IEntity>(nodes, edges);
    }
    catch (CycleException<IEntity> ex)
    {
      throw ConstructEntitiesCycleException(ex);
    }
  }

  private static EntitiesCycleException ConstructEntitiesCycleException(CycleException<IEntity> ex)
  {
    var cycle = new LinkedList<EntityWithVariable>();

    var cycleItems = ex.CycleItems.ToArray();

    for(int i = 0; i < cycleItems.Length - 1; i++)
    {
      var entity = cycleItems[i];
      var nextEntity = cycleItems[i + 1];

      var boundVariables = entity.GetVariables().Where(v => v.IsBound);

      var boundWithNextVariable = boundVariables.First(v => object.Equals(nextEntity, v.Binding.GetBoundObject()));

      cycle.AddLast(new EntityWithVariable(entity, boundWithNextVariable));
    }

    cycle.AddLast(cycle.First.Value);

    return new EntitiesCycleException(cycle);
  }

  [MemberNotNull(nameof(_creationOrder))]
  private void CheckCreationOrderExists()
  {
    if (_creationOrder is null)
    {
      throw new InvalidOperationException("Creation order must already exist");
    }
  }

  protected virtual Task OnEntitiesCreatingAsync(EntitiesCreationContext initializationContext, CancellationToken cancellationToken)
    => Task.CompletedTask;

  private async Task CreateEntities(EntitiesCreationContext context, CancellationToken cancellationToken)
  {
    CheckCreationOrderExists();

    foreach (var entity in _creationOrder)
    {
      var manager = _managers[entity];

      await manager.CreateEntityAsync(entity, context, cancellationToken);
    }
  }

  protected virtual Task OnEntitiesCreatedAsync(EntitiesCreationContext context, CancellationToken cancellationToken)
    => Task.CompletedTask;

  private async Task CreatedEntities(EntitiesCreationContext context, CancellationToken cancellationToken)
  {
    CheckCreationOrderExists();

    foreach (var entity in _creationOrder)
    {
      var manager = _managers[entity];

      await manager.CreatedEntityAsync(entity, context, cancellationToken);
    }
  }

  protected virtual Task OnAppliedAsync(EntitiesCreationContext entitiesCreationContext, CancellationToken cancellationToken)
    => Task.CompletedTask;

  public async Task CleanAsync(CancellationToken cancellationToken)
  {
    if (_isDisposed)
    {
      throw new InvalidOperationException("Store is already disposed");
    }
    if (!_initializationFinished)
    {
      throw new InvalidOperationException($"You can't make cleanup before {nameof(ApplyAsync)} is called");
    }

    var deletingContext = new EntitiesDeletingContext(
      _creationOrder.ToArray(),
      _entitiesCreationContext?.Items
    );

    await OnEntitiesDeletingAsync(deletingContext, cancellationToken);

    await DeleteEntities(deletingContext, cancellationToken);

    await OnEntitiesDeletedAsync(deletingContext, cancellationToken);

    await DeletedEntities(deletingContext, cancellationToken);

    await OnCleanedAsync(deletingContext, cancellationToken);
  }

  protected virtual Task OnEntitiesDeletingAsync(EntitiesDeletingContext deletingContext, CancellationToken cancellationToken)
    => Task.CompletedTask;

  private async Task DeleteEntities(EntitiesDeletingContext context, CancellationToken cancellationToken)
  {
    CheckCreationOrderExists();

    foreach (var entity in _creationOrder.Reverse())
    {
      var manager = _managers[entity];

      await manager.DeleteEntityAsync(entity, context, cancellationToken);
    }
  }

  private async Task DeletedEntities(EntitiesDeletingContext context, CancellationToken cancellationToken)
  {
    CheckCreationOrderExists();

    foreach (var entity in _creationOrder.Reverse())
    {
      var manager = _managers[entity];

      await manager.DeletedEntityAsync(entity, context, cancellationToken);
    }
  }

  protected virtual Task OnCleanedAsync(EntitiesDeletingContext deletingContext, CancellationToken cancellationToken)
  => Task.CompletedTask;

  protected virtual Task OnEntitiesDeletedAsync(EntitiesDeletingContext context, CancellationToken cancellationToken)
    => Task.CompletedTask;

  protected virtual void Dispose(bool disposing)
  {
    if (!_isDisposed)
    {
      if (disposing)
      {
        foreach (var manager in _managers.OfType<IDisposable>())
        {
          manager.Dispose();
        }

        foreach (var entity in _entities.OfType<IDisposable>())
        {
          entity.Dispose();
        }
      }

      _isDisposed = true;
    }
  }

  public void Dispose()
  {
    // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
    Dispose(disposing: true);
    GC.SuppressFinalize(this);
  }
}
