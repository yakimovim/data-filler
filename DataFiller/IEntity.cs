using System.Collections.Generic;

namespace DataFiller;

public interface IEntity
{
  IEnumerable<IVariable> GetVariables();
}
