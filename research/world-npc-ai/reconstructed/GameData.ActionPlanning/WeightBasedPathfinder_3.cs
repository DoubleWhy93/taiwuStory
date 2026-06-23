using System.Collections.Generic;
using GameData.ActionPlanning.Interface;
using GameData.ActionPlanning.State;
using GameData.Utilities;
using Redzen.Random;

namespace GameData.ActionPlanning;

public class WeightBasedPathfinder<TContext, TObject, TStateKey> : IPathfinder<TObject, TStateKey> where TContext : StateMemory<TObject, TStateKey>, new() where TStateKey : IStateKey<TStateKey>
{
	private readonly IGraph<IAgent<TObject, TStateKey>, INode<TObject, TStateKey>> _graph;

	private readonly IRandomSource _randomSource;

	private readonly LocalObjectPool<WeightTable<INode<TObject, TStateKey>>> _weightTablePool;

	private readonly LocalObjectPool<TContext> _stateMemoryPool;

	private readonly HashSet<INode<TObject, TStateKey>> _tmpNodeSet;

	public WeightBasedPathfinder(IGraph<IAgent<TObject, TStateKey>, INode<TObject, TStateKey>> graph)
	{
		_randomSource = RandomDefaults.CreateRandomSource();
		_graph = graph;
		_weightTablePool = new LocalObjectPool<WeightTable<INode<TObject, TStateKey>>>(4, 12);
		_stateMemoryPool = new LocalObjectPool<TContext>(4, 12);
		_tmpNodeSet = new HashSet<INode<TObject, TStateKey>>();
	}

	public bool ReassessPath(IAgent<TObject, TStateKey> agent, IGoal<TObject, TStateKey> startNode, IList<INode<TObject, TStateKey>> nodesOnPath)
	{
		bool result = false;
		TContext val = _stateMemoryPool.Get();
		val.InitContext(agent);
		if (GetUnsatisfiedStateCount(agent, val) == 0 && !startNode.HasDirectConnections())
		{
			nodesOnPath.Clear();
			nodesOnPath.Add(startNode);
			return true;
		}
		for (int num = nodesOnPath.Count - 2; num >= 0; num--)
		{
			INode<TObject, TStateKey> node = nodesOnPath[num];
			agent.PrepareContext(val, startNode, node, startNode);
			bool flag = startNode.HasDirectConnection(node);
			IEnumerable<StateEffect<TStateKey>> effects = node.GetEffects();
			if (effects != null)
			{
				foreach (StateEffect<TStateKey> item in effects)
				{
					flag |= val.ApplyEffect(item);
				}
			}
			if (!flag)
			{
				result = true;
				nodesOnPath.RemoveAt(num);
			}
			else
			{
				IEnumerable<StateConditionAndValue<TStateKey>> preconditions = node.GetPreconditions();
				if (preconditions != null)
				{
					foreach (StateConditionAndValue<TStateKey> item2 in preconditions)
					{
						val.AddCondition(agent, item2);
					}
				}
			}
		}
		if (nodesOnPath.Count <= 1)
		{
			nodesOnPath.Clear();
			result = true;
		}
		agent.Memory.Inherit(val);
		_stateMemoryPool.Return(val);
		return result;
	}

	public void FindPath(IAgent<TObject, TStateKey> context, IGoal<TObject, TStateKey> startNode, IList<INode<TObject, TStateKey>> nodesOnPath, int maxDepth)
	{
		TContext val = _stateMemoryPool.Get();
		val.InitContext(context);
		nodesOnPath.Clear();
		if (FindPathRecursive(context, startNode, val, startNode, nodesOnPath, maxDepth))
		{
			nodesOnPath.Add(startNode);
		}
		_stateMemoryPool.Return(val);
	}

	private bool FindPathRecursive(IAgent<TObject, TStateKey> agent, INode<TObject, TStateKey> currNode, IStateMemory<TObject, TStateKey> currMemory, IGoal<TObject, TStateKey> destNode, IList<INode<TObject, TStateKey>> nodesOnPath, int depth)
	{
		if (GetUnsatisfiedStateCount(agent, currMemory) == 0 && !currNode.HasDirectConnections())
		{
			return true;
		}
		if (depth == 0)
		{
			return false;
		}
		WeightTable<INode<TObject, TStateKey>> weightTable = _weightTablePool.Get();
		weightTable.Clear();
		_tmpNodeSet.Clear();
		if (currNode.HasDirectConnections())
		{
			foreach (INode<TObject, TStateKey> directConnection in currNode.GetDirectConnections())
			{
				if (destNode.AllowNodeInPath(directConnection) && _tmpNodeSet.Add(directConnection) && agent.CheckPrerequisites(currMemory, directConnection))
				{
					int weight = _graph.GetWeight(agent, currNode, directConnection);
					if (weight > 0)
					{
						weightTable.Add(directConnection, weight);
					}
				}
			}
		}
		foreach (INode<TObject, TStateKey> neighborNode in _graph.GetNeighborNodes(currMemory))
		{
			if (destNode.AllowNodeInPath(neighborNode) && _tmpNodeSet.Add(neighborNode) && agent.CheckPrerequisites(currMemory, neighborNode))
			{
				int weight2 = _graph.GetWeight(agent, currNode, neighborNode);
				if (weight2 > 0)
				{
					weightTable.Add(neighborNode, weight2);
				}
			}
		}
		TContext val = _stateMemoryPool.Get();
		while (weightTable.Count > 0)
		{
			bool flag = false;
			INode<TObject, TStateKey> random = weightTable.GetRandom(_randomSource);
			val.Inherit(currMemory);
			agent.PrepareContext(val, currNode, random, destNode);
			IEnumerable<StateEffect<TStateKey>> effects = random.GetEffects();
			bool flag2 = currNode.HasDirectConnection(random);
			if (effects != null)
			{
				foreach (StateEffect<TStateKey> item in effects)
				{
					flag2 |= val.ApplyEffect(item);
				}
			}
			if (!flag2)
			{
				weightTable.Remove(random);
				continue;
			}
			IEnumerable<StateConditionAndValue<TStateKey>> preconditions = random.GetPreconditions();
			if (preconditions != null)
			{
				foreach (StateConditionAndValue<TStateKey> item2 in preconditions)
				{
					if (!val.AddCondition(agent, item2))
					{
						flag = true;
					}
				}
			}
			if (!flag && FindPathRecursive(agent, random, val, destNode, nodesOnPath, depth - 1))
			{
				nodesOnPath.Add(random);
				_weightTablePool.Return(weightTable);
				_stateMemoryPool.Return(val);
				return true;
			}
			weightTable.Remove(random);
		}
		_weightTablePool.Return(weightTable);
		_stateMemoryPool.Return(val);
		return false;
	}

	private int GetUnsatisfiedStateCount(IAgent<TObject, TStateKey> agent, IStateMemory<TObject, TStateKey> currMemory)
	{
		int num = 0;
		foreach (StateConditionAndValue<TStateKey> precondition in currMemory.GetPreconditions())
		{
			if (!currMemory.CheckCondition(agent, precondition))
			{
				num++;
			}
		}
		return num;
	}
}
