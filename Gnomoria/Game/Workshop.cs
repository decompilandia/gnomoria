using System;
using System.Collections.Generic;
using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class Workshop : GameEntity
{
	private string mWorkshopID;

	private List<Item> mComponents;

	private List<uint> mComponentIDs;

	private int mCurrentJobIndex;

	private CraftItemJob mCurrentJob;

	private List<WorkshopJob> mJobQueue;

	protected bool mMouseHovered;

	private CameraOrientation mOrientation;

	private int mPriority;

	private bool mSuspended;

	private bool mAcceptGeneratedJobs;

	private Character mWorker;

	private uint mWorkerID;

	private List<RebuildAutomotonWorkshopJob> mRebuildAutomatonJobQueue;

	private int mCurrentRebuildJobIndex;

	public string WorkshopID => mWorkshopID;

	public List<WorkshopJob> JobQueue => mJobQueue;

	public WorkshopJob CurrentOrder => mCurrentJob != null && mCurrentJobIndex >= 0 && mCurrentJobIndex < mJobQueue.Count ? mJobQueue[mCurrentJobIndex] : null;

	public bool MouseHover
	{
		get
		{
			return mMouseHovered;
		}
		set
		{
			mMouseHovered = value;
		}
	}

	public CameraOrientation Orientation
	{
		get
		{
			return mOrientation;
		}
		set
		{
			mOrientation = value;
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

	public bool AcceptGeneratedJobs
	{
		get
		{
			return mAcceptGeneratedJobs;
		}
		set
		{
			SetAcceptGeneratedJobs(value);
		}
	}

	public Character Worker => mWorker;

	public bool HasAssignedWorker => mWorker != null;

	public List<RebuildAutomotonWorkshopJob> RebuildAutomatonJobQueue => mRebuildAutomatonJobQueue;

	public Workshop(Vector3 position, string workshopID, List<Item> components)
		: base(position)
	{
		mWorkshopID = workshopID;
		mComponents = components;
		mComponentIDs = null;
		foreach (Item mComponent in mComponents)
		{
			mComponent.Parent = this;
		}
		mJobQueue = new List<WorkshopJob>();
		mCurrentJobIndex = -1;
		mCurrentJob = null;
		mMouseHovered = false;
		mOrientation = CameraOrientation.FrontLeft;
		mPriority = 5;
		mSuspended = false;
		mAcceptGeneratedJobs = true;
		mWorker = null;
		mRebuildAutomatonJobQueue = new List<RebuildAutomotonWorkshopJob>();
		mCurrentRebuildJobIndex = -1;
	}

	public Workshop(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		if (GnomanEmpire.Instance.LoadingSaveVersion < 74)
		{
			mWorkshopID = ((WorkshopID)reader.ReadInt32()).ToString();
		}
		else
		{
			mWorkshopID = reader.ReadString();
		}
		int num = reader.ReadInt32();
		mComponentIDs = new List<uint>(num);
		mComponents = new List<Item>(num);
		for (int i = 0; i < num; i++)
		{
			mComponentIDs.Add(reader.ReadUInt32());
		}
		mCurrentJobIndex = reader.ReadInt32();
		num = reader.ReadInt32();
		mJobQueue = new List<WorkshopJob>(num);
		for (int i = 0; i < num; i++)
		{
			mJobQueue.Add(new WorkshopJob(reader, entMan, this));
		}
		mMouseHovered = false;
		mOrientation = (CameraOrientation)reader.ReadInt32();
		mPriority = reader.ReadInt32();
		mSuspended = reader.ReadBoolean();
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 29)
		{
			mAcceptGeneratedJobs = reader.ReadBoolean();
		}
		else
		{
			mAcceptGeneratedJobs = true;
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 18)
		{
			mWorkerID = reader.ReadUInt32();
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 73)
		{
			num = reader.ReadInt32();
			mRebuildAutomatonJobQueue = new List<RebuildAutomotonWorkshopJob>(num);
			for (int i = 0; i < num; i++)
			{
				mRebuildAutomatonJobQueue.Add(new RebuildAutomotonWorkshopJob(reader, entMan, this));
			}
			mCurrentRebuildJobIndex = reader.ReadInt32();
		}
		else
		{
			mRebuildAutomatonJobQueue = new List<RebuildAutomotonWorkshopJob>();
			mCurrentRebuildJobIndex = -1;
		}
		entMan.AddToSerializationFinishedCallback(this);
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		bool flag = false;
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		foreach (uint mComponentID in mComponentIDs)
		{
			if (!(entityManager.Entity(mComponentID) is Item item))
			{
				flag = true;
				continue;
			}
			if (GnomanEmpire.Instance.LoadingSaveVersion < 43)
			{
				item.Parent = this;
			}
			mComponents.Add(item);
		}
		mComponentIDs = null;
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(CraftPos());
		mCurrentJob = cell.ProposedJob as CraftItemJob;
		if (GnomanEmpire.Instance.LoadingSaveVersion < 22)
		{
			RemoveOutdatedJobs();
			if (mCurrentJob != null)
			{
				CraftItemJobData craftItemJobData = mCurrentJob.Data as CraftItemJobData;
				if (ShouldRemoveOutdatedJob(craftItemJobData.CraftableItem.ItemID))
				{
					mCurrentJob.RemoveJob();
					mCurrentJob = null;
				}
			}
		}
		SetWorker(entityManager.Entity(mWorkerID) as Character);
		foreach (WorkshopJob item2 in mJobQueue)
		{
			item2.OnSerializationComplete();
		}
		foreach (RebuildAutomotonWorkshopJob item3 in mRebuildAutomatonJobQueue)
		{
			item3.OnSerializationComplete();
		}
		if (flag)
		{
			Deconstruct();
		}
	}

	private void RemoveOutdatedJobs()
	{
		int num = 0;
		while (num < mJobQueue.Count)
		{
			if (ShouldRemoveOutdatedJob(mJobQueue[num].CraftableItem.ItemID))
			{
				mJobQueue.RemoveAt(num);
			}
			else
			{
				num++;
			}
		}
	}

	private bool ShouldRemoveOutdatedJob(string itemID)
	{
		if (!Enum.TryParse<ItemID>(itemID, out var result))
		{
			return false;
		}
		if (WorkshopID == GameLibrary.WorkshopID.Stonemason.ToString())
		{
			ItemID itemID2 = result;
			if (itemID2 == ItemID.Table)
			{
				return true;
			}
		}
		else if (WorkshopID == GameLibrary.WorkshopID.Carpenter.ToString())
		{
			switch (result)
			{
			case ItemID.Table:
			case ItemID.Bed:
			case ItemID.FancyBed:
				return true;
			}
		}
		else if (WorkshopID == GameLibrary.WorkshopID.Blacksmith.ToString())
		{
			switch (result)
			{
			case ItemID.Pickaxe:
			case ItemID.FellingAxe:
				return true;
			}
		}
		else if (WorkshopID == GameLibrary.WorkshopID.Tailor.ToString())
		{
			ItemID itemID2 = result;
			if (itemID2 == ItemID.Bag || itemID2 == ItemID.AmmoPouch)
			{
				return true;
			}
		}
		else if (WorkshopID == GameLibrary.WorkshopID.Leatherworker.ToString() || WorkshopID == GameLibrary.WorkshopID.Armorer.ToString() || WorkshopID == GameLibrary.WorkshopID.Weaponsmith.ToString() || WorkshopID == GameLibrary.WorkshopID.Engineer.ToString())
		{
			return true;
		}
		return false;
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mWorkshopID);
		writer.Write(mComponents.Count);
		foreach (Item mComponent in mComponents)
		{
			writer.Write(mComponent.ID);
		}
		writer.Write(mCurrentJobIndex);
		writer.Write(mJobQueue.Count);
		foreach (WorkshopJob item in mJobQueue)
		{
			item.Serialize(writer);
		}
		writer.Write((int)mOrientation);
		writer.Write(mPriority);
		writer.Write(mSuspended);
		writer.Write(mAcceptGeneratedJobs);
		if (mWorker == null)
		{
			writer.Write(uint.MaxValue);
		}
		else
		{
			writer.Write(mWorker.ID);
		}
		writer.Write(mRebuildAutomatonJobQueue.Count);
		foreach (RebuildAutomotonWorkshopJob item2 in mRebuildAutomatonJobQueue)
		{
			item2.Serialize(writer);
		}
		writer.Write(mCurrentRebuildJobIndex);
	}

	public override int TypeID()
	{
		return 27;
	}

	public override string Name()
	{
		return GnomanEmpire.Instance.GameDefs.WorkshopDef(WorkshopID).Name;
	}

	public override void ShowDetailsUI()
	{
		ShowBuildMenu();
	}

	public virtual void ShowBuildMenu()
	{
#if ANDROID
		if (Game.GUI.Mobile.MobileUI.Instance != null)
		{
			Game.GUI.Mobile.MobileUI.Instance.OpenWorkshopDetail(this);
			return;
		}
#endif
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new WorkshopUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}

	public void CraftItem(CraftableItem craftableItem, List<string> materialIDs, ItemQuality quality = ItemQuality.Legendary, bool atMostQuality = true)
	{
		mJobQueue.Add(new WorkshopJob(this, craftableItem, materialIDs, quality, atMostQuality));
	}

	public WorkshopJob CraftItem(CraftableItem craftableItem, string materialID)
	{
		List<string> list = new List<string>();
		if (craftableItem.Components[0].AllowedMaterials.Count == 0 || craftableItem.Components[0].AllowedMaterials.Contains(materialID))
		{
			list.Add(materialID);
		}
		else
		{
			list.Add(craftableItem.Components[0].AllowedMaterials[0]);
		}
		for (int i = 1; i < craftableItem.Components.Length; i++)
		{
			if (craftableItem.Components[i].AllowedMaterials.Count == 0)
			{
				list.Add("MATERIALID_NONE");
			}
			else
			{
				list.Add(craftableItem.Components[i].AllowedMaterials[0]);
			}
		}
		WorkshopJob workshopJob = new WorkshopJob(this, craftableItem, list, ItemQuality.Legendary, atMostQuality: true);
		if (mCurrentJobIndex != -1)
		{
			if (mCurrentJob != null)
			{
				mCurrentJob.RemoveJob();
			}
			mCurrentJob = null;
			mCurrentJobIndex = -1;
		}
		mJobQueue.Insert(0, workshopJob);
		return workshopJob;
	}

	public void RebuildAutomaton(CraftableItem craftableItem, List<string> materialIDs, AutomatonCore core)
	{
		mRebuildAutomatonJobQueue.Add(new RebuildAutomotonWorkshopJob(this, craftableItem, materialIDs, core));
	}

	public virtual Job GetJob(Character character)
	{
		if (IsCluttered() || mSuspended)
		{
			return null;
		}
		if (mCurrentJob != null)
		{
			if (mCurrentJob.Claimed)
			{
				return null;
			}
			if (AreComponentsAvailable() && mCurrentJob.RequiredSkillLevel < character.SkillLevel(mCurrentJob.SkillUsed))
			{
				return mCurrentJob;
			}
			mCurrentJob.RemoveJob();
			mCurrentJob = null;
			mCurrentJobIndex = -1;
			mCurrentRebuildJobIndex = -1;
		}
		if (CraftPos() == Position)
		{
			MapCell mapCell = Cell();
			if (mapCell.ProposedJob != null && !(mapCell.ProposedJob is CraftItemJob))
			{
				return null;
			}
		}
		for (int i = 0; i < mRebuildAutomatonJobQueue.Count; i++)
		{
			RebuildAutomotonWorkshopJob rebuildAutomotonWorkshopJob = mRebuildAutomatonJobQueue[i];
			if (rebuildAutomotonWorkshopJob.Core.Claimed || rebuildAutomotonWorkshopJob.CraftableItem.RequiredSkillLevel > character.SkillLevel(rebuildAutomotonWorkshopJob.CraftableItem.SkillUsed))
			{
				continue;
			}
			CreateRebuildAutomatonJob(rebuildAutomotonWorkshopJob.CraftableItem, rebuildAutomotonWorkshopJob.MaterialIDs, rebuildAutomotonWorkshopJob.Core);
			if (mCurrentJob != null)
			{
				if (rebuildAutomotonWorkshopJob.ChildJob != null)
				{
					rebuildAutomotonWorkshopJob.ChildJob.RemoveJob();
					rebuildAutomotonWorkshopJob.ChildJobComplete();
				}
				mCurrentRebuildJobIndex = i;
				mCurrentJobIndex = -1;
				return mCurrentJob;
			}
			GenerateChildJob(rebuildAutomotonWorkshopJob);
		}
		for (int i = 0; i < mJobQueue.Count; i++)
		{
			WorkshopJob workshopJob = mJobQueue[i];
			if (workshopJob.CraftTo != 0)
			{
				string materialID = workshopJob.MaterialIDs[0];
				if (workshopJob.CraftableItem.ConversionMaterial != "MATERIALID_NONE")
				{
					materialID = workshopJob.CraftableItem.ConversionMaterial;
				}
				if (GnomanEmpire.Instance.Fortress.StockManager.QuantityInStock(workshopJob.CraftableItem.ItemID, materialID) >= workshopJob.CraftTo || workshopJob.CraftableItem.RequiredSkillLevel > character.SkillLevel(workshopJob.CraftableItem.SkillUsed))
				{
					continue;
				}
				CreateJob(workshopJob.CraftableItem, workshopJob.MaterialIDs);
			}
			else if (workshopJob.CraftableItem.RequiredSkillLevel <= character.SkillLevel(workshopJob.CraftableItem.SkillUsed))
			{
				CreateJob(workshopJob.CraftableItem, workshopJob.MaterialIDs);
			}
			if (mCurrentJob != null)
			{
				if (workshopJob.ChildJob != null)
				{
					workshopJob.ChildJob.RemoveJob();
					workshopJob.ChildJobComplete();
				}
				mCurrentJobIndex = i;
				mCurrentRebuildJobIndex = -1;
				return mCurrentJob;
			}
			GenerateChildJob(workshopJob);
		}
		return null;
	}

	public virtual bool IsIdle()
	{
		return mCurrentJob == null || !mCurrentJob.Claimed;
	}

	public void JobComplete(CraftItemJob job)
	{
		if (job != mCurrentJob)
		{
			return;
		}
		if (mCurrentJobIndex >= 0 && mCurrentJobIndex < mJobQueue.Count)
		{
			WorkshopJob workshopJob = mJobQueue[mCurrentJobIndex];
			workshopJob.JobComplete();
			if (!workshopJob.Repeat && workshopJob.CraftTo == 0)
			{
				mJobQueue.RemoveAt(mCurrentJobIndex);
			}
		}
		else if (mCurrentRebuildJobIndex >= 0 && mCurrentRebuildJobIndex < mRebuildAutomatonJobQueue.Count)
		{
			RebuildAutomotonWorkshopJob rebuildAutomotonWorkshopJob = mRebuildAutomatonJobQueue[mCurrentRebuildJobIndex];
			rebuildAutomotonWorkshopJob.JobComplete();
			mRebuildAutomatonJobQueue.RemoveAt(mCurrentRebuildJobIndex);
		}
		mCurrentJob = null;
		mCurrentJobIndex = -1;
		mCurrentRebuildJobIndex = -1;
	}

	private void CreateJob(CraftableItem craftableItem, List<string> materialIDs)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		WorkshopDef workshopDef = gameDefs.WorkshopDef(mWorkshopID);
		ItemDef itemDef = gameDefs.ItemDef(craftableItem.ItemID);
		if (craftableItem.Components.Length != materialIDs.Count)
		{
			return;
		}
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		mCurrentJob = new CraftItemJob(CraftPos(), ComponentsPos(), craftableItem.Difficulty, craftableItem.SkillUsed, craftableItem.RequiredSkillLevel, new CraftItemJobData(ID, craftableItem));
		for (int i = 0; i < craftableItem.Components.Length; i++)
		{
			if (!stockManager.AreItemsAvailable(CraftPos(), craftableItem.Components[i].ItemID, craftableItem.Components[i].Quantity, materialIDs[i]))
			{
				mCurrentJob.RemoveJob();
				mCurrentJob = null;
				mCurrentJobIndex = -1;
				mCurrentRebuildJobIndex = -1;
				break;
			}
			for (int j = 0; j < craftableItem.Components[i].Quantity; j++)
			{
				mCurrentJob.RequiredComponents.Add(new JobComponent(craftableItem.Components[i].ItemID, materialIDs[i]));
			}
		}
	}

	private void CreateRebuildAutomatonJob(CraftableItem craftableItem, List<string> materialIDs, AutomatonCore core)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		WorkshopDef workshopDef = gameDefs.WorkshopDef(mWorkshopID);
		ItemDef itemDef = gameDefs.ItemDef(craftableItem.ItemID);
		if (craftableItem.Components.Length != materialIDs.Count)
		{
			return;
		}
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		mCurrentJob = new RebuildAutomatonJob(CraftPos(), ComponentsPos(), core, craftableItem.Difficulty, craftableItem.SkillUsed, craftableItem.RequiredSkillLevel, new CraftItemJobData(ID, craftableItem));
		for (int i = 0; i < craftableItem.Components.Length; i++)
		{
			if (!stockManager.AreItemsAvailable(CraftPos(), craftableItem.Components[i].ItemID, craftableItem.Components[i].Quantity, materialIDs[i]))
			{
				mCurrentJob.RemoveJob();
				mCurrentJob = null;
				mCurrentJobIndex = -1;
				mCurrentRebuildJobIndex = -1;
				break;
			}
			for (int j = 0; j < craftableItem.Components[i].Quantity; j++)
			{
				mCurrentJob.RequiredComponents.Add(new JobComponent(craftableItem.Components[i].ItemID, materialIDs[i]));
			}
		}
	}

	private void GenerateChildJob(WorkshopJob jobDesc)
	{
		if (jobDesc.HasChildJob || !jobDesc.mAutoQueue)
		{
			return;
		}
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		WorkshopDef workshopDef = gameDefs.WorkshopDef(mWorkshopID);
		ItemDef itemDef = gameDefs.ItemDef(jobDesc.CraftableItem.ItemID);
		if (jobDesc.CraftableItem.Components.Length != jobDesc.MaterialIDs.Count)
		{
			return;
		}
		for (int i = 0; i < jobDesc.CraftableItem.Components.Length; i++)
		{
			if (!stockManager.AreItemsAvailable(CraftPos(), jobDesc.CraftableItem.Components[i].ItemID, jobDesc.CraftableItem.Components[i].Quantity, jobDesc.MaterialIDs[i]))
			{
				WorkshopJob workshopJob = GnomanEmpire.Instance.Fortress.GenerateWorkshopJob(CraftPos(), jobDesc.CraftableItem.Components[i].ItemID, jobDesc.MaterialIDs[i]);
				if (workshopJob != null)
				{
					workshopJob.AutoQueue = true;
					jobDesc.SetChildJob(workshopJob);
					workshopJob.SetWorkshopParent(this);
				}
				break;
			}
		}
	}

	private void SetAcceptGeneratedJobs(bool acceptGeneratedJobs)
	{
		if (acceptGeneratedJobs == mAcceptGeneratedJobs)
		{
			return;
		}
		mAcceptGeneratedJobs = acceptGeneratedJobs;
		if (mAcceptGeneratedJobs)
		{
			return;
		}
		int num = 0;
		int acceptGuard = 0;
		while (num < mJobQueue.Count)
		{
			if (++acceptGuard > 4096)
			{
				FreezeWatchdog.BoundHit("Workshop.SetAcceptGeneratedJobs", acceptGuard, "remaining=" + mJobQueue.Count);
				break;
			}
			if (mJobQueue[num].HasParent)
			{
				int before = mJobQueue.Count;
				WorkshopJob workshopJob = mJobQueue[num];
				workshopJob.RemoveJob();
				workshopJob.JobComplete();
				if (mJobQueue.Count >= before && num < mJobQueue.Count && mJobQueue[num] == workshopJob)
				{
					mJobQueue.RemoveAt(num);
				}
			}
			else
			{
				num++;
			}
		}
	}

	private bool AreComponentsAvailable()
	{
		if (mCurrentJob == null)
		{
			return false;
		}
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		int i = 0;
		while (i < mCurrentJob.RequiredComponents.Count)
		{
			uint num = 1u;
			JobComponent jobComponent;
			for (jobComponent = mCurrentJob.RequiredComponents[i++]; i < mCurrentJob.RequiredComponents.Count && jobComponent.ItemID == mCurrentJob.RequiredComponents[i].ItemID && jobComponent.MaterialID == mCurrentJob.RequiredComponents[i].MaterialID; i++)
			{
				num++;
			}
			if (!stockManager.AreItemsAvailable(mCurrentJob.Position, jobComponent.ItemID, num, jobComponent.MaterialID))
			{
				return false;
			}
		}
		return true;
	}

	public virtual void MoveJob(int jobIndex, bool moveUp)
	{
		if (jobIndex >= mJobQueue.Count || jobIndex < 0 || (moveUp && jobIndex == 0) || (!moveUp && jobIndex == mJobQueue.Count - 1))
		{
			return;
		}
		WorkshopJob item = mJobQueue[jobIndex];
		int num = (moveUp ? (jobIndex - 1) : (jobIndex + 1));
		mJobQueue.RemoveAt(jobIndex);
		mJobQueue.Insert(num, item);
		if (jobIndex == mCurrentJobIndex || num == mCurrentJobIndex)
		{
			if (mCurrentJob != null)
			{
				mCurrentJob.RemoveJob();
			}
			mCurrentJob = null;
			mCurrentJobIndex = -1;
		}
	}

	public virtual void MoveJobToTop(int jobIndex)
	{
		if (jobIndex < mJobQueue.Count && jobIndex >= 0 && jobIndex != 0)
		{
			WorkshopJob item = mJobQueue[jobIndex];
			mJobQueue.RemoveAt(jobIndex);
			mJobQueue.Insert(0, item);
			if (mCurrentJob != null)
			{
				mCurrentJob.RemoveJob();
				mCurrentJob = null;
				mCurrentJobIndex = -1;
			}
		}
	}

	public virtual void MoveRebuildAutomatonJob(int jobIndex, bool moveUp)
	{
		if (jobIndex >= mRebuildAutomatonJobQueue.Count || jobIndex < 0 || (moveUp && jobIndex == 0) || (!moveUp && jobIndex == mRebuildAutomatonJobQueue.Count - 1))
		{
			return;
		}
		RebuildAutomotonWorkshopJob item = mRebuildAutomatonJobQueue[jobIndex];
		int num = (moveUp ? (jobIndex - 1) : (jobIndex + 1));
		mRebuildAutomatonJobQueue.RemoveAt(jobIndex);
		mRebuildAutomatonJobQueue.Insert(num, item);
		if (jobIndex == mCurrentRebuildJobIndex || num == mCurrentRebuildJobIndex)
		{
			if (mCurrentJob != null)
			{
				mCurrentJob.RemoveJob();
			}
			mCurrentJob = null;
			mCurrentRebuildJobIndex = -1;
		}
	}

	public virtual void MoveRebuildAutomatonJobToTop(int jobIndex)
	{
		if (jobIndex < mRebuildAutomatonJobQueue.Count && jobIndex >= 0 && jobIndex != 0)
		{
			RebuildAutomotonWorkshopJob item = mRebuildAutomatonJobQueue[jobIndex];
			mRebuildAutomatonJobQueue.RemoveAt(jobIndex);
			mRebuildAutomatonJobQueue.Insert(0, item);
			if (mCurrentJob != null)
			{
				mCurrentJob.RemoveJob();
				mCurrentJob = null;
				mCurrentRebuildJobIndex = -1;
			}
		}
	}

	public virtual void CancelJob(int jobIndex)
	{
		if (jobIndex >= mJobQueue.Count)
		{
			return;
		}
		WorkshopJob workshopJob = mJobQueue[jobIndex];
		mJobQueue.RemoveAt(jobIndex);
		workshopJob.RemoveJob();
		if (jobIndex == mCurrentJobIndex)
		{
			if (mCurrentJob != null)
			{
				mCurrentJob.RemoveJob();
			}
			mCurrentJob = null;
			mCurrentJobIndex = -1;
		}
		else if (jobIndex < mCurrentJobIndex)
		{
			mCurrentJobIndex--;
		}
	}

	public virtual void CancelRebuildAutomatonJob(int jobIndex)
	{
		if (jobIndex >= mRebuildAutomatonJobQueue.Count)
		{
			return;
		}
		WorkshopJob workshopJob = mRebuildAutomatonJobQueue[jobIndex];
		mRebuildAutomatonJobQueue.RemoveAt(jobIndex);
		workshopJob.RemoveJob();
		if (jobIndex == mCurrentRebuildJobIndex)
		{
			if (mCurrentJob != null)
			{
				mCurrentJob.RemoveJob();
			}
			mCurrentJob = null;
			mCurrentRebuildJobIndex = -1;
		}
		else if (jobIndex < mCurrentRebuildJobIndex)
		{
			mCurrentRebuildJobIndex--;
		}
	}

	public virtual void CancelJob(WorkshopJob job)
	{
		for (int i = 0; i < mJobQueue.Count; i++)
		{
			if (mJobQueue[i] == job)
			{
				CancelJob(i);
				break;
			}
		}
	}

	public virtual void CancelRebuildAutomatonJob(RebuildAutomotonWorkshopJob job)
	{
		for (int i = 0; i < mRebuildAutomatonJobQueue.Count; i++)
		{
			if (mRebuildAutomatonJobQueue[i] == job)
			{
				CancelRebuildAutomatonJob(i);
				break;
			}
		}
	}

	public Vector3 NewItemPos()
	{
		WorkshopDef workshopDef = GnomanEmpire.Instance.GameDefs.WorkshopDef(mWorkshopID);
		CameraOrientation orientation = (CameraOrientation)((int)(4 - mOrientation) % 4);
		Vector3 vector = new Vector3(GnomanEmpire.Instance.Camera.RotateMapVector(workshopDef.StockPosition, orientation), 0f);
		return Position + vector;
	}

	public Vector3 CraftPos()
	{
		WorkshopDef workshopDef = GnomanEmpire.Instance.GameDefs.WorkshopDef(mWorkshopID);
		CameraOrientation orientation = (CameraOrientation)((int)(4 - mOrientation) % 4);
		return Position + new Vector3(GnomanEmpire.Instance.Camera.RotateMapVector(workshopDef.CraftPosition, orientation), 0f);
	}

	public Vector3 ComponentsPos()
	{
		WorkshopDef workshopDef = GnomanEmpire.Instance.GameDefs.WorkshopDef(mWorkshopID);
		CameraOrientation orientation = (CameraOrientation)((int)(4 - mOrientation) % 4);
		return Position + new Vector3(GnomanEmpire.Instance.Camera.RotateMapVector(workshopDef.ComponentsPosition, orientation), 0f);
	}

	public virtual float Efficiency()
	{
		WorkshopDef workshopDef = GnomanEmpire.Instance.GameDefs.WorkshopDef(mWorkshopID);
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(NewItemPos());
		return MathHelper.Clamp(1f - (float)cell.Objects.Count / (float)workshopDef.MaxCapacity, 0f, 1f);
	}

	public virtual bool IsCluttered()
	{
		return Efficiency() == 0f;
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
		Map map = GnomanEmpire.Instance.Map;
		Vector2 vector = GnomanEmpire.Instance.Camera.MapIndexToScreenCoords(position);
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Camera camera = GnomanEmpire.Instance.Camera;
		Vector2 vector2 = camera.RotateMapVector(new Vector2(position.X - Position.X, position.Y - Position.Y), mOrientation);
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		WorkshopDef workshopDef = gameDefs.WorkshopDef(mWorkshopID);
		ConstructionDef constructionDef = gameDefs.ConstructionDef(workshopDef.ConstructionID);
		Color color = SpriteDef.NoTintColor;
		Color color2 = FloorColor();
		if (IsCluttered() || Suspended)
		{
			color = new Color(0.75f, 0f, 0f, 1f);
		}
		if (mMouseHovered)
		{
			color = new Color(0f, 0f, 0.75f, 0.25f);
		}
		if (color != SpriteDef.NoTintColor)
		{
			color2 = new Color(new Vector4(color.ToVector3(), 0.25f));
		}
		SpriteDesc[] floorSprite = gameDefs.WorkshopSettings.FloorSprite;
		SpriteDesc[] array = floorSprite;
		foreach (SpriteDesc spriteDesc in array)
		{
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), vector, color2);
		}
		WorkshopTile[] tiles = workshopDef.Tiles;
		foreach (WorkshopTile workshopTile in tiles)
		{
			if (!(workshopTile.Position == vector2))
			{
				continue;
			}
			WorkshopTilePart[] tileParts = workshopTile.TileParts;
			foreach (WorkshopTilePart workshopTilePart in tileParts)
			{
				string materialID = mComponents[constructionDef.ComponentIndex(workshopTilePart.MaterialIndex)].MaterialID;
				string text = workshopTilePart.GetTileID(materialID);
				if (workshopTilePart.Orientation != CameraOrientation.Count)
				{
					text += GnomanEmpire.Instance.Camera.RotationSpriteSuffix((int)mOrientation + (int)workshopTilePart.Orientation);
				}
				Color color3 = GameEntity.Darken(SpriteDef.NoTintColor, Cell().LightLevel);
				if (workshopTilePart.MaterialIndex > -1)
				{
					color3 = gameDefs.MaterialDef(materialID).ConvertColor(Cell().LightLevel);
				}
				else
				{
					Color color4 = new Color((int)workshopTilePart.FixedMaterialColor.X, (int)workshopTilePart.FixedMaterialColor.Y, (int)workshopTilePart.FixedMaterialColor.Z, (int)workshopTilePart.FixedMaterialColor.W);
					color3 = GameEntity.Darken(color4, Cell().LightLevel);
				}
				entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(text), vector + workshopTilePart.Offset, color3);
			}
			break;
		}
		base.Draw(spriteBatch, position);
	}

	protected virtual Color FloorColor()
	{
		return (mCurrentJob == null || !mCurrentJob.Claimed) ? new Color(0.75f, 0.75f, 0f, 0.25f) : new Color(0f, 0.75f, 0f, 0.25f);
	}

	public override void OnSpawn()
	{
		GnomanEmpire.Instance.Fortress.TrackWorkshop(this);
		Map map = GnomanEmpire.Instance.Map;
		WorkshopDef workshopDef = GnomanEmpire.Instance.GameDefs.WorkshopDef(mWorkshopID);
		Rectangle rotatedRect = GnomanEmpire.Instance.Camera.GetRotatedRect(workshopDef.Bounds, mOrientation);
		for (int i = rotatedRect.Left; i <= rotatedRect.Right; i++)
		{
			for (int j = rotatedRect.Top; j <= rotatedRect.Bottom; j++)
			{
				map.GetCell((int)Position.Z, (int)Position.Y + i, (int)Position.X + j).SetInWall(this);
			}
		}
	}

	public override void OnDelete()
	{
		if (mCurrentJob != null)
		{
			mCurrentJob.RemoveJob();
		}
		mCurrentJob = null;
		mCurrentJobIndex = -1;
		mCurrentRebuildJobIndex = -1;
		GnomanEmpire.Instance.Fortress.StopTrackingWorkshop(this);
		Map map = GnomanEmpire.Instance.Map;
		WorkshopDef workshopDef = GnomanEmpire.Instance.GameDefs.WorkshopDef(mWorkshopID);
		Rectangle rotatedRect = GnomanEmpire.Instance.Camera.GetRotatedRect(workshopDef.Bounds, mOrientation);
		for (int i = rotatedRect.Left; i <= rotatedRect.Right; i++)
		{
			for (int j = rotatedRect.Top; j <= rotatedRect.Bottom; j++)
			{
				map.GetCell((int)Position.Z, (int)Position.Y + i, (int)Position.X + j).SetInWall(null);
			}
		}
	}

	public virtual void Deconstruct()
	{
		if (!IsValid())
		{
			return;
		}
		int loopGuard = 0;
		while (mJobQueue.Count > 0)
		{
			if (++loopGuard > 4096)
			{
				FreezeWatchdog.BoundHit("Workshop.Deconstruct", loopGuard, "remaining=" + mJobQueue.Count);
				mJobQueue.Clear();
				break;
			}
			int before = mJobQueue.Count;
			WorkshopJob workshopJob = mJobQueue[0];
			workshopJob.RemoveJob();
			workshopJob.JobComplete();
			if (mJobQueue.Count >= before && mJobQueue.Count > 0 && mJobQueue[0] == workshopJob)
			{
				mJobQueue.RemoveAt(0);
			}
		}
		GnomanEmpire.Instance.EntityManager.DeleteEntity(this);
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		foreach (Item mComponent in mComponents)
		{
			mComponent.Parent = null;
			mComponent.MoveTo(Position);
			fortress.AddItem(mComponent);
		}
	}

	public virtual uint Value()
	{
		float num = 0f;
		foreach (Item mComponent in mComponents)
		{
			num += (float)mComponent.Value();
		}
		return (uint)(num * GnomanEmpire.Instance.GameDefs.WorkshopDef(mWorkshopID).Value + 0.5f);
	}

	protected virtual void RemoveJob()
	{
		if (mCurrentJob != null)
		{
			mCurrentJob.RemoveJob();
		}
		mCurrentJob = null;
		mCurrentJobIndex = -1;
		mCurrentRebuildJobIndex = -1;
	}

	private void Suspend(bool suspend)
	{
		if (suspend && !mSuspended)
		{
			RemoveJob();
		}
		mSuspended = suspend;
	}

	public void SetWorker(Character owner)
	{
		if (mWorker != null)
		{
			mWorker.RemoveWorkshop(this);
		}
		mWorker = owner;
		if (mWorker != null)
		{
			owner.AddWorkshop(this);
		}
	}

	public virtual bool IsActiveJob(Job job)
	{
		return mCurrentJob == job && job != null;
	}
}
