using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class Grove : Designation
{
	private Vector3 mUnplantedSpot;

	private Vector3 mReadyToClipSpot;

	private Vector3 mReadyToHarvestSpot;

	private Vector3 mReadyToFellSpot;

	private bool mPlant;

	private bool mClip;

	private bool mHarvest;

	private bool mFell;

	private string mClippingMaterialID;

	private int mPriority;

	private bool mSuspended;

	public bool Plant
	{
		get
		{
			return mPlant;
		}
		set
		{
			mPlant = value;
		}
	}

	public bool Clip
	{
		get
		{
			return mClip;
		}
		set
		{
			mClip = value;
		}
	}

	public bool Harvest
	{
		get
		{
			return mHarvest;
		}
		set
		{
			mHarvest = value;
		}
	}

	public bool Fell
	{
		get
		{
			return mFell;
		}
		set
		{
			mFell = value;
		}
	}

	public string ClippingMaterialID
	{
		get
		{
			return mClippingMaterialID;
		}
		set
		{
			mClippingMaterialID = value;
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

	public Grove(int level)
		: base(level)
	{
		mColor = new Color(0.5f, 0f, 0.75f, 0.25f);
		mUnplantedSpot = -Vector3.One;
		mReadyToClipSpot = -Vector3.One;
		mReadyToHarvestSpot = -Vector3.One;
		mReadyToFellSpot = -Vector3.One;
		mPlant = true;
		mClip = true;
		mHarvest = true;
		mFell = true;
		mClippingMaterialID = "MATERIALID_NONE";
		mPriority = 5;
		mSuspended = false;
	}

	public Grove(BinaryReader reader)
		: base(reader)
	{
		mUnplantedSpot = new Vector3(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
		mReadyToClipSpot = new Vector3(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
		mReadyToHarvestSpot = new Vector3(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
		mReadyToFellSpot = new Vector3(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
		mPlant = reader.ReadBoolean();
		mClip = reader.ReadBoolean();
		mHarvest = reader.ReadBoolean();
		mFell = reader.ReadBoolean();
		if (GnomanEmpire.Instance.LoadingSaveVersion < 75)
		{
			mClippingMaterialID = Map.ConvertMaterialID(reader.ReadInt32());
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 76)
		{
			mClippingMaterialID = Map.ConvertMaterialID_Pre76(reader.ReadString());
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 78)
		{
			mClippingMaterialID = Map.ConvertMaterialID_Pre78(reader.ReadString());
		}
		else
		{
			mClippingMaterialID = reader.ReadString();
		}
		mPriority = reader.ReadInt32();
		mSuspended = reader.ReadBoolean();
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write((int)mUnplantedSpot.X);
		writer.Write((int)mUnplantedSpot.Y);
		writer.Write((int)mUnplantedSpot.Z);
		writer.Write((int)mReadyToClipSpot.X);
		writer.Write((int)mReadyToClipSpot.Y);
		writer.Write((int)mReadyToClipSpot.Z);
		writer.Write((int)mReadyToHarvestSpot.X);
		writer.Write((int)mReadyToHarvestSpot.Y);
		writer.Write((int)mReadyToHarvestSpot.Z);
		writer.Write((int)mReadyToFellSpot.X);
		writer.Write((int)mReadyToFellSpot.Y);
		writer.Write((int)mReadyToFellSpot.Z);
		writer.Write(mPlant);
		writer.Write(mClip);
		writer.Write(mHarvest);
		writer.Write(mFell);
		writer.Write(mClippingMaterialID);
		writer.Write(mPriority);
		writer.Write(mSuspended);
	}

	protected override bool ShouldDraw()
	{
		return mMouseHovered || GnomanEmpire.Instance.Region.TileSelectionManager.NextJob == JobType.CreateGrove || GnomanEmpire.Instance.Settings.ShowFarms;
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 pos, float visibility)
	{
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(pos);
		if (mMouseHovered || !(cell.EmbeddedFloor is TilledSoil))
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
			mUnplantedSpot = new Vector3(mAreas[0].X, mAreas[0].Y, mLevel);
		}
	}

	public override void RemoveFromManager()
	{
		GnomanEmpire.Instance.Fortress.GroveManager.RemoveGrove(this);
	}

	protected override void AddingCell(MapCell cell)
	{
	}

	protected override void RemovingCell(MapCell cell)
	{
		if (cell.ProposedJob != null)
		{
			cell.ProposedJob.RemoveJob();
		}
	}

	protected override string GenerateName()
	{
		if (mClippingMaterialID == "MATERIALID_NONE")
		{
			return "grove";
		}
		MaterialProperty materialProperty = GnomanEmpire.Instance.GameDefs.MaterialDef(mClippingMaterialID);
		return $"{materialProperty.Name} grove";
	}

	protected override bool CanDesignateCell(MapCell cell, Vector3 pos)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		return GnomanEmpire.Instance.Map.IsWalkable(pos) && (!cell.HasWall() || cell.EmbeddedWall is Tree || cell.EmbeddedWall is Sapling) && !cell.HasRamp() && !cell.HasDesignation() && cell.ProposedJob == null && cell.Floor == gameDefs.IndexOfMaterial(gameDefs.DesignationSettings.GroveMaterialID);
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
					Vector3 pos = new Vector3(j, i, mLevel);
					MapCell cell = map.GetCell(pos);
					if (!cell.HasEmbeddedWall() && cell.ProposedJob == null)
					{
						mUnplantedSpot = pos;
						return true;
					}
				}
			}
		}
		return false;
	}

	public Vector3 PlantSpot()
	{
		if (mSuspended || !mPlant)
		{
			return -Vector3.One;
		}
		Map map = GnomanEmpire.Instance.Map;
		if (mUnplantedSpot != -Vector3.One)
		{
			MapCell cell = map.GetCell(mUnplantedSpot);
			if (!cell.HasEmbeddedWall() && cell.ProposedJob == null)
			{
				return mUnplantedSpot;
			}
		}
		if (HasUnplantedSpot())
		{
			return mUnplantedSpot;
		}
		return -Vector3.One;
	}

	private bool HasClipSpot()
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
					if (cell.EmbeddedWall is Tree { HasClipping: not false } && cell.ProposedJob == null)
					{
						mReadyToClipSpot = pos;
						return true;
					}
				}
			}
		}
		return false;
	}

	public Vector3 ClipSpot()
	{
		if (mSuspended || !mClip)
		{
			return -Vector3.One;
		}
		Map map = GnomanEmpire.Instance.Map;
		if (mReadyToClipSpot != -Vector3.One)
		{
			MapCell cell = map.GetCell(mReadyToClipSpot);
			if (cell.EmbeddedWall is Tree { HasClipping: not false } && cell.ProposedJob == null)
			{
				return mReadyToClipSpot;
			}
		}
		if (HasClipSpot())
		{
			return mReadyToClipSpot;
		}
		return -Vector3.One;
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
					if (cell.EmbeddedWall is Tree { HasFruit: not false } tree && (!tree.HasClipping || !mClip) && cell.ProposedJob == null)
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
		if (mSuspended || !mHarvest)
		{
			return -Vector3.One;
		}
		Map map = GnomanEmpire.Instance.Map;
		if (mReadyToHarvestSpot != -Vector3.One)
		{
			MapCell cell = map.GetCell(mReadyToHarvestSpot);
			if (cell.EmbeddedWall is Tree { HasFruit: not false } && cell.ProposedJob == null)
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

	private bool HasFellSpot()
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
					if (cell.EmbeddedWall is Tree tree && cell.ProposedJob == null && (!tree.HasClipping || !mClip) && (!tree.HasFruit || !mHarvest))
					{
						mReadyToFellSpot = pos;
						return true;
					}
				}
			}
		}
		return false;
	}

	public Vector3 FellSpot()
	{
		if (mSuspended || !mFell)
		{
			return -Vector3.One;
		}
		Map map = GnomanEmpire.Instance.Map;
		if (mReadyToFellSpot != -Vector3.One)
		{
			MapCell cell = map.GetCell(mReadyToFellSpot);
			if (cell.EmbeddedWall is Tree tree && cell.ProposedJob == null && (!tree.HasClipping || !mClip) && (!tree.HasFruit || !mHarvest))
			{
				return mReadyToFellSpot;
			}
		}
		if (HasFellSpot())
		{
			return mReadyToFellSpot;
		}
		return -Vector3.One;
	}

	public void CountTrees(out int total, out int planted, out int clipping, out int fruit, out int trees)
	{
		total = 0;
		planted = 0;
		clipping = 0;
		fruit = 0;
		trees = 0;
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
					if (cell.EmbeddedWall is Sapling)
					{
						planted++;
					}
					if (cell.EmbeddedWall is Tree tree)
					{
						planted++;
						trees++;
						if (tree.HasClipping)
						{
							clipping++;
						}
						if (tree.HasFruit)
						{
							fruit++;
						}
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
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new GroveUI(GnomanEmpire.Instance.GuiManager.Manager, this));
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
