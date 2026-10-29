using System;
using System.Threading;
using System.Threading.Tasks;

namespace DataFiller;

public abstract class EntityManager
{
	private protected EntityManager() { }

	internal abstract Task InitializeEntityAsync(IEntity entity, CancellationToken cancellationToken);
	internal abstract Task CreateEntityAsync(IEntity entity, CancellationToken cancellationToken);
	internal abstract Task DeleteEntityAsync(IEntity entity, CancellationToken cancellationToken);
}

public abstract class EntityManager<TEntity> : EntityManager
	where TEntity : IEntity
{
	protected EntityManager() : base() { }

	public abstract Task InitializeAsync(TEntity entity, CancellationToken cancellationToken);
	public abstract Task CreateAsync(TEntity entity, CancellationToken cancellationToken);
	public abstract Task DeleteAsync(TEntity entity, CancellationToken cancellationToken);

	internal override async Task InitializeEntityAsync(IEntity entity, CancellationToken cancellationToken)
	{
		if (entity is null)
		{
			throw new ArgumentNullException(nameof(entity));
		}
		if (entity is not TEntity typedEntity)
		{
			throw new ArgumentException($"Entity is not of type {typeof(TEntity).Name}", nameof(entity));
		}

		await InitializeAsync(typedEntity, cancellationToken);
	}

	internal override async Task CreateEntityAsync(IEntity entity, CancellationToken cancellationToken)
	{
		if (entity is null)
		{
			throw new ArgumentNullException(nameof(entity));
		}
		if (entity is not TEntity typedEntity)
		{
			throw new ArgumentException($"Entity is not of type {typeof(TEntity).Name}", nameof(entity));
		}

		await CreateAsync(typedEntity, cancellationToken);
	}

	internal override async Task DeleteEntityAsync(IEntity entity, CancellationToken cancellationToken)
	{
		if (entity is null)
		{
			throw new ArgumentNullException(nameof(entity));
		}
		if (entity is not TEntity typedEntity)
		{
			throw new ArgumentException($"Entity is not of type {typeof(TEntity).Name}", nameof(entity));
		}

		await DeleteAsync(typedEntity, cancellationToken);
	}
}
