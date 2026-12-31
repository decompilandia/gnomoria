using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.GUI;
using Microsoft.Xna.Framework;

namespace Game;

public class NavGraph
{
	private Dictionary<uint, NavGraphNode> mNodes;

	public Dictionary<uint, NavGraphNode> Nodes
	{
		get
		{
			return mNodes;
		}
		set
		{
			mNodes = value;
		}
	}

	public NavGraph(Map map)
	{
		ConstructNavGraph(map);
	}

	public NavGraph(BinaryReader reader, Map map)
	{
		int num = reader.ReadInt32();
		mNodes = new Dictionary<uint, NavGraphNode>(num);
		for (int i = 0; i < num; i++)
		{
			mNodes.Add(reader.ReadUInt32(), new NavGraphNode(reader, map));
		}
		foreach (KeyValuePair<uint, NavGraphNode> mNode in mNodes)
		{
			mNode.Value.OnSerializationComplete(this);
		}
		mNodes.Clear();
		mNodes = null;
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mNodes.Count);
		foreach (KeyValuePair<uint, NavGraphNode> mNode in mNodes)
		{
			writer.Write(mNode.Key);
			mNode.Value.Serialize(writer);
		}
		foreach (KeyValuePair<uint, NavGraphNode> mNode2 in mNodes)
		{
			mNode2.Value.NodeID = uint.MaxValue;
		}
	}

	private void ConstructNavGraph(Map map)
	{
		SubdivideIntoAllowedAreas(new Rectangle(0, 0, map.mMapWidth - 1, map.mMapHeight - 1), 0, map.mMapDepth);
	}

	private void SubdivideIntoAllowedAreas(Rectangle bounds, int levelStart, int levelEnd)
	{
		Map map = GnomanEmpire.Instance.Map;
		for (int i = levelStart; i < levelEnd; i++)
		{
			for (int j = bounds.Top; j <= bounds.Bottom; j++)
			{
				for (int k = bounds.Left; k <= bounds.Right; k++)
				{
					MapCell cell = map.GetCell(i, j, k);
					if (map.IsWalkable(new Vector3(k, j, i)))
					{
						if (cell.NavGraphNode == null)
						{
							NavGraphNode navGraphNode = GrowSquare(new Rectangle(k, j, bounds.Right - k, bounds.Bottom - j), i);
							k += navGraphNode.Area.Width;
							MergeNavGraphIDs(navGraphNode);
						}
						else
						{
							k = cell.NavGraphNode.Area.Right;
						}
					}
				}
			}
		}
	}

	private NavGraphNode GrowRect(Rectangle bounds, int level)
	{
		bool flag = true;
		bool flag2 = true;
		bool flag3 = false;
		int num = bounds.Top;
		int num2 = bounds.Left;
		NavGraphNode navGraphNode = new NavGraphNode();
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(new Vector3(num2, num, level));
		cell.NavGraphNode = navGraphNode;
		int guard = 0;
		while (flag || flag2)
		{
			if (++guard > 65536)
			{
				FreezeWatchdog.BoundHit("NavGraph.GrowRect", guard, "level=" + level);
				break;
			}
			flag3 = !flag3;
			if (flag3)
			{
				if (!flag)
				{
					continue;
				}
				num2++;
				if (num2 > bounds.Right)
				{
					num2 = bounds.Right;
					flag = false;
					continue;
				}
				if (!flag2)
				{
					MapCell cell2 = map.GetCell(new Vector3(num2, num + 1, level));
					if (cell2 != null && map.IsWalkable(new Vector3(num2, num + 1, level)) && cell2.NavGraphNode == null)
					{
						num2--;
						break;
					}
				}
				for (int i = bounds.Top; i <= num; i++)
				{
					MapCell cell2 = map.GetCell(new Vector3(num2, i, level));
					if (!map.IsWalkable(new Vector3(num2, i, level)) || cell2.NavGraphNode != null)
					{
						num2--;
						if (num2 < bounds.Left)
						{
							flag2 = false;
						}
						flag = false;
						break;
					}
				}
				if (flag)
				{
					for (int i = bounds.Top; i <= num; i++)
					{
						MapCell cell2 = map.GetCell(new Vector3(num2, i, level));
						cell2.NavGraphNode = navGraphNode;
					}
				}
			}
			else
			{
				if (!flag2)
				{
					continue;
				}
				num++;
				if (num > bounds.Bottom)
				{
					num = bounds.Bottom;
					flag2 = false;
					continue;
				}
				if (!flag)
				{
					MapCell cell2 = map.GetCell(new Vector3(num2 + 1, num, level));
					if (cell2 != null && map.IsWalkable(new Vector3(num2 + 1, num, level)) && cell2.NavGraphNode == null)
					{
						num--;
						break;
					}
				}
				for (int i = bounds.Left; i <= num2; i++)
				{
					MapCell cell2 = map.GetCell(new Vector3(i, num, level));
					if (!map.IsWalkable(new Vector3(i, num, level)) || cell2.NavGraphNode != null)
					{
						num--;
						if (num < bounds.Top)
						{
							flag = false;
						}
						flag2 = false;
						break;
					}
				}
				if (flag2)
				{
					for (int i = bounds.Left; i <= num2; i++)
					{
						MapCell cell2 = map.GetCell(new Vector3(i, num, level));
						cell2.NavGraphNode = navGraphNode;
					}
				}
			}
		}
		navGraphNode.SetArea(new Rectangle(bounds.Left, bounds.Top, num2 - bounds.Left, num - bounds.Top), level);
		CreateConnections(navGraphNode);
		MergeNodeWithNeighbours(navGraphNode);
		return navGraphNode;
	}

	private NavGraphNode GrowSquare(Rectangle bounds, int level)
	{
		bool flag = true;
		int num = bounds.Top;
		int num2 = bounds.Left;
		NavGraphNode navGraphNode = new NavGraphNode();
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(new Vector3(num2, num, level));
		cell.NavGraphNode = navGraphNode;
		int guard = 0;
		while (flag)
		{
			if (++guard > 65536)
			{
				FreezeWatchdog.BoundHit("NavGraph.GrowSquare", guard, "level=" + level);
				break;
			}
			num2++;
			if (num2 > bounds.Right)
			{
				num2 = bounds.Right;
				break;
			}
			for (int i = bounds.Top; i <= num; i++)
			{
				MapCell cell2 = map.GetCell(new Vector3(num2, i, level));
				if (!map.IsWalkable(new Vector3(num2, i, level)) || cell2.NavGraphNode != null)
				{
					num2--;
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				break;
			}
			num++;
			if (num > bounds.Bottom)
			{
				num = bounds.Bottom;
				num2--;
				break;
			}
			for (int i = bounds.Left; i <= num2; i++)
			{
				MapCell cell2 = map.GetCell(new Vector3(i, num, level));
				if (!map.IsWalkable(new Vector3(i, num, level)) || cell2.NavGraphNode != null)
				{
					num--;
					num2--;
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				break;
			}
			for (int i = bounds.Top; i <= num; i++)
			{
				MapCell cell2 = map.GetCell(new Vector3(num2, i, level));
				cell2.NavGraphNode = navGraphNode;
			}
			for (int i = bounds.Left; i < num2; i++)
			{
				MapCell cell2 = map.GetCell(new Vector3(i, num, level));
				cell2.NavGraphNode = navGraphNode;
			}
		}
		navGraphNode.SetArea(new Rectangle(bounds.Left, bounds.Top, num2 - bounds.Left, num - bounds.Top), level);
		CreateConnections(navGraphNode);
		return navGraphNode;
	}

	private void CreateConnections(NavGraphNode node)
	{
		Map map = GnomanEmpire.Instance.Map;
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		for (int i = node.Area.Top; i <= node.Area.Bottom; i++)
		{
			for (int j = node.Area.Left; j <= node.Area.Right; j++)
			{
				MapCell cell = map.GetCell(node.Level + 1, i, j);
				if (j == node.Area.Left)
				{
					MapCell mapCell = map.GetCell(node.Level, i, node.Area.Left - 1);
					if (mapCell != null)
					{
						if (mapCell.HasSupport())
						{
							MapCell cell2 = map.GetCell(node.Level - 1, i, node.Area.Left - 1);
							if (cell2 != null && map.IsWalkable(new Vector3(node.Area.Left - 1, i, node.Level - 1)) && cell2.NavGraphNode != null)
							{
								MapCell cell3 = map.GetCell(node.Level, i, node.Area.Left);
								if (cell3.HasRamp())
								{
									mapCell = cell2;
								}
							}
						}
						else if (!mapCell.HasFloor())
						{
							MapCell cell4 = map.GetCell(node.Level + 1, i, node.Area.Left - 1);
							if (cell.HasSupport() && cell4 != null && map.IsWalkable(new Vector3(node.Area.Left - 1, i, node.Level + 1)) && cell4.NavGraphNode != null && cell4.HasRamp())
							{
								mapCell = cell4;
							}
						}
						if (mapCell.NavGraphNode != null)
						{
							node.MakeConnection(mapCell.NavGraphNode);
						}
					}
				}
				if (j == node.Area.Right)
				{
					MapCell mapCell2 = map.GetCell(node.Level, i, node.Area.Right + 1);
					if (mapCell2 != null)
					{
						if (mapCell2.HasSupport())
						{
							MapCell cell5 = map.GetCell(node.Level - 1, i, node.Area.Right + 1);
							if (cell5 != null && map.IsWalkable(new Vector3(node.Area.Right + 1, i, node.Level - 1)) && cell5.NavGraphNode != null)
							{
								MapCell cell6 = map.GetCell(node.Level, i, node.Area.Right);
								if (cell6.HasRamp())
								{
									mapCell2 = cell5;
								}
							}
						}
						else if (!mapCell2.HasFloor())
						{
							MapCell cell7 = map.GetCell(node.Level + 1, i, node.Area.Right + 1);
							if (cell.HasSupport() && cell7 != null && map.IsWalkable(new Vector3(node.Area.Right + 1, i, node.Level + 1)) && cell7.NavGraphNode != null && cell7.HasRamp())
							{
								mapCell2 = cell7;
							}
						}
						if (mapCell2.NavGraphNode != null)
						{
							node.MakeConnection(mapCell2.NavGraphNode);
						}
					}
				}
				if (i == node.Area.Top)
				{
					MapCell mapCell3 = map.GetCell(node.Level, node.Area.Top - 1, j);
					if (mapCell3 != null)
					{
						if (mapCell3.HasSupport())
						{
							MapCell cell8 = map.GetCell(node.Level - 1, node.Area.Top - 1, j);
							if (cell8 != null && map.IsWalkable(new Vector3(j, node.Area.Top - 1, node.Level - 1)) && cell8.NavGraphNode != null)
							{
								MapCell cell9 = map.GetCell(node.Level, node.Area.Top, j);
								if (cell9.HasRamp())
								{
									mapCell3 = cell8;
								}
							}
						}
						else if (!mapCell3.HasFloor())
						{
							MapCell cell10 = map.GetCell(node.Level + 1, node.Area.Top - 1, j);
							if (cell.HasSupport() && cell10 != null && map.IsWalkable(new Vector3(j, node.Area.Top - 1, node.Level + 1)) && cell10.NavGraphNode != null && cell10.HasRamp())
							{
								mapCell3 = cell10;
							}
						}
						if (mapCell3.NavGraphNode != null)
						{
							node.MakeConnection(mapCell3.NavGraphNode);
						}
					}
				}
				if (i == node.Area.Bottom)
				{
					MapCell mapCell4 = map.GetCell(node.Level, node.Area.Bottom + 1, j);
					if (mapCell4 != null)
					{
						if (mapCell4.HasSupport())
						{
							MapCell cell11 = map.GetCell(node.Level - 1, node.Area.Bottom + 1, j);
							if (cell11 != null && map.IsWalkable(new Vector3(j, node.Area.Bottom + 1, node.Level - 1)) && cell11.NavGraphNode != null)
							{
								MapCell cell12 = map.GetCell(node.Level, node.Area.Bottom, j);
								if (cell12.HasRamp())
								{
									mapCell4 = cell11;
								}
							}
						}
						else if (!mapCell4.HasFloor())
						{
							MapCell cell13 = map.GetCell(node.Level + 1, node.Area.Bottom + 1, j);
							if (cell.HasSupport() && cell13 != null && map.IsWalkable(new Vector3(j, node.Area.Bottom + 1, node.Level + 1)) && cell13.NavGraphNode != null && cell13.HasRamp())
							{
								mapCell4 = cell13;
							}
						}
						if (mapCell4.NavGraphNode != null)
						{
							node.MakeConnection(mapCell4.NavGraphNode);
						}
					}
				}
				MapCell cell14 = map.GetCell(node.Level, i, j);
				if (!cell14.HasStairs() && !cell.HasStairs())
				{
					continue;
				}
				if (cell14.HasStairs())
				{
					MapCell cell15 = map.GetCell(node.Level - 1, i, j);
					if (!cell15.HasNaturalFloor() && cell15.NavGraphNode != null)
					{
						node.MakeConnection(cell15.NavGraphNode);
					}
					if (cell14.EmbeddedWall is Scaffolding && cell.EmbeddedWall is Scaffolding && cell.NavGraphNode != null)
					{
						node.MakeConnection(cell.NavGraphNode);
					}
				}
				else if (!cell14.HasNaturalFloor() && cell.HasStairs() && cell.NavGraphNode != null)
				{
					node.MakeConnection(cell.NavGraphNode);
				}
			}
		}
	}

	public void ReestablishConnections(Vector3 pos)
	{
		if (!Perf.Enabled)
		{
			ReestablishConnectionsCore(pos);
			return;
		}
		long t = Perf.Now();
		ReestablishConnectionsCore(pos);
		Perf.sNavReest += Perf.Now() - t;
		Perf.cNavReest++;
	}

	private void ReestablishConnectionsCore(Vector3 pos)
	{
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(pos);
		if (cell.NavGraphNode == null)
		{
			Console.WriteLine("Trying to reestablish connections when this tile isn't on the nav graph.");
			return;
		}
		List<NavGraphNode> list = new List<NavGraphNode>();
		foreach (NavGraphNode connection in cell.NavGraphNode.Connections)
		{
			list.Add(connection);
		}
		cell.NavGraphNode.ClearConnections();
		CreateConnections(cell.NavGraphNode);
		List<uint> list2 = new List<uint>();
		foreach (NavGraphNode item in list)
		{
			if (!list2.Contains(item.NavGraphID) && !cell.NavGraphNode.Connections.Contains(item))
			{
				uint num = NavGraphNode.AssignNavGraphID();
				list2.Add(num);
				PropagateNavGraphID(item, num);
			}
		}
		if (cell.NavGraphNode.Connections.Count > 0)
		{
			PropagateNavGraphID(cell.NavGraphNode, cell.NavGraphNode.Connections[0].NavGraphID);
		}
	}

	public void AddTile(Vector3 pos)
	{
		if (!Perf.Enabled)
		{
			AddTileCore(pos);
			return;
		}
		long t = Perf.Now();
		AddTileCore(pos);
		Perf.sNavAdd += Perf.Now() - t;
		Perf.cNavAdd++;
	}

	private void AddTileCore(Vector3 pos)
	{
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(pos);
		if (cell.NavGraphNode != null)
		{
			Console.WriteLine("Trying to add tile to nav graph when it's already on the nav graph.");
			return;
		}
		cell.NavGraphNode = new NavGraphNode();
		cell.NavGraphNode.SetArea(new Rectangle((int)pos.X, (int)pos.Y, 0, 0), (int)pos.Z);
		CreateConnections(cell.NavGraphNode);
		NavGraphNode navGraphNode;
		int guard = 0;
		do
		{
			if (++guard > 1024)
			{
				FreezeWatchdog.BoundHit("NavGraph.AddTileCore", guard, "pos=" + pos);
				break;
			}
			navGraphNode = cell.NavGraphNode;
			MergeNodeWithNeighbours(cell.NavGraphNode);
		}
		while (cell.NavGraphNode != null && !navGraphNode.Equals(cell.NavGraphNode));
		if (cell.NavGraphNode != null)
		{
			MergeNavGraphIDs(cell.NavGraphNode);
		}
	}

	public void RemoveTile(Vector3 pos)
	{
		if (!Perf.Enabled)
		{
			RemoveTileCore(pos);
			return;
		}
		long t = Perf.Now();
		RemoveTileCore(pos);
		Perf.sNavRemove += Perf.Now() - t;
		Perf.cNavRemove++;
	}

	private void RemoveTileCore(Vector3 pos)
	{
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(pos);
		if (cell.NavGraphNode == null)
		{
			Console.WriteLine("Trying to remove tile to nav graph when it isn't on the nav graph.");
			return;
		}
		NavGraphNode navGraphNode = cell.NavGraphNode;
		List<NavGraphNode> list = new List<NavGraphNode>();
		foreach (NavGraphNode connection in navGraphNode.Connections)
		{
			list.Add(connection);
		}
		navGraphNode.ClearConnections();
		SetNewNodeOnCells(navGraphNode, null);
		SubdivideIntoAllowedAreas(navGraphNode.Area, navGraphNode.Level, navGraphNode.Level + 1);
		List<uint> list2 = new List<uint>();
		foreach (NavGraphNode item in list)
		{
			if (!list2.Contains(item.NavGraphID))
			{
				uint num = NavGraphNode.AssignNavGraphID();
				list2.Add(num);
				PropagateNavGraphID(item, num);
			}
		}
	}

	private bool PropagateNewIDs(NavGraphNode node, Vector3 pos, List<NavGraphNode> oldNeighbours)
	{
		if (pos.X > (float)node.Area.Left && pos.X < (float)node.Area.Right && pos.Y > (float)node.Area.Top && pos.Y < (float)node.Area.Bottom)
		{
			return false;
		}
		Map map = GnomanEmpire.Instance.Map;
		NavGraphNode navGraphNode = null;
		NavGraphNode navGraphNode2 = null;
		NavGraphNode navGraphNode3 = null;
		NavGraphNode navGraphNode4 = null;
		if (pos.X == (float)node.Area.Left)
		{
			MapCell cell = map.GetCell(pos + Vector3.Left);
			NavGraphNode navGraphNode5 = cell.NavGraphNode;
			if (oldNeighbours.Contains(navGraphNode5))
			{
				navGraphNode = navGraphNode5;
			}
		}
		if (pos.X == (float)node.Area.Right)
		{
			MapCell cell = map.GetCell(pos + Vector3.Right);
			NavGraphNode navGraphNode5 = cell.NavGraphNode;
			if (oldNeighbours.Contains(navGraphNode5))
			{
				navGraphNode2 = navGraphNode5;
			}
		}
		if (pos.Y == (float)node.Area.Top)
		{
			MapCell cell = map.GetCell(pos + Vector3.Down);
			NavGraphNode navGraphNode5 = cell.NavGraphNode;
			if (oldNeighbours.Contains(navGraphNode5))
			{
				navGraphNode3 = navGraphNode5;
			}
		}
		if (pos.Y == (float)node.Area.Bottom)
		{
			MapCell cell = map.GetCell(pos + Vector3.Up);
			NavGraphNode navGraphNode5 = cell.NavGraphNode;
			if (oldNeighbours.Contains(navGraphNode5))
			{
				navGraphNode4 = navGraphNode5;
			}
		}
		if (navGraphNode == null && navGraphNode2 == null && navGraphNode3 == null && navGraphNode4 == null)
		{
			return DoesCellSplitNode(node, pos);
		}
		if (DoesCellSplitConnection(node, navGraphNode, pos, Vector3.Left) || DoesCellSplitConnection(node, navGraphNode2, pos, Vector3.Right) || DoesCellSplitConnection(node, navGraphNode3, pos, Vector3.Down) || DoesCellSplitConnection(node, navGraphNode4, pos, Vector3.Up))
		{
			return true;
		}
		return false;
	}

	private bool DoesCellSplitNode(NavGraphNode node, Vector3 pos)
	{
		if (pos.X > (float)node.Area.Left && pos.X < (float)node.Area.Right)
		{
			if (pos.Y == (float)node.Area.Top && pos.Y == (float)node.Area.Bottom)
			{
				return true;
			}
		}
		else if (pos.Y > (float)node.Area.Top && pos.Y < (float)node.Area.Bottom && pos.X == (float)node.Area.Left && pos.X == (float)node.Area.Right)
		{
			return true;
		}
		return false;
	}

	private bool DoesCellSplitConnection(NavGraphNode node, NavGraphNode neighbour, Vector3 pos, Vector3 dir)
	{
		if (neighbour == null)
		{
			return false;
		}
		if (node.Area.Width == 0 && node.Area.Height == 0)
		{
			return true;
		}
		if (dir.X == 0f)
		{
			if (neighbour.Area.Left == neighbour.Area.Right)
			{
				return !IsNodeConnectedToConnection(node, neighbour, pos, dir);
			}
			if (pos.X > (float)node.Area.Left && pos.X < (float)node.Area.Right)
			{
				return false;
			}
			if (node.Area.Left == node.Area.Right)
			{
				return !IsNodeConnectedToConnection(node, neighbour, pos, dir);
			}
			if (pos.X == (float)node.Area.Left && pos.X == (float)neighbour.Area.Right)
			{
				return !IsNodeConnectedToConnection(node, neighbour, pos, dir);
			}
			if (pos.X == (float)node.Area.Right && pos.X == (float)neighbour.Area.Left)
			{
				return !IsNodeConnectedToConnection(node, neighbour, pos, dir);
			}
		}
		else
		{
			if (neighbour.Area.Top == neighbour.Area.Bottom)
			{
				return !IsNodeConnectedToConnection(node, neighbour, pos, dir);
			}
			if (pos.Y > (float)node.Area.Top && pos.Y < (float)node.Area.Bottom)
			{
				return false;
			}
			if (node.Area.Top == node.Area.Bottom)
			{
				return !IsNodeConnectedToConnection(node, neighbour, pos, dir);
			}
			if (pos.Y == (float)node.Area.Top && pos.Y == (float)neighbour.Area.Bottom)
			{
				return !IsNodeConnectedToConnection(node, neighbour, pos, dir);
			}
			if (pos.Y == (float)node.Area.Bottom && pos.Y == (float)neighbour.Area.Top)
			{
				return !IsNodeConnectedToConnection(node, neighbour, pos, dir);
			}
		}
		return false;
	}

	private bool IsNodeConnectedToConnection(NavGraphNode node, NavGraphNode neighbour, Vector3 pos, Vector3 dir)
	{
		if (neighbour == null)
		{
			return false;
		}
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(pos);
		if (cell == null || cell.NavGraphNode == null)
		{
			return false;
		}
		foreach (NavGraphNode connection in cell.NavGraphNode.Connections)
		{
			if (connection == neighbour || connection.Connections.Contains(neighbour))
			{
				return true;
			}
		}
		return false;
	}

	private bool MergeSquareNodeWithNeighbours(NavGraphNode node)
	{
		NavGraphNode navGraphNode = LargestNeighbour(node);
		if (navGraphNode == null)
		{
			return false;
		}
		Map map = GnomanEmpire.Instance.Map;
		int left = navGraphNode.Area.Left;
		int right = navGraphNode.Area.Right;
		int top = navGraphNode.Area.Top;
		int bottom = navGraphNode.Area.Bottom;
		int level = navGraphNode.Level;
		List<NavGraphNode> list = new List<NavGraphNode>();
		int guard = 0;
		while (true)
		{
			if (++guard > 65536)
			{
				FreezeWatchdog.BoundHit("NavGraph.MergeSquareNodeWithNeighbours", guard, "level=" + level);
				break;
			}
			bool flag = true;
			List<NavGraphNode> victimNodes = new List<NavGraphNode>();
			if (!GrowLeftRightTopBottom(ref left, ref right, ref top, ref bottom, level, ref victimNodes))
			{
				break;
			}
			foreach (NavGraphNode item in victimNodes)
			{
				if (!list.Contains(item))
				{
					list.Add(item);
				}
			}
		}
		Rectangle rectangle = new Rectangle(left, top, right - left, bottom - top);
		if (rectangle == navGraphNode.Area)
		{
			return false;
		}
		list.Add(navGraphNode);
		foreach (NavGraphNode item2 in list)
		{
			if (item2.Area.Left < left)
			{
				left = item2.Area.Left;
			}
			if (item2.Area.Right > right)
			{
				right = item2.Area.Right;
			}
			if (item2.Area.Top < top)
			{
				top = item2.Area.Top;
			}
			if (item2.Area.Bottom > bottom)
			{
				bottom = item2.Area.Bottom;
			}
			item2.ClearConnections();
			SetNewNodeOnCells(item2, null);
		}
		rectangle = new Rectangle(left, top, right - left, bottom - top);
		SubdivideIntoAllowedAreas(rectangle, level, level + 1);
		return true;
	}

	private NavGraphNode LargestNeighbour(NavGraphNode node)
	{
		NavGraphNode navGraphNode = node;
		foreach (NavGraphNode connection in node.Connections)
		{
			if (navGraphNode.Level == connection.Level && connection.Area.Width > navGraphNode.Area.Width)
			{
				navGraphNode = connection;
			}
		}
		return navGraphNode;
	}

	private bool GrowLeftRightTopBottom(ref int left, ref int right, ref int top, ref int bottom, int level, ref List<NavGraphNode> victimNodes)
	{
		int num = left;
		int num2 = right;
		if (GrowRight(left, ++right, top, bottom, level, ref victimNodes) && GrowTopBottom(left, right, ref top, ref bottom, level, ref victimNodes))
		{
			return true;
		}
		right = num2;
		victimNodes.Clear();
		if (GrowLeft(--left, right, top, bottom, level, ref victimNodes) && GrowTopBottom(left, right, ref top, ref bottom, level, ref victimNodes))
		{
			return true;
		}
		left = num;
		victimNodes.Clear();
		return false;
	}

	private bool GrowLeft(int left, int right, int top, int bottom, int level, ref List<NavGraphNode> victimNodes)
	{
		Map map = GnomanEmpire.Instance.Map;
		for (int i = top; i <= bottom; i++)
		{
			Vector3 pos = new Vector3(left, i, level);
			MapCell cell = map.GetCell(pos);
			if (!map.IsWalkable(pos))
			{
				return false;
			}
			if (cell.NavGraphNode != null && !victimNodes.Contains(cell.NavGraphNode))
			{
				victimNodes.Add(cell.NavGraphNode);
			}
		}
		return true;
	}

	private bool GrowRight(int left, int right, int top, int bottom, int level, ref List<NavGraphNode> victimNodes)
	{
		Map map = GnomanEmpire.Instance.Map;
		for (int i = top; i <= bottom; i++)
		{
			Vector3 pos = new Vector3(right, i, level);
			MapCell cell = map.GetCell(pos);
			if (!map.IsWalkable(pos))
			{
				return false;
			}
			if (cell.NavGraphNode != null && !victimNodes.Contains(cell.NavGraphNode))
			{
				victimNodes.Add(cell.NavGraphNode);
			}
		}
		return true;
	}

	private bool GrowTopBottom(int left, int right, ref int top, ref int bottom, int level, ref List<NavGraphNode> victimNodes)
	{
		if (!GrowBottom(left, right, top, ++bottom, level, ref victimNodes))
		{
			bottom--;
			victimNodes.Clear();
			if (!GrowTop(left, right, --top, bottom, level, ref victimNodes))
			{
				top++;
				return false;
			}
		}
		return true;
	}

	private bool GrowTop(int left, int right, int top, int bottom, int level, ref List<NavGraphNode> victimNodes)
	{
		Map map = GnomanEmpire.Instance.Map;
		for (int i = left; i <= right; i++)
		{
			Vector3 pos = new Vector3(i, top, level);
			MapCell cell = map.GetCell(pos);
			if (!map.IsWalkable(pos))
			{
				return false;
			}
			if (cell.NavGraphNode != null && !victimNodes.Contains(cell.NavGraphNode))
			{
				victimNodes.Add(cell.NavGraphNode);
			}
		}
		return true;
	}

	private bool GrowBottom(int left, int right, int top, int bottom, int level, ref List<NavGraphNode> victimNodes)
	{
		Map map = GnomanEmpire.Instance.Map;
		for (int i = left; i <= right; i++)
		{
			Vector3 pos = new Vector3(i, bottom, level);
			MapCell cell = map.GetCell(pos);
			if (!map.IsWalkable(pos))
			{
				return false;
			}
			if (cell.NavGraphNode != null && !victimNodes.Contains(cell.NavGraphNode))
			{
				victimNodes.Add(cell.NavGraphNode);
			}
		}
		return true;
	}

	public bool MergeNodeWithNeighbours(NavGraphNode node)
	{
		return MergeSquareNodeWithNeighbours(node);
	}

	private void MergeCells(NavGraphNode node1, NavGraphNode node2)
	{
		node2.BreakConnection(node1);
		node2.CombineConnections(node1.Connections);
		node1.ClearConnections();
		node2.SetArea(Rectangle.Union(node1.Area, node2.Area), node2.Level);
		SetNewNodeOnCells(node1, node2);
	}

	private void SetNewNodeOnCells(NavGraphNode oldNode, NavGraphNode newNode)
	{
		SetNewNodeOnCells(oldNode.Area, oldNode.Level, newNode);
	}

	private void SetNewNodeOnCells(Rectangle area, int level, NavGraphNode newNode)
	{
		Map map = GnomanEmpire.Instance.Map;
		for (int i = area.Top; i <= area.Bottom; i++)
		{
			for (int j = area.Left; j <= area.Right; j++)
			{
				MapCell cell = map.GetCell(level, i, j);
				if (cell != null)
				{
					cell.NavGraphNode = newNode;
				}
			}
		}
	}

	private void MergeStrandedNeighbours(NavGraphNode node)
	{
	}

	private bool MergeStrandedCell(NavGraphNode node)
	{
		return false;
	}

	private bool IsCellStranded(NavGraphNode node)
	{
		Map map = GnomanEmpire.Instance.Map;
		for (int i = node.Area.Top; i <= node.Area.Bottom; i++)
		{
			if (!map.IsWalkable(new Vector3(node.Area.Left - 1, i, node.Level)) || !map.IsWalkable(new Vector3(node.Area.Right + 1, i, node.Level)))
			{
				return false;
			}
		}
		for (int j = node.Area.Left; j <= node.Area.Right; j++)
		{
			MapCell cell = map.GetCell(node.Level, node.Area.Top - 1, j);
			MapCell cell2 = map.GetCell(node.Level, node.Area.Bottom + 1, j);
			if (!map.IsWalkable(new Vector3(j, node.Area.Top - 1, node.Level)) || !map.IsWalkable(new Vector3(j, node.Area.Bottom + 1, node.Level)))
			{
				return false;
			}
		}
		return true;
	}

	private void PolitelyRequestSectionOfCell(NavGraphNode nodeAsking, NavGraphNode nodeGiving, Rectangle areaToTake)
	{
		nodeAsking.SetArea(Rectangle.Union(nodeAsking.Area, areaToTake), nodeAsking.Level);
		SetNewNodeOnCells(areaToTake, nodeAsking.Level, nodeAsking);
		nodeAsking.ClearConnections();
		nodeGiving.ClearConnections();
		Rectangle area = Rectangle.Empty;
		Rectangle area2 = Rectangle.Empty;
		if (nodeGiving.Area.Width > areaToTake.Width)
		{
			area = new Rectangle(nodeGiving.Area.Left, nodeGiving.Area.Top, areaToTake.Left - nodeGiving.Area.Left - 1, nodeGiving.Area.Height);
			area2 = new Rectangle(areaToTake.Right + 1, nodeGiving.Area.Top, nodeGiving.Area.Right - areaToTake.Right - 1, nodeGiving.Area.Height);
		}
		else
		{
			area = new Rectangle(nodeGiving.Area.Left, nodeGiving.Area.Top, nodeGiving.Area.Width, areaToTake.Top - nodeGiving.Area.Top - 1);
			area2 = new Rectangle(nodeGiving.Area.Left, areaToTake.Bottom + 1, nodeGiving.Area.Width, nodeGiving.Area.Bottom - areaToTake.Bottom - 1);
		}
		NavGraphNode navGraphNode = null;
		NavGraphNode navGraphNode2 = null;
		if (area.Width >= 0 && area.Height >= 0)
		{
			navGraphNode = new NavGraphNode();
			navGraphNode.SetArea(area, nodeGiving.Level);
			SetNewNodeOnCells(area, nodeGiving.Level, navGraphNode);
		}
		if (area2.Width >= 0 && area2.Height >= 0)
		{
			navGraphNode2 = new NavGraphNode();
			navGraphNode2.SetArea(area2, nodeGiving.Level);
			SetNewNodeOnCells(area2, nodeGiving.Level, navGraphNode2);
		}
		CreateConnections(nodeAsking);
		if (navGraphNode != null)
		{
			CreateConnections(navGraphNode);
		}
		if (navGraphNode2 != null)
		{
			CreateConnections(navGraphNode2);
		}
		if (navGraphNode != null)
		{
			MergeNavGraphIDs(navGraphNode);
		}
		else if (navGraphNode2 != null)
		{
			MergeNavGraphIDs(navGraphNode2);
		}
	}

	private void MergeNavGraphIDs(NavGraphNode newNode)
	{
		if (newNode.Connections.Count == 0)
		{
			if (newNode.NavGraphID == uint.MaxValue)
			{
				newNode.NavGraphID = NavGraphNode.AssignNavGraphID();
			}
			return;
		}
		List<uint> list = new List<uint>();
		foreach (NavGraphNode connection in newNode.Connections)
		{
			if (!list.Contains(connection.NavGraphID))
			{
				list.Add(connection.NavGraphID);
			}
		}
		uint num = list[0];
		int num2 = 1;
		while (num == uint.MaxValue && num2 < list.Count)
		{
			num = list[num2++];
		}
		if (num == uint.MaxValue)
		{
			GnomanEmpire.Instance.GuiManager.AddMessage("New nav graph ID is ~0u", ConsoleWindow.Channel.System);
		}
		newNode.NavGraphID = num;
		foreach (NavGraphNode connection2 in newNode.Connections)
		{
			if (connection2.NavGraphID != num)
			{
				PropagateNavGraphID(connection2, num);
			}
		}
	}

	public void GenerateNewNavGraphID(NavGraphNode node)
	{
		PropagateNavGraphID(node, NavGraphNode.AssignNavGraphID());
	}

	public void FixMismatchedIDs(NavGraphNode node)
	{
		MergeNavGraphIDs(node);
	}

	private void PropagateNavGraphID(NavGraphNode node, uint id)
	{
		LinkedList<NavGraphNode> linkedList = new LinkedList<NavGraphNode>();
		HashSet<NavGraphNode> hashSet = new HashSet<NavGraphNode>();
		HashSet<NavGraphNode> hashSet2 = new HashSet<NavGraphNode>();
		linkedList.AddFirst(node);
		hashSet.Add(node);
		int guard = 0;
		while (linkedList.Count > 0)
		{
			if (++guard > 1000000)
			{
				FreezeWatchdog.BoundHit("NavGraph.PropagateNavGraphID", guard, "id=" + id);
				break;
			}
			NavGraphNode navGraphNode = linkedList.First();
			linkedList.RemoveFirst();
			hashSet.Remove(navGraphNode);
			hashSet2.Add(navGraphNode);
			navGraphNode.NavGraphID = id;
			foreach (NavGraphNode connection in navGraphNode.Connections)
			{
				if (connection.NavGraphID != id && !hashSet.Contains(connection) && !hashSet2.Contains(connection))
				{
					linkedList.AddLast(connection);
					hashSet.Add(connection);
				}
			}
		}
	}
}
