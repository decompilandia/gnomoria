using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class Farm : Designation
{
	private Vector3 mUntilledSpot;

	private Vector3 mUnplantedSpot;

	private Vector3 mReadyToHarvestSpot;

	private string mSeedMaterialID;

	private int mPriority;

	private bool mSuspended;

	private bool mUnderground;

	public string SeedMaterialID
	{
		get
		{
			return mSeedMaterialID;
		}
		set
		{
			mSeedMaterialID = value;
		}
	}

	public int Priority
	{
		get
		{
			return mPriority;
		}
		set
		{
			mPriority = value;
		}
	}

	public bool Suspended
	{
		get
		{
			return mSuspended;
		}
		set
		{
			Suspend(value);
		}
	}

	public bool Underground => mUnderground;

	public Farm(int level, bool underground = false)
		: base(level)
	{
		mColor = new Color(0.5f, 0f, 0.75f, 0.25f);
		mUnplantedSpot = -Vector3.One;
		mReadyToHarvestSpot = -Vector3.One;
		mSeedMaterialID = "MATERIALID_NONE";
		mPriority = 5;
		mSuspended = false;
		mUnderground = underground;
	}

	public Farm(BinaryReader reader)
		: base(reader)
	{
		mUntilledSpot = new Vector3(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
		mUnplantedSpot = new Vector3(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
		mReadyToHarvestSpot = new Vector3(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
		if (GnomanEmpire.Instance.LoadingSaveVersion < 75)
		{
			mSeedMaterialID = Map.ConvertMaterialID(reader.ReadInt32());
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 76)
		{
			mSeedMaterialID = Map.ConvertMaterialID_Pre76(reader.ReadString());
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 78)
		{
			mSeedMaterialID = Map.ConvertMaterialID_Pre78(reader.ReadString());
		}
		else
		{
			mSeedMaterialID = reader.ReadString();
		}
		mPriority = reader.ReadInt32();
		mSuspended = reader.ReadBoolean();
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 36)
		{
			mUnderground = reader.ReadBoolean();
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write((int)mUntilledSpot.X);
		writer.Write((int)mUntilledSpot.Y);
		writer.Write((int)mUntilledSpot.Z);
		writer.Write((int)mUnplantedSpot.X);
		writer.Write((int)mUnplantedSpot.Y);
		writer.Write((int)mUnplantedSpot.Z);
		writer.Write((int)mReadyToHarvestSpot.X);
		writer.Write((int)mReadyToHarvestSpot.Y);
		writer.Write((int)mReadyToHarvestSpot.Z);
		writer.Write(mSeedMaterialID);
		writer.Write(mPriority);
		writer.Write(mSuspended);
		writer.Write(mUnderground);
	}

	protected override bool ShouldDraw()
	{
		return mMouseHovered || GnomanEmpire.Instance.Region.TileSelectionManager.NextJob == JobType.CreateFarm || GnomanEmpire.Instance.Region.TileSelectionManager.NextJob == JobType.CreateUndergroundFarm || GnomanEmpire.Instance.Settings.ShowFarms;
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 pos, float visibility)
	{
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(pos);
		if (mMouseHovered || !(cell.EmbeddedFloor is FarmPlot))
		{
			if (mSuspended)
			{
				base.Draw(spriteBatch, pos, new Color(0.75f, 0f, 0f, 0.25f), visibility);
			}
			else
			{
				base.Draw(spriteBatch, pos, visibility);
			}
		}
	}

	protected override void FinishedDividingAreas()
	{
		if (mAreas.Count > 0)
		{
			mUntilledSpot = new Vector3(mAreas[0].X, mAreas[0].Y, mLevel);
		}
		Map map = GnomanEmpire.Instance.Map;
		foreach (Rectangle mArea in mAreas)
		{
			for (int i = mArea.Top; i <= mArea.Bottom; i++)
			{
				for (int j = mArea.Left; j <= mArea.Right; j++)
				{
					Vector3 pos = new Vector3(j, i, mLevel);
					MapCell cell = map.GetCell(pos);
					if (cell.EmbeddedFloor is TilledSoil tilledSoil)
					{
						tilledSoil.StopDecaying();
					}
				}
			}
		}
	}

	public override void RemoveFromManager()
	{
		GnomanEmpire.Instance.Fortress.FarmManager.RemoveFarm(this);
	}

	protected override void AddingCell(MapCell cell)
	{
	}

	protected override void RemovingCell(MapCell cell)
	{
		if (cell.HasEmbeddedWall() && cell.EmbeddedWall is Crop crop)
		{
			crop.Wild = true;
		}
		if (cell.HasEmbeddedFloor() && cell.EmbeddedFloor is TilledSoil tilledSoil)
		{
			tilledSoil.Decay();
		}
		if (cell.ProposedJob != null)
		{
			cell.ProposedJob.RemoveJob();
		}
	}

	protected override string GenerateName()
	{
		if (mSeedMaterialID == "MATERIALID_NONE")
		{
			return "farm";
		}
		MaterialProperty materialProperty = GnomanEmpire.Instance.GameDefs.MaterialDef(mSeedMaterialID);
		return $"{materialProperty.Name} farm";
	}

	protected override bool CanDesignateCell(MapCell cell, Vector3 pos)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		return GnomanEmpire.Instance.Map.IsWalkable(pos) && !cell.HasWall() && !cell.HasRamp() && !cell.HasDesignation() && cell.ProposedJob == null && cell.Floor == gameDefs.IndexOfMaterial(gameDefs.DesignationSettings.FarmMaterialID) && cell.Outside != mUnderground;
	}

	private bool HasUntilledSpot()
	{
		Map map = GnomanEmpire.Instance.Map;
		foreach (Rectangle mArea in mAreas)
		{
			for (int i = mArea.Top; i <= mArea.Bottom; i++)
			{
				for (int j = mArea.Left; j <= mArea.Right; j++)
				{
					Vector3 pos = new Vector3(j, i, mLevel);
					MapCell cell = map.GetCell(pos);
					if (!(cell.EmbeddedFloor is TilledSoil) && cell.ProposedJob == null)
					{
						mUntilledSpot = pos;
						return true;
					}
				}
			}
		}
		return false;
	}

	public Vector3 UntilledSpot()
	{
		if (mSuspended)
		{
			return -Vector3.One;
		}
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(mUntilledSpot);
		if (!(cell.EmbeddedFloor is TilledSoil) && cell.ProposedJob == null)
		{
			return mUntilledSpot;
		}
		if (HasUntilledSpot())
		{
			return mUntilledSpot;
		}
		return -Vector3.One;
	}

	private bool HasUnplantedSpot()
	{
		Map map = GnomanEmpire.Instance.Map;
		foreach (Rectangle mArea in mAreas)
		{
			for (int i = mArea.Top; i <= mArea.Bottom; i++)
			{
				for (int j = mArea.Left; j <= mArea.Right; j++)
				{
					Vector3 spot = new Vector3(j, i, mLevel);
					if (CheckSpot(spot))
					{
						mUnplantedSpot = spot;
						return true;
					}
				}
			}
		}
		return false;
	}

	public Vector3 UnplantedSpot()
	{
		if (mSuspended)
		{
			return -Vector3.One;
		}
		if (CheckSpot(mUnplantedSpot))
		{
			return mUnplantedSpot;
		}
		if (HasUnplantedSpot())
		{
			return mUnplantedSpot;
		}
		return -Vector3.One;
	}

	private bool CheckSpot(Vector3 spot)
	{
		if (spot == -Vector3.One)
		{
			return false;
		}
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(spot);
		if (cell.HasWall())
		{
			return false;
		}
		if (mUnderground)
		{
			if (cell.EmbeddedFloor is Mud mud && cell.ProposedJob == null && mud.PlantedSeed == null)
			{
				return true;
			}
		}
		else if (cell.EmbeddedFloor is TilledSoil tilledSoil && cell.ProposedJob == null && tilledSoil.PlantedSeed == null)
		{
			return true;
		}
		return false;
	}

	private bool HasHarvestSpot()
	{
		Map map = GnomanEmpire.Instance.Map;
		foreach (Rectangle mArea in mAreas)
		{
			for (int i = mArea.Top; i <= mArea.Bottom; i++)
			{
				for (int j = mArea.Left; j <= mArea.Right; j++)
				{
					Vector3 pos = new Vector3(j, i, mLevel);
					MapCell cell = map.GetCell(pos);
					if (cell.EmbeddedWall is Crop && cell.ProposedJob == null)
					{
						mReadyToHarvestSpot = pos;
						return true;
					}
				}
			}
		}
		return false;
	}

	public Vector3 HarvestSpot()
	{
		if (mSuspended)
		{
			return -Vector3.One;
		}
		Map map = GnomanEmpire.Instance.Map;
		if (mReadyToHarvestSpot != -Vector3.One)
		{
			MapCell cell = map.GetCell(mReadyToHarvestSpot);
			if (cell.EmbeddedWall is Crop && cell.ProposedJob == null)
			{
				return mReadyToHarvestSpot;
			}
		}
		if (HasHarvestSpot())
		{
			return mReadyToHarvestSpot;
		}
		return -Vector3.One;
	}

	public void CountPlots(out int total, out int tilled, out int planted, out int readyToHarvest)
	{
		total = 0;
		tilled = 0;
		planted = 0;
		readyToHarvest = 0;
		Map map = GnomanEmpire.Instance.Map;
		foreach (Rectangle mArea in mAreas)
		{
			for (int i = mArea.Top; i <= mArea.Bottom; i++)
			{
				for (int j = mArea.Left; j <= mArea.Right; j++)
				{
					Vector3 pos = new Vector3(j, i, mLevel);
					MapCell cell = map.GetCell(pos);
					total++;
					if (mUnderground)
					{
						if (cell.EmbeddedFloor is Mud mud)
						{
							tilled++;
							if (mud.PlantedSeed != null)
							{
								planted++;
							}
						}
					}
					else if (cell.EmbeddedFloor is TilledSoil tilledSoil)
					{
						tilled++;
						if (tilledSoil.PlantedSeed != null)
						{
							planted++;
						}
					}
					if (cell.EmbeddedWall is Crop)
					{
						readyToHarvest++;
					}
				}
			}
		}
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
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new FarmUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}

	private void RemoveJobs()
	{
		Map map = GnomanEmpire.Instance.Map;
		foreach (Rectangle mArea in mAreas)
		{
			for (int i = mArea.Top; i <= mArea.Bottom; i++)
			{
				for (int j = mArea.Left; j <= mArea.Right; j++)
				{
					Vector3 pos = new Vector3(j, i, mLevel);
					MapCell cell = map.GetCell(pos);
					if (cell.ProposedJob != null)
					{
						cell.ProposedJob.RemoveJob();
					}
				}
			}
		}
	}

	private void Suspend(bool suspend)
	{
		if (suspend && !mSuspended)
		{
			RemoveJobs();
		}
		mSuspended = suspend;
	}
}
