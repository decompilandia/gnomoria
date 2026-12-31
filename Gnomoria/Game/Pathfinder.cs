using System;
using System.Collections.Generic;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class Pathfinder
{
	private class PathfinderNode : IComparable<PathfinderNode>
	{
		public Vector3 mPosition;

		public PathfinderNode mNext;

		public float mDistanceCost = float.MaxValue;

		public float mHeuristicCost = float.MaxValue;

		public PathfinderNode(Vector3 position)
		{
			mPosition = position;
		}

		public PathfinderNode(Vector3 position, PathfinderNode parent)
		{
			mPosition = position;
			mNext = parent;
		}

		public override bool Equals(object obj)
		{
			return obj is PathfinderNode && ((PathfinderNode)obj).mPosition.Equals(mPosition);
		}

		public bool Equals(PathfinderNode breadcrumb)
		{
			return breadcrumb.mPosition.Equals(mPosition);
		}

		public bool Equals(Vector3 pos)
		{
			return pos.Equals(mPosition);
		}

		public override int GetHashCode()
		{
			return mPosition.GetHashCode();
		}

		public int CompareTo(PathfinderNode other)
		{
			if (mPosition.X == other.mPosition.X)
			{
				if (mPosition.Y == other.mPosition.Y)
				{
					return mPosition.Z.CompareTo(other.mPosition.Z);
				}
				return mPosition.Y.CompareTo(other.mPosition.Y);
			}
			return mPosition.X.CompareTo(other.mPosition.X);
		}
	}

	private class NavGraphPathNode : IComparable<NavGraphPathNode>
	{
		public NavGraphNode mNode;

		public float mHeuristicCost = float.MaxValue;

		public float mDistanceCost = float.MaxValue;

		public NavGraphPathNode mNext;

		public Vector3 mClosestPoint;

		public NavGraphPathNode(NavGraphNode node)
		{
			mNode = node;
		}

		public float DistanceSquared(Vector3 pos)
		{
			return Vector3.DistanceSquared(mNode.Center, pos);
		}

		public float DistanceSquared(NavGraphPathNode pathNode)
		{
			return Vector3.DistanceSquared(mNode.Center, pathNode.mNode.Center);
		}

		public override bool Equals(object obj)
		{
			return obj is NavGraphPathNode && ((NavGraphPathNode)obj).mNode.Equals(mNode);
		}

		public bool Equals(NavGraphPathNode other)
		{
			return other.mNode != null && other.mNode.Equals(mNode);
		}

		public override int GetHashCode()
		{
			return mNode.Area.GetHashCode();
		}

		public int CompareTo(NavGraphPathNode other)
		{
			if (mNode.Area.Location.X == other.mNode.Area.Location.X)
			{
				if (mNode.Area.Location.Y == other.mNode.Area.Location.Y)
				{
					return mNode.Level.CompareTo(other.mNode.Level);
				}
				return mNode.Area.Location.Y.CompareTo(other.mNode.Area.Location.Y);
			}
			return mNode.Area.Location.X.CompareTo(other.mNode.Area.Location.X);
		}
	}

	private List<NavGraphNode> mNavPath;

	private List<Vector3> mPath;

	private Vector3 mEndPos;

	private bool mAdjacentPos;

	private bool mPathing;

	private readonly PriorityQueue<float, PathfinderNode> mPathQueue = new PriorityQueue<float, PathfinderNode>();

	private readonly Dictionary<PathfinderNode, PathfinderNode> mPathOpen = new Dictionary<PathfinderNode, PathfinderNode>();

	private readonly HashSet<PathfinderNode> mPathClosed = new HashSet<PathfinderNode>();

	private readonly PriorityQueue<float, NavGraphPathNode> mNavQueue = new PriorityQueue<float, NavGraphPathNode>();

	private readonly Dictionary<NavGraphPathNode, NavGraphPathNode> mNavOpen = new Dictionary<NavGraphPathNode, NavGraphPathNode>();

	private readonly HashSet<NavGraphPathNode> mNavClosed = new HashSet<NavGraphPathNode>();

	private static readonly Vector3[] sNeighbors10 = new Vector3[10]
	{
		new Vector3(-1f, -1f, 0f),
		new Vector3(0f, -1f, 0f),
		new Vector3(1f, -1f, 0f),
		new Vector3(-1f, 0f, 0f),
		new Vector3(1f, 0f, 0f),
		new Vector3(-1f, 1f, 0f),
		new Vector3(0f, 1f, 0f),
		new Vector3(1f, 1f, 0f),
		new Vector3(0f, 0f, 1f),
		new Vector3(0f, 0f, -1f)
	};

	private static readonly Vector3[] sAdjacentOffsets = new Vector3[4]
	{
		new Vector3(-1f, 0f, 0f),
		new Vector3(0f, -1f, 0f),
		new Vector3(1f, 0f, 0f),
		new Vector3(0f, 1f, 0f)
	};

	public Vector3 EndPosition => mEndPos;

	public bool Adjacent => mAdjacentPos;

	public bool Pathing => mPath != null && mPath.Count > 0;

	public bool PathingFlag => mPathing;

	public Pathfinder()
	{
		mPath = null;
		mNavPath = null;
		mAdjacentPos = false;
		mPathing = false;
	}

	public void SetPathingInfo(Vector3 endPos, bool adjacent, bool pathing)
	{
		mEndPos = endPos;
		mAdjacentPos = adjacent;
		mPathing = pathing;
	}

	public bool FindDryLand(Vector3 start)
	{
		if (!Perf.Enabled)
		{
			return FindDryLandCore(start);
		}
		long t = Perf.Now();
		bool result = FindDryLandCore(start);
		Perf.sFindDryLand += Perf.Now() - t;
		Perf.cFindDryLand++;
		return result;
	}

	private bool FindDryLandCore(Vector3 start)
	{
		mNavPath = null;
		mAdjacentPos = false;
		mPathing = false;
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(start);
		if (cell == null || cell.NavGraphNode == null)
		{
			return false;
		}
		Vector3 pos = -Vector3.One;
		if (cell.NavGraphNode.HasDryLand(ref pos))
		{
			mEndPos = pos;
			mNavPath = new List<NavGraphNode>();
			mNavPath.Add(cell.NavGraphNode);
			return FindPath(start, mEndPos);
		}
		PriorityQueue<float, NavGraphPathNode> priorityQueue = mNavQueue;
		Dictionary<NavGraphPathNode, NavGraphPathNode> sortedDictionary = mNavOpen;
		HashSet<NavGraphPathNode> sortedDictionary2 = mNavClosed;
		priorityQueue.Clear();
		sortedDictionary.Clear();
		sortedDictionary2.Clear();
		NavGraphPathNode navGraphPathNode = new NavGraphPathNode(cell.NavGraphNode);
		navGraphPathNode.mHeuristicCost = 0f;
		navGraphPathNode.mDistanceCost = 0f;
		navGraphPathNode.mClosestPoint = start;
		priorityQueue.Enqueue(navGraphPathNode.mHeuristicCost + navGraphPathNode.mDistanceCost, navGraphPathNode);
		sortedDictionary.Add(navGraphPathNode, navGraphPathNode);
		int guard = 0;
		while (sortedDictionary.Count > 0)
		{
			if (++guard > 200000)
			{
				FreezeWatchdog.BoundHit("Pathfinder.FindDryLand", guard, "open=" + sortedDictionary.Count);
				return false;
			}
			navGraphPathNode = priorityQueue.Dequeue().Value;
			sortedDictionary.Remove(navGraphPathNode);
			sortedDictionary2.Add(navGraphPathNode);
			foreach (NavGraphNode connection in navGraphPathNode.mNode.Connections)
			{
				NavGraphPathNode navGraphPathNode2 = new NavGraphPathNode(connection);
				navGraphPathNode2.mClosestPoint = navGraphPathNode2.mNode.ClosestPoint(navGraphPathNode.mClosestPoint);
				navGraphPathNode2.mDistanceCost = navGraphPathNode.mDistanceCost + Vector3.DistanceSquared(navGraphPathNode2.mClosestPoint, navGraphPathNode.mClosestPoint);
				navGraphPathNode2.mHeuristicCost = 0f;
				if (sortedDictionary2.Contains(navGraphPathNode2))
				{
					continue;
				}
				navGraphPathNode2.mNext = navGraphPathNode;
				if (!sortedDictionary.ContainsKey(navGraphPathNode2))
				{
					if (connection.HasDryLand(ref pos))
					{
						mEndPos = pos;
						CreateNavPath(navGraphPathNode2);
						return FindPath(start, GetEndPos());
					}
					priorityQueue.Enqueue(navGraphPathNode2.mHeuristicCost + navGraphPathNode2.mDistanceCost, navGraphPathNode2);
					sortedDictionary.Add(navGraphPathNode2, navGraphPathNode2);
				}
			}
		}
		return false;
	}

	public bool CanReach(Vector3 start, Vector3 end, bool adjacent)
	{
		if (!Perf.Enabled)
		{
			return CanReachCore(start, end, adjacent);
		}
		long t = Perf.Now();
		bool result = CanReachCore(start, end, adjacent);
		Perf.sCanReach += Perf.Now() - t;
		Perf.cCanReach++;
		return result;
	}

	private bool CanReachCore(Vector3 start, Vector3 end, bool adjacent)
	{
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(start);
		if (cell == null || cell.NavGraphNode == null)
		{
			return false;
		}
		MapCell cell2 = map.GetCell(end);
		if (cell2 == null || (!adjacent && cell2.NavGraphNode == null))
		{
			return false;
		}
		if (adjacent && !IsAdjacentToNavGraph(end, cell.NavGraphNode.NavGraphID))
		{
			return false;
		}
		if (!cell.WillSuffocate() && !cell.HasLava() && (cell2.WillSuffocate() || cell2.HasLava()))
		{
			return false;
		}
		if (adjacent)
		{
			if (!IsAdjacentToNavGraph(end, cell.NavGraphNode.NavGraphID))
			{
				return false;
			}
		}
		else if (cell.NavGraphNode.NavGraphID != cell2.NavGraphNode.NavGraphID)
		{
			return false;
		}
		return true;
	}

	public bool FindNavPath(Vector3 start, Vector3 end, bool adjacent)
	{
		if (!Perf.Enabled)
		{
			return FindNavPathCore(start, end, adjacent);
		}
		long t = Perf.Now();
		long a = Perf.Alloc();
		bool result = FindNavPathCore(start, end, adjacent);
		Perf.sPathFindNav += Perf.Now() - t;
		Perf.sPathAlloc += Perf.Alloc() - a;
		Perf.cPathFindNav++;
		return result;
	}

	private bool FindNavPathCore(Vector3 start, Vector3 end, bool adjacent)
	{
		if (!CanReach(start, end, adjacent))
		{
			return false;
		}
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(start);
		if (cell == null || cell.NavGraphNode == null)
		{
			return false;
		}
		MapCell cell2 = map.GetCell(end);
		if (cell2 == null || (!adjacent && cell2.NavGraphNode == null))
		{
			return false;
		}
		mNavPath = null;
		mEndPos = end;
		mAdjacentPos = adjacent;
		mPathing = false;
		if (mAdjacentPos)
		{
			if (!IsAdjacentToNavGraph(mEndPos, cell.NavGraphNode.NavGraphID))
			{
				return false;
			}
			if (IsAdjacent(cell.NavGraphNode, mEndPos) || ContainsAdjacentSpot(cell.NavGraphNode, mEndPos))
			{
				mNavPath = new List<NavGraphNode>();
				mNavPath.Add(cell.NavGraphNode);
				return FindPath(start, mEndPos);
			}
		}
		else
		{
			if (cell.NavGraphNode == cell2.NavGraphNode)
			{
				mNavPath = new List<NavGraphNode>();
				mNavPath.Add(cell.NavGraphNode);
				return FindPath(start, mEndPos);
			}
			if (cell.NavGraphNode.NavGraphID != cell2.NavGraphNode.NavGraphID)
			{
				return false;
			}
		}
		PriorityQueue<float, NavGraphPathNode> priorityQueue = mNavQueue;
		Dictionary<NavGraphPathNode, NavGraphPathNode> sortedDictionary = mNavOpen;
		HashSet<NavGraphPathNode> sortedDictionary2 = mNavClosed;
		priorityQueue.Clear();
		sortedDictionary.Clear();
		sortedDictionary2.Clear();
		NavGraphPathNode navGraphPathNode = new NavGraphPathNode(cell.NavGraphNode);
		NavGraphPathNode other = ((cell2 != null) ? new NavGraphPathNode(cell2.NavGraphNode) : null);
		navGraphPathNode.mHeuristicCost = Vector3.Distance(start, mEndPos) + Math.Abs(start.X * mEndPos.Y - start.Y * mEndPos.Z - start.Z * mEndPos.X) * 0.001f;
		navGraphPathNode.mDistanceCost = 0f;
		navGraphPathNode.mClosestPoint = start;
		priorityQueue.Enqueue(navGraphPathNode.mHeuristicCost + navGraphPathNode.mDistanceCost, navGraphPathNode);
		sortedDictionary.Add(navGraphPathNode, navGraphPathNode);
		int guard = 0;
		while (sortedDictionary.Count > 0)
		{
			if (++guard > 200000)
			{
				FreezeWatchdog.BoundHit("Pathfinder.FindNavPath", guard, "open=" + sortedDictionary.Count);
				return false;
			}
			navGraphPathNode = priorityQueue.Dequeue().Value;
			sortedDictionary.Remove(navGraphPathNode);
			sortedDictionary2.Add(navGraphPathNode);
			foreach (NavGraphNode connection in navGraphPathNode.mNode.Connections)
			{
				NavGraphPathNode navGraphPathNode2 = new NavGraphPathNode(connection);
				navGraphPathNode2.mClosestPoint = navGraphPathNode2.mNode.ClosestPoint(navGraphPathNode.mClosestPoint);
				navGraphPathNode2.mDistanceCost = navGraphPathNode.mDistanceCost + Vector3.Distance(navGraphPathNode2.mClosestPoint, navGraphPathNode.mClosestPoint);
				navGraphPathNode2.mHeuristicCost = Vector3.Distance(navGraphPathNode2.mClosestPoint, mEndPos);
				if (sortedDictionary2.Contains(navGraphPathNode2))
				{
					continue;
				}
				navGraphPathNode2.mNext = navGraphPathNode;
				if (sortedDictionary.ContainsKey(navGraphPathNode2))
				{
					NavGraphPathNode navGraphPathNode3 = sortedDictionary[navGraphPathNode2];
					if (navGraphPathNode3.mDistanceCost > navGraphPathNode2.mDistanceCost)
					{
						priorityQueue.Remove(new KeyValuePair<float, NavGraphPathNode>(navGraphPathNode3.mHeuristicCost + navGraphPathNode3.mDistanceCost, navGraphPathNode3));
						sortedDictionary.Remove(navGraphPathNode2);
						priorityQueue.Enqueue(navGraphPathNode2.mHeuristicCost + navGraphPathNode2.mDistanceCost, navGraphPathNode2);
						sortedDictionary.Add(navGraphPathNode2, navGraphPathNode2);
					}
					continue;
				}
				if (navGraphPathNode2.Equals(other) || (mAdjacentPos && IsAdjacent(navGraphPathNode2.mNode, mEndPos)))
				{
					if (!cell.WillSuffocate() && !cell.HasLava() && !navGraphPathNode2.mNode.HasDryLand())
					{
						return false;
					}
					CreateNavPath(navGraphPathNode2);
					return FindPath(start, GetEndPos());
				}
				priorityQueue.Enqueue(navGraphPathNode2.mHeuristicCost + navGraphPathNode2.mDistanceCost, navGraphPathNode2);
				sortedDictionary.Add(navGraphPathNode2, navGraphPathNode2);
			}
		}
		if (cell2.NavGraphNode != null)
		{
			map.NavGraph.GenerateNewNavGraphID(cell2.NavGraphNode);
		}
		else if (mAdjacentPos)
		{
			FixAdjacentNavNodes(mEndPos, cell.NavGraphNode.NavGraphID);
		}
		return false;
	}

	private Vector3 GetEndPos()
	{
		if (mNavPath.Count <= 2)
		{
			return mEndPos;
		}
		int num = mNavPath.Count - 2;
		Vector3 vector = mNavPath[num].ClosestPoint(mEndPos);
		for (int num2 = num - 1; num2 > 0; num2--)
		{
			vector = mNavPath[num2].ClosestPoint(vector);
		}
		return vector;
	}

	public bool FindPath(Vector3 start, Vector3 end)
	{
		if (!Perf.Enabled)
		{
			return FindPathCore(start, end);
		}
		long t = Perf.Now();
		long a = Perf.Alloc();
		bool result = FindPathCore(start, end);
		Perf.sPathFind += Perf.Now() - t;
		Perf.sPathAlloc += Perf.Alloc() - a;
		Perf.cPathFind++;
		return result;
	}

	private bool FindPathCore(Vector3 start, Vector3 end)
	{
		mPath = null;
		if ((start == end && !mAdjacentPos) || (mAdjacentPos && mEndPos == end && IsAdjacent(end, start)))
		{
			mPath = new List<Vector3>();
			mPath.Add(start);
			mPathing = true;
			return true;
		}
		Map map = GnomanEmpire.Instance.Map;
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		PriorityQueue<float, PathfinderNode> priorityQueue = mPathQueue;
		Dictionary<PathfinderNode, PathfinderNode> sortedDictionary = mPathOpen;
		HashSet<PathfinderNode> sortedDictionary2 = mPathClosed;
		priorityQueue.Clear();
		sortedDictionary.Clear();
		sortedDictionary2.Clear();
		PathfinderNode pathfinderNode = new PathfinderNode(start);
		pathfinderNode.mHeuristicCost = Vector3.Distance(start, end) + Math.Abs(start.X * end.Y - start.Y * end.Z - start.Z * end.X) * 0.001f;
		pathfinderNode.mDistanceCost = 0f;
		priorityQueue.Enqueue(pathfinderNode.mDistanceCost + pathfinderNode.mHeuristicCost, pathfinderNode);
		sortedDictionary.Add(pathfinderNode, pathfinderNode);
		NavGraphNode navGraphNode = mNavPath[0];
		NavGraphNode navGraphNode2 = mNavPath[0];
		if (mNavPath.Count > 1)
		{
			navGraphNode2 = mNavPath[1];
		}
		Vector3[] array = sNeighbors10;
		int guard = 0;
		while (sortedDictionary.Count > 0)
		{
			if (++guard > 250000)
			{
				FreezeWatchdog.BoundHit("Pathfinder.FindPath", guard, "open=" + sortedDictionary.Count);
				return false;
			}
			pathfinderNode = priorityQueue.Dequeue().Value;
			sortedDictionary.Remove(pathfinderNode);
			sortedDictionary2.Add(pathfinderNode);
			for (int i = 0; i < array.Length; i++)
			{
				Vector3 position = pathfinderNode.mPosition + array[i];
				PathfinderNode pathfinderNode2 = new PathfinderNode(position);
				if (!navGraphNode.Contains(pathfinderNode2.mPosition))
				{
					if (!navGraphNode2.Contains2D(pathfinderNode2.mPosition))
					{
						continue;
					}
					if (pathfinderNode2.mPosition.Z != (float)navGraphNode2.Level)
					{
						bool flag = false;
						pathfinderNode2.mPosition.Z = navGraphNode2.Level;
						MapCell cell = map.GetCell(pathfinderNode.mPosition);
						MapCell cell2 = map.GetCell(pathfinderNode2.mPosition);
						if (IsAdjacent2D(pathfinderNode.mPosition, pathfinderNode2.mPosition) && ((cell.HasRamp() && pathfinderNode2.mPosition.Z < pathfinderNode.mPosition.Z) || (cell2.HasRamp() && pathfinderNode2.mPosition.Z > pathfinderNode.mPosition.Z)))
						{
							flag = true;
						}
						if (!flag)
						{
							continue;
						}
					}
					else if (pathfinderNode.mPosition.Z != (float)navGraphNode2.Level)
					{
						bool flag = false;
						MapCell cell = map.GetCell(pathfinderNode.mPosition);
						MapCell cell2 = map.GetCell(pathfinderNode2.mPosition);
						if (!flag && IsDirectlyAboveOrBelow(pathfinderNode.mPosition, pathfinderNode2.mPosition) && ((cell.HasStairs() && pathfinderNode2.mPosition.Z < pathfinderNode.mPosition.Z) || (cell2.HasStairs() && pathfinderNode2.mPosition.Z > pathfinderNode.mPosition.Z)))
						{
							flag = true;
						}
						if (!flag)
						{
							continue;
						}
					}
				}
				pathfinderNode2.mHeuristicCost = Vector3.Distance(pathfinderNode2.mPosition, end) + Math.Abs(pathfinderNode2.mPosition.X * end.Y - pathfinderNode2.mPosition.Y * end.Z - pathfinderNode2.mPosition.Z * end.X) * 0.001f;
				pathfinderNode2.mDistanceCost = pathfinderNode.mDistanceCost + Vector3.Distance(pathfinderNode2.mPosition, pathfinderNode.mPosition);
				if (sortedDictionary2.Contains(pathfinderNode2))
				{
					continue;
				}
				pathfinderNode2.mNext = pathfinderNode;
				if (sortedDictionary.ContainsKey(pathfinderNode2))
				{
					continue;
				}
				if (mAdjacentPos && mEndPos == end)
				{
					if (IsAdjacent(end, pathfinderNode2.mPosition))
					{
						CreatePath(pathfinderNode2);
						return true;
					}
				}
				else if (pathfinderNode2.Equals(end))
				{
					CreatePath(pathfinderNode2);
					return true;
				}
				if (navGraphNode.Contains2D(pathfinderNode2.mPosition) || navGraphNode2.Contains(pathfinderNode2.mPosition))
				{
					priorityQueue.Enqueue(pathfinderNode2.mDistanceCost + pathfinderNode2.mHeuristicCost, pathfinderNode2);
					sortedDictionary.Add(pathfinderNode2, pathfinderNode2);
				}
				else
				{
					sortedDictionary2.Add(pathfinderNode2);
				}
			}
		}
		return false;
	}

	public static bool IsAdjacent2D(Vector3 pos1, Vector3 pos2)
	{
		return (pos1.X == pos2.X && Math.Abs(pos1.Y - pos2.Y) == 1f) || (pos1.Y == pos2.Y && Math.Abs(pos1.X - pos2.X) == 1f);
	}

	public static bool IsAdjacent(Vector3 pos1, Vector3 pos2)
	{
		return pos1.Z == pos2.Z && IsAdjacent2D(pos1, pos2);
	}

	public static bool IsDirectlyAboveOrBelow(Vector3 pos1, Vector3 pos2)
	{
		return pos1.X == pos2.X && pos1.Y == pos2.Y && Math.Abs(pos1.Z - pos2.Z) == 1f;
	}

	public static bool IsAdjacent(NavGraphNode node, Vector3 pos)
	{
		return (float)node.Level == pos.Z && ((pos.Y >= (float)node.Area.Top && pos.Y <= (float)node.Area.Bottom && (pos.X + 1f == (float)node.Area.Left || pos.X - 1f == (float)node.Area.Right)) || (pos.X >= (float)node.Area.Left && pos.X <= (float)node.Area.Right && (pos.Y + 1f == (float)node.Area.Top || pos.Y - 1f == (float)node.Area.Bottom)));
	}

	public static bool IsDiagonal(Vector3 pos1, Vector3 pos2)
	{
		return pos1.Z == pos2.Z && Math.Abs(pos1.X - pos2.X) == 1f && Math.Abs(pos1.Y - pos2.Y) == 1f;
	}

	public static bool ContainsAdjacentSpot(NavGraphNode node, Vector3 pos)
	{
		for (int i = 0; i < sAdjacentOffsets.Length; i++)
		{
			if (node.Contains(sAdjacentOffsets[i] + pos))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsAdjacentToNavGraph(Vector3 pos, uint startGraphID)
	{
		Map map = GnomanEmpire.Instance.Map;
		int z = (int)pos.Z;
		int y = (int)pos.Y;
		int x = (int)pos.X;
		MapCell mapCell = map.GetCell(z, y, x - 1);
		if (mapCell != null && mapCell.NavGraphNode != null && mapCell.NavGraphNode.NavGraphID == startGraphID)
		{
			return true;
		}
		mapCell = map.GetCell(z, y, x + 1);
		if (mapCell != null && mapCell.NavGraphNode != null && mapCell.NavGraphNode.NavGraphID == startGraphID)
		{
			return true;
		}
		mapCell = map.GetCell(z, y - 1, x);
		if (mapCell != null && mapCell.NavGraphNode != null && mapCell.NavGraphNode.NavGraphID == startGraphID)
		{
			return true;
		}
		mapCell = map.GetCell(z, y + 1, x);
		if (mapCell != null && mapCell.NavGraphNode != null && mapCell.NavGraphNode.NavGraphID == startGraphID)
		{
			return true;
		}
		return false;
	}

	private void FixAdjacentNavNodes(Vector3 pos, uint startGraphID)
	{
		Map map = GnomanEmpire.Instance.Map;
		int z = (int)pos.Z;
		int y = (int)pos.Y;
		int x = (int)pos.X;
		MapCell mapCell = map.GetCell(z, y, x - 1);
		if (mapCell != null && mapCell.NavGraphNode != null && mapCell.NavGraphNode.NavGraphID == startGraphID)
		{
			map.NavGraph.GenerateNewNavGraphID(mapCell.NavGraphNode);
			return;
		}
		mapCell = map.GetCell(z, y, x + 1);
		if (mapCell != null && mapCell.NavGraphNode != null && mapCell.NavGraphNode.NavGraphID == startGraphID)
		{
			map.NavGraph.GenerateNewNavGraphID(mapCell.NavGraphNode);
			return;
		}
		mapCell = map.GetCell(z, y - 1, x);
		if (mapCell != null && mapCell.NavGraphNode != null && mapCell.NavGraphNode.NavGraphID == startGraphID)
		{
			map.NavGraph.GenerateNewNavGraphID(mapCell.NavGraphNode);
			return;
		}
		mapCell = map.GetCell(z, y + 1, x);
		if (mapCell != null && mapCell.NavGraphNode != null && mapCell.NavGraphNode.NavGraphID == startGraphID)
		{
			map.NavGraph.GenerateNewNavGraphID(mapCell.NavGraphNode);
		}
	}

	public bool AtEndPosition(Vector3 pos)
	{
		if (mAdjacentPos)
		{
			return IsAdjacent(pos, mEndPos);
		}
		return pos == mEndPos;
	}

	private bool Has2DLOS(Vector3 start, Vector3 end, ref List<Vector3> path)
	{
		if (start.Z != end.Z)
		{
			return false;
		}
		int num = (int)start.X;
		int num2 = (int)start.Y;
		int num3 = (int)end.X;
		int num4 = (int)end.Y;
		int num5 = Math.Abs(num3 - num);
		int num6 = Math.Abs(num4 - num2);
		int num7 = ((num < num3) ? 1 : (-1));
		int num8 = ((num2 < num4) ? 1 : (-1));
		int num9 = num5 - num6;
		List<Vector3> list = new List<Vector3>();
		Map map = GnomanEmpire.Instance.Map;
		int guard = 0;
		int maxSteps = map.mMapWidth + map.mMapHeight + 8;
		while (num != num3 || num2 != num4)
		{
			if (++guard > maxSteps)
			{
				FreezeWatchdog.BoundHit("Pathfinder.Has2DLOS", guard, "from=" + start + " to=" + end);
				return false;
			}
			start.X = num;
			start.Y = num2;
			list.Add(start);
			if (!map.IsWalkable(start))
			{
				return false;
			}
			int num10 = 2 * num9;
			if (num10 > -num6)
			{
				num9 -= num6;
				num += num7;
			}
			if (num10 < num5)
			{
				num9 += num5;
				num2 += num8;
			}
		}
		list.Add(end);
		path = list;
		return true;
	}

	private void CreatePath(PathfinderNode end)
	{
		mPath = new List<Vector3>();
		PathfinderNode pathfinderNode = end;
		PathfinderNode pathfinderNode2 = null;
		int guard = 0;
		while (pathfinderNode != null)
		{
			if (++guard > 250000)
			{
				FreezeWatchdog.BoundHit("Pathfinder.CreatePath", guard, "points=" + mPath.Count);
				break;
			}
			pathfinderNode2 = pathfinderNode.mNext;
			List<Vector3> path = null;
			int inner = 0;
			while (pathfinderNode2 != null && Has2DLOS(pathfinderNode.mPosition, pathfinderNode2.mPosition, ref path))
			{
				if (++inner > 250000)
				{
					FreezeWatchdog.BoundHit("Pathfinder.CreatePath.los", inner, "points=" + mPath.Count);
					break;
				}
				pathfinderNode2 = pathfinderNode2.mNext;
			}
			if (path != null)
			{
				for (int i = 0; i < path.Count; i++)
				{
					if (mPath.Count > 1 && IsDiagonal(mPath[1], path[i]))
					{
						mPath[0] = path[i];
					}
					else
					{
						mPath.Insert(0, path[i]);
					}
				}
			}
			else if (mPath.Count > 1 && IsDiagonal(mPath[1], pathfinderNode.mPosition))
			{
				mPath[0] = pathfinderNode.mPosition;
			}
			else
			{
				mPath.Insert(0, pathfinderNode.mPosition);
			}
			pathfinderNode = pathfinderNode2;
		}
		mPath.RemoveAt(0);
		mPathing = true;
	}

	private void CreateNavPath(NavGraphPathNode end)
	{
		mNavPath = new List<NavGraphNode>();
		for (NavGraphPathNode navGraphPathNode = end; navGraphPathNode != null; navGraphPathNode = navGraphPathNode.mNext)
		{
			mNavPath.Insert(0, navGraphPathNode.mNode);
		}
	}

	public Vector3 NextPos()
	{
		return mPath[0];
	}

	public bool StepPath()
	{
		if (mPath == null || mNavPath == null || mPath.Count == 0)
		{
			return false;
		}
		Vector3 vector = mPath[0];
		mPath.RemoveAt(0);
		if (mNavPath.Count > 2)
		{
			bool flag = mNavPath[1].Contains(vector);
			if (mPath.Count > 0 && !flag)
			{
				return true;
			}
			mNavPath.RemoveAt(0);
			if (mNavPath[0].Connections.Count == 0)
			{
				return FindNavPath(vector, mEndPos, mAdjacentPos);
			}
			return FindPath(vector, GetEndPos());
		}
		if (mPath.Count == 0)
		{
			mPathing = false;
		}
		return mPathing;
	}

	public void ClearPath()
	{
		if (mNavPath != null)
		{
			mNavPath.Clear();
		}
		if (mPath != null)
		{
			mPath.Clear();
		}
		mPathing = false;
	}

	public void DrawPath(SpriteBatch spriteBatch)
	{
		if (mNavPath == null)
		{
			return;
		}
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		foreach (NavGraphNode item in mNavPath)
		{
			item.DrawNode(spriteBatch, item.DebugColor);
		}
		SpriteDef tileDef = gameDefs.SpriteDef(TileID.SolidSelectionFloor.ToString());
		foreach (Vector3 item2 in mPath)
		{
			Vector2 pos = GnomanEmpire.Instance.Camera.MapIndexToScreenCoords(item2);
			entityManager.DrawObjectIsoTile(spriteBatch, tileDef, pos, Color.Green);
		}
	}
}
