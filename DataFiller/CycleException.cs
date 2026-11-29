using System;
using System.Collections.Generic;

namespace DataFiller;

internal class CycleException<T> : Exception
{
	public CycleException(IReadOnlyCollection<T> cycleItems)
	{
		CycleItems = cycleItems;
	}

	public IReadOnlyCollection<T> CycleItems { get; }
}
