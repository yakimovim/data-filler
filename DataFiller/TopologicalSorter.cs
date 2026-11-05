using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DataFiller;

internal static class TopologicalSorter
{
	public static IReadOnlyList<T> Sort<T>(HashSet<T> nodes, Dictionary<T, HashSet<T>> edges)
	{
		if (nodes is null || !nodes.Any())
		{
			return Array.Empty<T>();
		}
		if (edges is null || !edges.Any())
		{
			return nodes.ToArray();
		}

		nodes = new HashSet<T>(nodes, nodes.Comparer);
		edges = edges.ToDictionary(
			p => p.Key,
			p => new HashSet<T>(p.Value, p.Value.Comparer),
			edges.Comparer
		);

		var sortedEdges = new LinkedList<T>();

		var visitedNodes = new HashSet<T>(nodes.Comparer);

		while (nodes.Any())
		{
			var firstNode = nodes.First();

			var dfsStack = new Stack<T>();
			dfsStack.Push(firstNode);
			nodes.Remove(firstNode);

			visitedNodes.Add(firstNode);

			while (dfsStack.Any())
			{
				var currentNode = dfsStack.Peek();

				if (edges.ContainsKey(currentNode))
				{
					var targetNodes = edges[currentNode];

					var nextNode = targetNodes.First();

					if (dfsStack.Contains(nextNode))
					{
						throw new CycleException<T>(
							dfsStack
								.Reverse()
								.SkipWhile(i => !object.Equals(i, nextNode))
								.Concat([nextNode])
								.ToArray()
						);
					}

					if (visitedNodes.Contains(nextNode))
					{
						targetNodes.Remove(nextNode);

						if (!targetNodes.Any())
						{
							edges.Remove(currentNode);
						}

						continue;
					}

					visitedNodes.Add(nextNode);

					dfsStack.Push(nextNode);
					nodes.Remove(nextNode);

					targetNodes.Remove(nextNode);

					if (!targetNodes.Any())
					{
						edges.Remove(currentNode);
					}
				}
				else
				{
					dfsStack.Pop();
					sortedEdges.AddLast(currentNode);
				}
			}
		}

		return sortedEdges.ToArray();
	}
}
