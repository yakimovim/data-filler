using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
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

		await InitializeEntities(cancellationToken);

		_creationOrder = GetCreationOrder();

		await CreateEntities(cancellationToken);
	}

	private async Task InitializeEntities(CancellationToken cancellationToken)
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

			await manager.InitializeEntityAsync(entity, cancellationToken);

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

	private IEnumerable<IEntity> GetCreationOrder()
	{
		var creationOrder = new LinkedList<IEntity>();

		var nodes = new HashSet<IEntity>(_entities);

		var edges = new Dictionary<IEntity, HashSet<IEntity>>(
			_dependencies.ToDictionary(
				p => p.Key,
				p => new HashSet<IEntity>(p.Value)
			)
		);

		while(nodes.Any())
		{
			var firstNode = nodes.First();

			var dfsStack = new Stack<IEntity>();
			dfsStack.Push(firstNode);

			var visitedNodes = new HashSet<IEntity> {
				firstNode
			};

			while(dfsStack.Any())
			{
				var currentNode = dfsStack.Peek();

				if (edges.ContainsKey(currentNode))
				{
					var targetNodes = edges[currentNode];

          var nextNode = targetNodes.First();

          if (visitedNodes.Contains(nextNode))
          {
            throw new InvalidDataException("Variables have binding loop");
          }

          visitedNodes.Add(nextNode);

          dfsStack.Push(nextNode);

          targetNodes.Remove(nextNode);

          if (!targetNodes.Any())
          {
            edges.Remove(currentNode);
          }
        }
        else
				{
					dfsStack.Pop();
					creationOrder.AddLast(currentNode);
				}
			}
		}

		return creationOrder;
	}

	private async Task CreateEntities(CancellationToken cancellationToken)
	{
    Debug.Assert(_creationOrder is not null);
    
    foreach (var entity in _creationOrder)
		{
			var manager = _managers[entity];

			await manager.CreateEntityAsync(entity, cancellationToken);
		}
	}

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

    Debug.Assert(_creationOrder is not null);

    foreach (var entity in _creationOrder.Reverse())
    {
      var manager = _managers[entity];

      await manager.DeleteEntityAsync(entity, cancellationToken);
    }
  }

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
