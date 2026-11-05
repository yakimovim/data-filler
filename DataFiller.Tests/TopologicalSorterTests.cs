namespace DataFiller.Tests;

public class TopologicalSorterTests
{
	[Theory]
	[MemberData(nameof(GetGraphsWithoutLoops))]
	public void Sort_WithoutLoops(HashSet<int> nodes, Dictionary<int, HashSet<int>> edges)
	{
		var sortedNodes = Sort(nodes, edges);

		CheckSortedNodes(nodes, edges, sortedNodes);
	}

	[Theory]
	[MemberData(nameof(GetGraphsWithLoops))]
	public void Sort_WithLoops(HashSet<int> nodes, Dictionary<int, HashSet<int>> edges, int[] cycleNodes)
	{
		var action = () => { Sort(nodes, edges); };

		var exception = Assert.Throws<CycleException<int>>(action);

		Assert.Equal(cycleNodes, exception.CycleItems);
	}

	public static IEnumerable<object[]> GetGraphsWithoutLoops()
	{
		yield return new object[] { GetNodes(1), GetEdges("") };
		yield return new object[] { GetNodes(10), GetEdges("") };
		yield return new object[] { GetNodes(2), GetEdges("1-2") };
		yield return new object[] { GetNodes(2), GetEdges("2-1") };
		yield return new object[] { GetNodes(3), GetEdges("1-2-3") };
		yield return new object[] { GetNodes(3), GetEdges("3-2-1") };
		yield return new object[] { GetNodes(3), GetEdges("1-3-2") };
		yield return new object[] { GetNodes(3), GetEdges("2-1-3") };
		yield return new object[] { GetNodes(3), GetEdges("1-2,1-3") };
		yield return new object[] { GetNodes(3), GetEdges("3-2,3-1") };
		yield return new object[] { GetNodes(3), GetEdges("1-2,1-3,2-3") };
		yield return new object[] { GetNodes(10), GetEdges("1-2,5-8") };
		yield return new object[] { GetNodes(10), GetEdges("1-5,3-7,2-9") };
		yield return new object[] { GetNodes(10), GetEdges("1-2,2-3,1-3,3-5,3-7,5-7,6-8,7-9") };
	}

	public static IEnumerable<object[]> GetGraphsWithLoops()
	{
		yield return new object[] { GetNodes(1), GetEdges("1-1"), new[] { 1, 1 } };
		yield return new object[] { GetNodes(2), GetEdges("1-2,2-1"), new[] { 1, 2, 1 } };
		yield return new object[] { GetNodes(4), GetEdges("1-2,2-3,3-2,3-4"), new[] { 2, 3, 2 } };
		yield return new object[] { GetNodes(4), GetEdges("2-3,3-2"), new[] { 2, 3, 2 } };
		yield return new object[] { GetNodes(10), GetEdges("1-2,2-3,3-4,4-5,5-6,6-7,7-8,8-9,9-10,10-1"), new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 1 } };
	}

	private static HashSet<int> GetNodes(int count)
		=> [.. Enumerable.Range(1, count)];

	private static Dictionary<int, HashSet<int>> GetEdges(string description)
	{
		var edges = new Dictionary<int, HashSet<int>>();

		var edgeDescriptions = description.Split(',', StringSplitOptions.RemoveEmptyEntries);

		foreach(var edgeDescription in edgeDescriptions)
		{
			var parts = edgeDescription.Split('-', StringSplitOptions.RemoveEmptyEntries);

			var source = int.Parse(parts[0]);
			var target = int.Parse(parts[1]);

			if (!edges.ContainsKey(source))
			{
				edges[source] = new HashSet<int>();
			}

			edges[source].Add(target);
		}

		return edges;
	}

	private static IReadOnlyList<int> Sort(HashSet<int> nodes, Dictionary<int, HashSet<int>> edges)
	{
		return TopologicalSorter.Sort(nodes, edges);
	}

	private static void CheckSortedNodes(
		HashSet<int> nodes,
		Dictionary<int, HashSet<int>> edges,
		IReadOnlyList<int> sortedNodes)
	{
		if (nodes is null || !nodes.Any())
		{
			Assert.Empty(sortedNodes);
			return;
		}

		Assert.Equal(sortedNodes.Count, nodes.Count);

		if (edges is null || !edges.Any())
		{
			return;
		}

		var indexesSortedNodes = sortedNodes.Index().ToDictionary(p => p.Item, p => p.Index);

		foreach (var edgesInfo in edges)
		{
			var sourceNode = edgesInfo.Key;
			var sourceNodeIndex = indexesSortedNodes[sourceNode];
			foreach (var targetNode in edgesInfo.Value)
			{
				var targetNodeIndex = indexesSortedNodes[targetNode];
				Assert.True(sourceNodeIndex > targetNodeIndex);
			}
		}
	}
}
