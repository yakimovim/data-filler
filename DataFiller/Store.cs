using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DataFiller;

public abstract class Store
{
	protected readonly HashSet<IEntity> _entities = new HashSet<IEntity>();

	protected readonly Dictionary<IEntity, EntityManager> _managers = new Dictionary<IEntity, EntityManager>();

	protected readonly Dictionary<IEntity, HashSet<IEntity>> _dependencies = new Dictionary<IEntity, HashSet<IEntity>>();

	protected void AddDependency(IEntity sourceEntity, IEntity targetEntity)
	{
		if (!_dependencies.ContainsKey(sourceEntity)) 
		{
			_dependencies[sourceEntity] = new HashSet<IEntity>();
		}

		_dependencies[sourceEntity].Add(targetEntity);
	}

	public TEntity Add<TEntity>(TEntity entity)
		where TEntity : IEntity
	{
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
		var queue = new Queue<IEntity>(_entities);

		while(queue.Count > 0)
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

	public async Task CleanAsync(CancellationToken cancellationToken) { }
}
