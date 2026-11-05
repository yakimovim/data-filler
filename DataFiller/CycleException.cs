using System;
using System.Collections.Generic;

namespace DataFiller;

public class CycleException<T> : Exception
{
	public CycleException(IReadOnlyCollection<T> cycleItems)
	{
		CycleItems = cycleItems;
	}

	public IReadOnlyCollection<T> CycleItems { get; }
}
