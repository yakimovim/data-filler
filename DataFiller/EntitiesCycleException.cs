using System;
using System.Collections.Generic;
using System.Text;

namespace DataFiller;

public sealed record EntityWithVariable(IEntity Entity, IVariable Variable) { }

public class EntitiesCycleException : Exception
{
  public EntitiesCycleException(IReadOnlyCollection<EntityWithVariable> cycleItems)
  {
    CycleItems = cycleItems ?? throw new ArgumentNullException(nameof(cycleItems));
  }

  public IReadOnlyCollection<EntityWithVariable> CycleItems { get; }
}
