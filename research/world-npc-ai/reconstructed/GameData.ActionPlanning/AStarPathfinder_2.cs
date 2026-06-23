using System;
using System.Collections.Generic;
using GameData.ActionPlanning.Interface;
using GameData.ActionPlanning.State;
using GameData.Utilities;

namespace GameData.ActionPlanning;

public class AStarPathfinder<TObject, TStateKey> : IPathfinder<TObject, TStateKey> where TStateKey : IStateKey<TStateKey>
{
	public delegate int CalcHeuristic(IAgent<TObject, TStateKey> agent, INode<TObject, TStateKey> curr, INode<TObject, TStateKey> dest);

	private readonly struct Node : IComparable<Node>
	{
		public readonly INode<TObject, TStateKey> Id;

		public readonly int G;

		public readonly int F;

		public Node(INode<TObject, TStateKey> id, int g, int h)
		{
			Id = id;
			G = g;
			F = g + h;
		}

		public int CompareTo(Node other)
		{
			return -F.CompareTo(other.F);
		}
	}

	private readonly Dictionary<INode<TObject, TStateKey>, INode<TObject, TStateKey>> _bestPath;

	private readonly MaxHeap<Node> _priorityQueue;

	private readonly Dictionary<INode<TObject, TStateKey>, int> _currentDist;

	private readonly CalcHeuristic _calcHeuristic;

	private IGraph<IAgent<TObject, TStateKey>, INode<TObject, TStateKey>> _graph;

	public AStarPathfinder(IGraph<IAgent<TObject, TStateKey>, INode<TObject, TStateKey>> graph, CalcHeuristic calcHeuristic)
	{
		_currentDist = new Dictionary<INode<TObject, TStateKey>, int>();
		_priorityQueue = new MaxHeap<Node>();
		_bestPath = new Dictionary<INode<TObject, TStateKey>, INode<TObject, TStateKey>>();
		_graph = graph;
		_calcHeuristic = calcHeuristic;
	}

	public void FindPath(IAgent<TObject, TStateKey> agent, IGoal<TObject, TStateKey> startNode, IList<INode<TObject, TStateKey>> nodesOnPath, int maxDepth)
	{
		throw new NotImplementedException();
	}

	public bool ReassessPath(IAgent<TObject, TStateKey> agent, IGoal<TObject, TStateKey> startNode, IList<INode<TObject, TStateKey>> nodesOnPath)
	{
		throw new NotImplementedException();
	}

	public void FindPath(IAgent<TObject, TStateKey> agent, INode<TObject, TStateKey> startNode, INode<TObject, TStateKey> endNode, List<INode<TObject, TStateKey>> nodesOnPath)
	{
		nodesOnPath.Clear();
		Generate(agent, startNode, endNode);
		if (_bestPath.Count > 0)
		{
			GetPathTo(startNode, endNode, nodesOnPath);
		}
	}

	private void Generate(IAgent<TObject, TStateKey> agent, INode<TObject, TStateKey> startNode, INode<TObject, TStateKey> endNode)
	{
		_currentDist.Clear();
		_bestPath.Clear();
		if (startNode.Equals(endNode))
		{
			return;
		}
		foreach (INode<TObject, TStateKey> neighborNode in _graph.GetNeighborNodes(startNode))
		{
			int h = _calcHeuristic(agent, neighborNode, endNode);
			int weight = _graph.GetWeight(agent, startNode, neighborNode);
			_priorityQueue.Push(new Node(neighborNode, weight, h));
			_currentDist.Add(neighborNode, weight);
			_bestPath.Add(neighborNode, startNode);
		}
		while (_priorityQueue.Count > 0)
		{
			Node node = _priorityQueue.Pop();
			if (node.Id.Equals(endNode))
			{
				break;
			}
			foreach (INode<TObject, TStateKey> neighborNode2 in _graph.GetNeighborNodes(node.Id))
			{
				int weight2 = _graph.GetWeight(agent, node.Id, neighborNode2);
				int num = node.G + weight2;
				if (GetCurrentG(neighborNode2) > num)
				{
					_currentDist[neighborNode2] = num;
					_bestPath[neighborNode2] = node.Id;
					int h2 = _calcHeuristic(agent, neighborNode2, endNode);
					_priorityQueue.Push(new Node(neighborNode2, num, h2));
				}
			}
		}
	}

	private void GetPathTo(INode<TObject, TStateKey> startNode, INode<TObject, TStateKey> endNode, List<INode<TObject, TStateKey>> nodesOnPath)
	{
		INode<TObject, TStateKey> node = endNode;
		while (!node.Equals(startNode))
		{
			nodesOnPath.Add(node);
			if (!_bestPath.TryGetValue(node, out var value))
			{
				nodesOnPath.Clear();
				return;
			}
			node = value;
		}
		nodesOnPath.Add(node);
		nodesOnPath.Reverse();
	}

	private int GetCurrentG(INode<TObject, TStateKey> node)
	{
		return _currentDist.GetValueOrDefault(node, int.MaxValue);
	}
}
