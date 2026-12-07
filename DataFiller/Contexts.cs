using System.Collections;
using System.Collections.Generic;

namespace DataFiller;

public abstract class EntitiesPipelineContext
{
  public Hashtable Items { get; protected set; } = new Hashtable();

  public T? Get<T>(object key)
    => (T?)Items[key];

  public T? GetForBinding<T>(IVariable variable)
  {
    if (variable is null)
    {
      return default;
    }

    if (!variable.IsBound)
    {
      return default;
    }

    if (variable.Binding is null)
    {
      return default;
    }

    var boundObject = variable.Binding.GetBoundObject();

    if (boundObject is null)
    {
      return default;
    }

    return Get<T>(boundObject);
  }
}

public class EntitiesInitializationContext : EntitiesPipelineContext { }

public class EntitiesCreationContext : EntitiesPipelineContext
{
  public EntitiesCreationContext(IReadOnlyList<IEntity> entitiesCreationOrder, Hashtable? items)
  {
    Items = items ?? new Hashtable();
    EntitiesCreationOrder = entitiesCreationOrder ?? throw new System.ArgumentNullException(nameof(entitiesCreationOrder));
  }

  public IReadOnlyList<IEntity> EntitiesCreationOrder { get; }
}

public class EntitiesDeletingContext : EntitiesPipelineContext
{
  public EntitiesDeletingContext(IReadOnlyList<IEntity> entitiesCreationOrder, Hashtable? items)
  {
    Items = items ?? new Hashtable();
    EntitiesCreationOrder = entitiesCreationOrder ?? throw new System.ArgumentNullException(nameof(entitiesCreationOrder));
  }

  public IReadOnlyList<IEntity> EntitiesCreationOrder { get; }
}
