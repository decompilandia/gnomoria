using System.Collections.Generic;
using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class TinkerBench : Workshop
{
	private TinkerJob mTinkerJob;

	public TinkerJob TinkerJob => mTinkerJob;

	public TinkerBench(Vector3 pos, string workshopID, List<Item> components)
		: base(pos, workshopID, components)
	{
		mTinkerJob = null;
	}

	public TinkerBench(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(CraftPos());
		mTinkerJob = cell.ProposedJob as TinkerJob;
		WorkshopDef workshopDef = GnomanEmpire.Instance.GameDefs.WorkshopDef(base.WorkshopID);
		GnomanEmpire.Instance.Fortress.BlueprintManager.AddTinkerbench(workshopDef.ResearchID, this);
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
	}

	public override int TypeID()
	{
		return 29;
	}

	public override void OnSpawn()
	{
		base.OnSpawn();
		CreateJob();
		WorkshopDef workshopDef = GnomanEmpire.Instance.GameDefs.WorkshopDef(base.WorkshopID);
		GnomanEmpire.Instance.Fortress.BlueprintManager.AddTinkerbench(workshopDef.ResearchID, this);
	}

	public override void OnDelete()
	{
		base.OnDelete();
		if (mTinkerJob != null)
		{
			mTinkerJob.RemoveJob();
		}
		WorkshopDef workshopDef = GnomanEmpire.Instance.GameDefs.WorkshopDef(base.WorkshopID);
		GnomanEmpire.Instance.Fortress.BlueprintManager.RemoveTinkerbench(workshopDef.ResearchID, this);
	}

	public override void ShowBuildMenu()
	{
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new TinkerBenchUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}

	protected override Color FloorColor()
	{
		if (mTinkerJob != null && mTinkerJob.Claimed)
		{
			return new Color(0f, 0.75f, 0f, 0.25f);
		}
		return new Color(0.75f, 0.75f, 0f, 0.25f);
	}

	public override Job GetJob(Character character)
	{
		if (base.Suspended)
		{
			return null;
		}
		WorkshopDef workshopDef = GnomanEmpire.Instance.GameDefs.WorkshopDef(base.WorkshopID);
		if (GnomanEmpire.Instance.Fortress.BlueprintManager.FinishedResearching(workshopDef.ResearchID))
		{
			return null;
		}
		if (mTinkerJob != null)
		{
			if (!mTinkerJob.Claimed)
			{
				return mTinkerJob;
			}
			return null;
		}
		CreateJob();
		return mTinkerJob;
	}

	public void JobComplete(TinkerJob job)
	{
		if (mTinkerJob == job)
		{
			mTinkerJob = null;
		}
	}

	protected override void RemoveJob()
	{
		base.RemoveJob();
		if (mTinkerJob != null)
		{
			mTinkerJob.RemoveJob();
			mTinkerJob = null;
		}
	}

	private void CreateJob()
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		WorkshopDef workshopDef = gameDefs.WorkshopDef(base.WorkshopID);
		mTinkerJob = new TinkerJob(Position + new Vector3(workshopDef.CraftPosition, 0f), new TinkerJobData(ID));
	}
}
