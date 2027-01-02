using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class Mechanism : Construction
{
	protected string mMechanismID;

	protected List<Mechanism> mConnections;

	private List<uint> mConnectionIDs;

	protected bool mAcceptingNewConnections;

	protected bool mEngaged;

	private MechanicalSystem mSystem;

	protected Job mMechanismJob;

	private int mMechanismJobIndex;

	private bool mMechanismJobIsOpen;

	public string MechanismID => mMechanismID;

	public bool Engaged => mEngaged;

	public MechanicalSystem System => mSystem;

	public Job Job => mMechanismJob;

	public Mechanism(Vector3 position, string mechanismID, List<Item> components)
		: base(position, GnomanEmpire.Instance.GameDefs.MechanismDef(mechanismID).ConstructionID, components)
	{
		mMechanismID = mechanismID;
		mConnections = new List<Mechanism>();
		mAcceptingNewConnections = true;
		mEngaged = true;
		mSystem = null;
		mMechanismJob = null;
	}

	public Mechanism(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		if (GnomanEmpire.Instance.LoadingSaveVersion < 79)
		{
			mMechanismID = ((MechanismID)reader.ReadInt32()).ToString();
		}
		else
		{
			mMechanismID = reader.ReadString();
		}
		int num = reader.ReadInt32();
		mConnectionIDs = new List<uint>(num);
		mConnections = new List<Mechanism>(num);
		for (int i = 0; i < num; i++)
		{
			mConnectionIDs.Add(reader.ReadUInt32());
		}
		mAcceptingNewConnections = reader.ReadBoolean();
		mEngaged = reader.ReadBoolean();
		mSystem = null;
		mMechanismJob = null;
		mMechanismJobIsOpen = reader.ReadBoolean();
		mMechanismJobIndex = reader.ReadInt32();
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		foreach (uint mConnectionID in mConnectionIDs)
		{
			mConnections.Add(entityManager.Entity(mConnectionID) as Mechanism);
		}
		mConnectionIDs = null;
		if (mMechanismJobIsOpen)
		{
			mMechanismJob = GnomanEmpire.Instance.Fortress.JobBoard.Jobs[mMechanismJobIndex];
		}
		else if (mMechanismJobIndex > -1)
		{
			mMechanismJob = GnomanEmpire.Instance.Fortress.JobBoard.InProgressJobs[mMechanismJobIndex];
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mMechanismID);
		writer.Write(mConnections.Count);
		foreach (Mechanism mConnection in mConnections)
		{
			writer.Write(mConnection.ID);
		}
		writer.Write(mAcceptingNewConnections);
		writer.Write(mEngaged);
		if (mMechanismJob != null)
		{
			int num = GnomanEmpire.Instance.Fortress.JobBoard.OpenIndex(mMechanismJob);
			if (num == -1)
			{
				writer.Write(value: false);
				num = GnomanEmpire.Instance.Fortress.JobBoard.InProgressIndex(mMechanismJob);
			}
			else
			{
				writer.Write(value: true);
			}
			writer.Write(num);
		}
		else
		{
			writer.Write(value: false);
			writer.Write(-1);
		}
	}

	public override int TypeID()
	{
		return 8;
	}

	public override void ShowDetailsUI()
	{
#if ANDROID
		if (Game.GUI.Mobile.MobileUI.Instance?.OpenObjectDetail(this) == true) return;
#endif
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new ViewMechanismUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}

	public override void OnSpawn()
	{
		if (GnomanEmpire.Instance.GameDefs.MechanismDef(mMechanismID).BuildsIn == MechanismDef.BuildSlot.Floor)
		{
			Map map = GnomanEmpire.Instance.Map;
			MapCell cell = map.GetCell(Position);
			cell.SetInFloor(this);
			map.NavGraph.AddTile(Position);
			GnomanEmpire.Instance.Fortress.TrackConstruction(this);
		}
		else
		{
			base.OnSpawn();
		}
		if (mEngaged)
		{
			MakeConnections();
		}
		OnSystemUpdate();
	}

	public override void OnDelete()
	{
		if (GnomanEmpire.Instance.GameDefs.MechanismDef(mMechanismID).BuildsIn == MechanismDef.BuildSlot.Floor)
		{
			MapCell mapCell = Cell();
			mapCell.SetInFloor(null);
			Map map = GnomanEmpire.Instance.Map;
			map.NavGraph.RemoveTile(Position);
			GnomanEmpire.Instance.Fortress.StopTrackingConstruction(this);
		}
		else
		{
			base.OnDelete();
		}
		BreakConnections();
		if (mMechanismJob != null)
		{
			mMechanismJob.RemoveJob();
		}
	}

	public override void Deconstruct()
	{
		base.Deconstruct();
		if (mMechanismJob != null)
		{
			GnomanEmpire.Instance.Fortress.JobBoard.RemoveJob(mMechanismJob);
		}
	}

	protected virtual void MakeConnections()
	{
		Map map = GnomanEmpire.Instance.Map;
		MechanismDef mechanismDef = GnomanEmpire.Instance.GameDefs.MechanismDef(mMechanismID);
		List<MechanicalSystem> connectedSystems = new List<MechanicalSystem>();
		Vector3[] connectionCells = mechanismDef.ConnectionCells;
		foreach (Vector3 vector in connectionCells)
		{
			Vector3 pos = Position + vector;
			MapCell cell = map.GetCell(pos);
			if (cell != null && (!(cell.EmbeddedFloor is Mechanism mechanism) || mechanism == this || !AttemptConnection(mechanism, ref connectedSystems)) && (!(cell.EmbeddedWall is Mechanism mechanism2) || mechanism2 == this || !AttemptConnection(mechanism2, ref connectedSystems)))
			{
				Mechanism axle = cell.Axle;
				if (axle != null && axle != this && !AttemptConnection(axle, ref connectedSystems))
				{
				}
			}
		}
		if (connectedSystems.Count == 0)
		{
			SetSystem(new MechanicalSystem());
			OnSystemUpdate();
			GnomanEmpire.Instance.Fortress.AddMechanicalSystem(mSystem);
			return;
		}
		SetSystem(connectedSystems[0]);
		if (connectedSystems.Count <= 1)
		{
			return;
		}
		foreach (Mechanism mConnection in mConnections)
		{
			if (mConnection.mSystem != mSystem)
			{
				MergeSystem(mConnection, mSystem);
			}
		}
	}

	protected virtual void BreakConnections()
	{
		SetSystem(null);
		foreach (Mechanism mConnection in mConnections)
		{
			mConnection.Disconnect(this);
		}
		List<MechanicalSystem> list = new List<MechanicalSystem>();
		foreach (Mechanism mConnection2 in mConnections)
		{
			if (!list.Contains(mConnection2.mSystem))
			{
				MechanicalSystem mechanicalSystem = new MechanicalSystem();
				list.Add(mechanicalSystem);
				GnomanEmpire.Instance.Fortress.AddMechanicalSystem(mechanicalSystem);
				MergeSystem(mConnection2, mechanicalSystem);
			}
		}
		mConnections.Clear();
	}

	public virtual Vector3[] ConnectionCells()
	{
		MechanismDef mechanismDef = GnomanEmpire.Instance.GameDefs.MechanismDef(mMechanismID);
		return mechanismDef.ConnectionCells;
	}

	protected virtual bool MakeConnection(Mechanism mechanism)
	{
		if (!mechanism.mAcceptingNewConnections)
		{
			return false;
		}
		Camera camera = GnomanEmpire.Instance.Camera;
		Vector3[] array = mechanism.ConnectionCells();
		Vector3 vector = Position - mechanism.Position;
		bool flag = false;
		Vector3[] array2 = array;
		foreach (Vector3 vector2 in array2)
		{
			if (vector2 == vector)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		Connect(mechanism);
		mechanism.Connect(this);
		return true;
	}

	protected void ForceConnection(Mechanism mechanism)
	{
		Connect(mechanism);
		mechanism.Connect(this);
	}

	protected bool AttemptConnection(Mechanism mechanism, ref List<MechanicalSystem> connectedSystems)
	{
		if (MakeConnection(mechanism))
		{
			if (!connectedSystems.Contains(mechanism.mSystem))
			{
				connectedSystems.Add(mechanism.mSystem);
			}
			return true;
		}
		return false;
	}

	protected void Connect(Mechanism mechanism)
	{
		if (!mConnections.Contains(mechanism))
		{
			mConnections.Add(mechanism);
		}
	}

	private void BreakConnection(Mechanism mechanism)
	{
		Disconnect(mechanism);
		mechanism.Disconnect(this);
	}

	private void Disconnect(Mechanism mechanism)
	{
		mConnections.Remove(mechanism);
	}

	public virtual void OnSystemUpdate()
	{
	}

	public void SetSystem(MechanicalSystem system)
	{
		if (mSystem != null)
		{
			mSystem.RemoveMechanism(this);
		}
		mSystem = system;
		if (mSystem != null)
		{
			mSystem.AddMechanism(this);
		}
	}

	protected void MergeSystem(Mechanism mechanism, MechanicalSystem newSystem)
	{
		LinkedList<Mechanism> linkedList = new LinkedList<Mechanism>();
		LinkedList<Mechanism> linkedList2 = new LinkedList<Mechanism>();
		linkedList.AddFirst(mechanism);
		while (linkedList.Count > 0)
		{
			Mechanism mechanism2 = linkedList.First();
			linkedList.RemoveFirst();
			linkedList2.AddLast(mechanism2);
			mechanism2.SetSystem(newSystem);
			foreach (Mechanism mConnection in mechanism2.mConnections)
			{
				if (mConnection.mSystem != newSystem && !linkedList.Contains(mConnection) && !linkedList2.Contains(mConnection))
				{
					linkedList.AddLast(mConnection);
				}
			}
		}
		newSystem.Update();
	}

	public virtual float Power()
	{
		MechanismDef mechanismDef = GnomanEmpire.Instance.GameDefs.MechanismDef(mMechanismID);
		return mechanismDef.Power;
	}

	public bool IsPowersource()
	{
		MechanismDef mechanismDef = GnomanEmpire.Instance.GameDefs.MechanismDef(mMechanismID);
		return mechanismDef.Power > 0f;
	}
}
