using System;
using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class NavGraphNode : IEquatable<NavGraphNode>
{
	private Rectangle mArea;

	private Vector3 mCenter;

	private int mLevel;

	private static Random rand = new Random(GnomanEmpire.Instance.Rand.Next());

	private uint mNodeID;

	private static uint mNextNodeID = 0u;

	private uint mNavGraphID;

	private static uint mNextNavGraphID = 0u;

	private List<NavGraphNode> mConnections;

	private List<uint> mConnectionIDs;

	public Color DebugColor;

	public Rectangle Area => mArea;

	public Vector3 Center => mCenter;

	public int Level => mLevel;

	public uint NodeID
	{
		get
		{
			return mNodeID;
		}
		set
		{
			mNodeID = value;
		}
	}

	public uint NavGraphID
	{
		get
		{
			return mNavGraphID;
		}
		set
		{
			mNavGraphID = value;
		}
	}

	public List<NavGraphNode> Connections => mConnections;

	public static void ResetGUIDs()
	{
		mNextNodeID = 0u;
		mNextNavGraphID = 0u;
	}

	public static uint AssignNavGraphID()
	{
		return mNextNavGraphID++;
	}

	public NavGraphNode()
	{
		mNodeID = uint.MaxValue;
		mConnections = new List<NavGraphNode>();
		DebugColor = new Color(rand.Next(256), rand.Next(256), rand.Next(256), 56);
		mNavGraphID = uint.MaxValue;
	}

	public NavGraphNode(BinaryReader reader, Map map)
	{
		mArea = new Rectangle(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
		FindCenter();
		mLevel = reader.ReadInt32();
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 45)
		{
			for (int i = mArea.Top; i <= mArea.Bottom; i++)
			{
				for (int j = mArea.Left; j <= mArea.Right; j++)
				{
					map.GetCell(mLevel, i, j).NavGraphNode = this;
				}
			}
		}
		mNavGraphID = reader.ReadUInt32();
		if (mNavGraphID >= mNextNavGraphID && mNavGraphID != uint.MaxValue)
		{
			mNextNavGraphID = mNavGraphID + 1;
		}
		int num = reader.ReadInt32();
		mConnectionIDs = new List<uint>(num);
		mConnections = new List<NavGraphNode>(num);
		for (int k = 0; k < num; k++)
		{
			mConnectionIDs.Add(reader.ReadUInt32());
		}
		DebugColor = new Color(rand.Next(256), rand.Next(256), rand.Next(256), 56);
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mArea.X);
		writer.Write(mArea.Y);
		writer.Write(mArea.Width);
		writer.Write(mArea.Height);
		writer.Write(mLevel);
		writer.Write(mNavGraphID);
		writer.Write(mConnections.Count);
		foreach (NavGraphNode mConnection in mConnections)
		{
			writer.Write(mConnection.NodeID);
		}
	}

	public void OnSerializationComplete(NavGraph navGraph)
	{
		foreach (uint mConnectionID in mConnectionIDs)
		{
			mConnections.Add(navGraph.Nodes[mConnectionID]);
		}
		mConnectionIDs = null;
		mNodeID = uint.MaxValue;
		if (mNavGraphID == uint.MaxValue)
		{
			navGraph.GenerateNewNavGraphID(this);
		}
		foreach (NavGraphNode mConnection in mConnections)
		{
			if (mConnection.NavGraphID != mNavGraphID)
			{
				navGraph.FixMismatchedIDs(this);
				break;
			}
		}
	}

	public void AssignID()
	{
		if (mNodeID == uint.MaxValue)
		{
			mNodeID = mNextNodeID++;
			GnomanEmpire.Instance.Map.NavGraph.Nodes.Add(mNodeID, this);
		}
	}

	public void SetArea(Rectangle area, int level)
	{
		mArea = area;
		mLevel = level;
		FindCenter();
		CheckConnections();
	}

	private void FindCenter()
	{
		mCenter = new Vector3(mArea.Center.X, mArea.Center.Y, mLevel);
	}

	public Vector3 ClosestPoint(Vector3 pos)
	{
		if (Contains2D(pos))
		{
			return new Vector3(pos.X, pos.Y, mLevel);
		}
		return new Vector3(Math.Min(Math.Max(mArea.Left, pos.X), mArea.Right), Math.Min(Math.Max(mArea.Top, pos.Y), mArea.Bottom), mLevel);
	}

	public bool HasDryLand()
	{
		Vector3 pos = Vector3.Zero;
		return HasDryLand(ref pos);
	}

	public bool HasDryLand(ref Vector3 pos)
	{
		Map map = GnomanEmpire.Instance.Map;
		for (int i = 0; i <= mArea.Height; i++)
		{
			for (int j = 0; j <= mArea.Width; j++)
			{
				MapCell cell = map.GetCell(mLevel, i + mArea.Top, j + mArea.Left);
				if (!cell.WillSuffocate() && !cell.HasLava())
				{
					pos = new Vector3(j + mArea.Left, i + mArea.Top, mLevel);
					return true;
				}
			}
		}
		return false;
	}

	private void AddConnection(NavGraphNode node)
	{
		if (!mConnections.Contains(node))
		{
			mConnections.Add(node);
		}
	}

	private void RemoveConnection(NavGraphNode node)
	{
		mConnections.Remove(node);
	}

	public override bool Equals(object obj)
	{
		return obj is NavGraphNode && ((NavGraphNode)obj).mArea.Equals(mArea) && ((NavGraphNode)obj).mLevel == mLevel;
	}

	public bool Equals(NavGraphNode other)
	{
		return other != null && other.mArea.Equals(mArea) && other.Level == mLevel;
	}

	public override int GetHashCode()
	{
		return mArea.GetHashCode();
	}

	public int CompareTo(NavGraphNode other)
	{
		if (mArea.Location.X == other.Area.Location.X)
		{
			if (mArea.Location.Y == other.Area.Location.Y)
			{
				return mLevel.CompareTo(other.Level);
			}
			return mArea.Location.Y.CompareTo(other.Area.Location.Y);
		}
		return mArea.Location.X.CompareTo(other.Area.Location.X);
	}

	public void MakeConnection(NavGraphNode node)
	{
		AddConnection(node);
		node.AddConnection(this);
		CheckConnections();
	}

	public void BreakConnection(NavGraphNode node)
	{
		node.RemoveConnection(this);
		mConnections.Remove(node);
		CheckConnections();
	}

	public void ClearConnections()
	{
		foreach (NavGraphNode connection in Connections)
		{
			connection.RemoveConnection(this);
		}
		Connections.Clear();
		CheckConnections();
	}

	public void CombineConnections(List<NavGraphNode> connections)
	{
		foreach (NavGraphNode connection in connections)
		{
			if (connection != this)
			{
				MakeConnection(connection);
			}
		}
		CheckConnections();
	}

	public bool Contains(Vector3 pos)
	{
		if ((float)mLevel != pos.Z)
		{
			return false;
		}
		return pos.X >= (float)mArea.Left && pos.X <= (float)mArea.Right && pos.Y >= (float)mArea.Top && pos.Y <= (float)mArea.Bottom;
	}

	public bool Contains2D(Vector3 pos)
	{
		return pos.X >= (float)mArea.Left && pos.X <= (float)mArea.Right && pos.Y >= (float)mArea.Top && pos.Y <= (float)mArea.Bottom;
	}

	public void Draw(SpriteBatch spriteBatch, Vector3 pos)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Vector2 pos2 = GnomanEmpire.Instance.Camera.MapIndexToScreenCoords(pos);
		if (mNavGraphID == uint.MaxValue)
		{
			GnomanEmpire.Instance.EntityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(TileID.SolidSelectionWall.ToString()), pos2, DebugColor);
		}
		else
		{
			GnomanEmpire.Instance.EntityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(TileID.SolidSelectionFloor.ToString()), pos2, DebugColor);
		}
	}

	public void DrawNode(SpriteBatch spriteBatch, Color color)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		SpriteDef tileDef = gameDefs.SpriteDef(TileID.SolidSelectionFloor.ToString());
		for (int i = mArea.Top; i <= mArea.Bottom; i++)
		{
			for (int j = mArea.Left; j <= mArea.Right; j++)
			{
				Vector2 pos = GnomanEmpire.Instance.Camera.MapIndexToScreenCoords(new Vector3(j, i, mLevel));
				entityManager.DrawObjectIsoTile(spriteBatch, tileDef, pos, color);
			}
		}
		CheckConnections();
	}

	public void CheckConnections()
	{
	}
}
