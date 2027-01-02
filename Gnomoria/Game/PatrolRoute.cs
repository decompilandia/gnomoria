using System.Collections.Generic;
using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class PatrolRoute : MilitaryStation
{
	private List<Vector3> mWaypoints;

	private bool mLoop;

	private PatrolRouteStatus[] mPatrolStatus;

	public bool Loop
	{
		get
		{
			return mLoop;
		}
		set
		{
			mLoop = value;
		}
	}

	public PatrolRoute(List<Vector3> waypoints)
		: base(0)
	{
		mType = MilitaryStationType.PatrolRoute;
		mColor = new Color(0.75f, 0f, 0f, 0.25f);
		mWaypoints = new List<Vector3>();
		Map map = GnomanEmpire.Instance.Map;
		foreach (Vector3 waypoint in waypoints)
		{
			mWaypoints.Add(waypoint);
			map.GetCell(waypoint).Designation = this;
		}
		mLoop = false;
		mPatrolStatus = new PatrolRouteStatus[5];
		for (int i = 0; i < mPatrolStatus.Length; i++)
		{
			mPatrolStatus[i] = new PatrolRouteStatus();
		}
	}

	public PatrolRoute(BinaryReader reader)
		: base(reader)
	{
		Map map = GnomanEmpire.Instance.Map;
		int num = reader.ReadInt32();
		mWaypoints = new List<Vector3>(num);
		for (int i = 0; i < num; i++)
		{
			Vector3 vector = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
			mWaypoints.Add(vector);
			if (GnomanEmpire.Instance.LoadingSaveVersion >= 4)
			{
				map.GetCell(vector).Designation = this;
			}
		}
		mLoop = reader.ReadBoolean();
		mPatrolStatus = new PatrolRouteStatus[5];
		for (int i = 0; i < mPatrolStatus.Length; i++)
		{
			mPatrolStatus[i] = new PatrolRouteStatus(reader);
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mWaypoints.Count);
		foreach (Vector3 mWaypoint in mWaypoints)
		{
			writer.Write(mWaypoint.X);
			writer.Write(mWaypoint.Y);
			writer.Write(mWaypoint.Z);
		}
		writer.Write(mLoop);
		PatrolRouteStatus[] array = mPatrolStatus;
		foreach (PatrolRouteStatus patrolRouteStatus in array)
		{
			patrolRouteStatus.Serialize(writer);
		}
	}

	protected override bool CanDesignateCell(MapCell cell, Vector3 pos)
	{
		return GnomanEmpire.Instance.Map.IsWalkable(pos) && !cell.HasWall() && cell.ProposedJob == null && !cell.HasDesignation();
	}

	public override void Remove()
	{
		Map map = GnomanEmpire.Instance.Map;
		foreach (Vector3 mWaypoint in mWaypoints)
		{
			MapCell cell = map.GetCell(mWaypoint);
			if (cell.Designation == this)
			{
				cell.Designation = null;
			}
			RemovingCell(cell);
		}
		UnassignSquad(0);
		UnassignSquad(1);
		UnassignSquad(2);
	}

	public override void RemoveFromManager()
	{
		GnomanEmpire.Instance.Fortress.Military.RemovePatrolRoute(this);
	}

	protected override void FinishedDividingAreas()
	{
	}

	protected override void AddingCell(MapCell cell)
	{
	}

	protected override void RemovingCell(MapCell cell)
	{
	}

	protected override bool ShouldDraw()
	{
		return mMouseHovered || GnomanEmpire.Instance.Region.TileSelectionManager.NextJob == JobType.CreatePatrolRoute || GnomanEmpire.Instance.Settings.ShowPatrolRoute;
	}

	protected override string GenerateName()
	{
		return "Patrol Route";
	}

	public DefendOrder FindPatrolWaypoint(uint positionIndex)
	{
		if (positionIndex >= mPatrolStatus.Length)
		{
			return null;
		}
		int waypointIndex = mPatrolStatus[positionIndex].WaypointIndex;
		mPatrolStatus[positionIndex].Step(mWaypoints.Count, mLoop);
		return new DefendOrder(mWaypoints[waypointIndex]);
	}

	public override void ShowUI()
	{
#if ANDROID
		if (Game.GUI.Mobile.MobileUI.Instance != null)
		{
			Game.GUI.Mobile.MobileUI.Instance.OpenDesignation(this);
			return;
		}
#endif
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new PatrolRouteUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}

	public override Vector3 CenterPosition()
	{
		return mWaypoints[0];
	}
}
