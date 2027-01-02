using System;
using System.Collections.Generic;
using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class Job
{
	protected JobType mType;

	protected Vector3 mPosition;

	protected bool mAdjacent;

	protected bool mAdjacentComponents;

	protected float mDifficulty;

	protected float mProgression;

	protected string mSkillUsed;

	protected CharacterAttributeType mAttributeUsed;

	protected int mRequiredSkillLevel;

	protected JobData mData;

	protected Character mClaimedBy;

	protected List<JobComponent> mRequiredComponents;

	protected int mNextComponent;

	protected List<Item> mClaimedComponents;

	protected string mRequiredTool;

	protected Character mRequiredCharacter;

	private WorkshopJob mChildJob;

	protected bool mAutoQueueCraftJobs;

	protected StorageContainer mWheelbarrow;

	protected SFXEvent mSFX;

	protected bool mSuspended;

	public JobType Type => mType;

	public virtual Vector3 Position => mPosition;

	public virtual bool Adjacent => mAdjacent;

	public virtual bool AdjacentComponents
	{
		get
		{
			return mAdjacentComponents;
		}
		set
		{
			mAdjacentComponents = value;
		}
	}

	public float Difficulty => mDifficulty;

	public float Progression => mProgression;

	public string SkillUsed => mSkillUsed;

	public CharacterAttributeType AttributeUsed => mAttributeUsed;

	public int RequiredSkillLevel => mRequiredSkillLevel;

	public JobData Data
	{
		get
		{
			return mData;
		}
		set
		{
			mData = value;
		}
	}

	public bool Claimed => mClaimedBy != null;

	public Character ClaimedBy => mClaimedBy;

	public virtual Vector3 ComponentPosition => mPosition;

	public List<JobComponent> RequiredComponents
	{
		get
		{
			return mRequiredComponents;
		}
		set
		{
			mRequiredComponents = value;
		}
	}

	public List<Item> ClaimedComponents
	{
		get
		{
			return mClaimedComponents;
		}
		set
		{
			mClaimedComponents = value;
		}
	}

	public string ToolID => mRequiredTool;

	public Character RequiredCharacter => mRequiredCharacter;

	public bool AutoQueueCraftJobs
	{
		get
		{
			return mAutoQueueCraftJobs;
		}
		set
		{
			SetAutoQueue(value);
		}
	}

	public virtual bool CancelWhenSleeping => true;

	public virtual StorageContainer Wheelbarrow => mWheelbarrow;

	protected Job(JobType type, Vector3 position, bool adjacent, float difficulty)
	{
		mType = type;
		JobSettings jobSettings = GnomanEmpire.Instance.GameDefs.JobSettings;
		JobSetting jobSetting = jobSettings.GetJobSetting(mType);
		mPosition = position;
		mAdjacent = adjacent;
		mAdjacentComponents = false;
		mDifficulty = difficulty;
		mProgression = 0f;
		mSkillUsed = ((jobSetting == null) ? jobSettings.DefaultJobSkillID : jobSetting.SkillID);
		mRequiredSkillLevel = jobSetting.RequiredSkillLevel;
		mAttributeUsed = CharacterAttributeType.Count;
		mData = null;
		mClaimedBy = null;
		mRequiredComponents = new List<JobComponent>();
		mClaimedComponents = new List<Item>();
		mNextComponent = 0;
		mRequiredTool = ((jobSetting == null) ? "ITEMID_NONE" : jobSetting.RequiredToolItemID);
		mRequiredCharacter = null;
		mChildJob = null;
		mAutoQueueCraftJobs = GnomanEmpire.Instance.Settings.AutoGenerateJobs;
		mWheelbarrow = null;
		mSuspended = false;
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(position);
		if (cell.ProposedJob != null)
		{
			cell.ProposedJob.RemoveJob();
		}
		cell.ProposedJob = this;
	}

	protected Job(JobType type, Vector3 position, bool adjacent, float difficulty, JobData data, bool setInCell = true)
	{
		mType = type;
		JobSettings jobSettings = GnomanEmpire.Instance.GameDefs.JobSettings;
		JobSetting jobSetting = jobSettings.GetJobSetting(mType);
		mPosition = position;
		mAdjacent = adjacent;
		mAdjacentComponents = false;
		mDifficulty = difficulty;
		mProgression = 0f;
		mSkillUsed = ((jobSetting == null) ? jobSettings.DefaultJobSkillID : jobSetting.SkillID);
		mRequiredSkillLevel = jobSetting?.RequiredSkillLevel ?? 1;
		mAttributeUsed = CharacterAttributeType.Count;
		mData = data;
		mClaimedBy = null;
		mRequiredComponents = new List<JobComponent>();
		mClaimedComponents = new List<Item>();
		mNextComponent = 0;
		mRequiredTool = ((jobSetting == null) ? "ITEMID_NONE" : jobSetting.RequiredToolItemID);
		mRequiredCharacter = null;
		mChildJob = null;
		mAutoQueueCraftJobs = GnomanEmpire.Instance.Settings.AutoGenerateJobs;
		mWheelbarrow = null;
		mSuspended = false;
		if (setInCell)
		{
			MapCell cell = GnomanEmpire.Instance.Map.GetCell(position);
			if (cell.ProposedJob != null)
			{
				cell.ProposedJob.RemoveJob();
			}
			cell.ProposedJob = this;
		}
	}

	protected Job(BinaryReader reader)
	{
		mType = (JobType)reader.ReadInt32();
		mPosition = new Vector3(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
		mAdjacent = reader.ReadBoolean();
		mAdjacentComponents = reader.ReadBoolean();
		mDifficulty = reader.ReadSingle();
		mProgression = reader.ReadSingle();
		if (GnomanEmpire.Instance.LoadingSaveVersion < 81)
		{
			mSkillUsed = ((CharacterSkillType)reader.ReadInt32()).ToString();
		}
		else
		{
			mSkillUsed = reader.ReadString();
		}
		mAttributeUsed = (CharacterAttributeType)reader.ReadInt32();
		mRequiredSkillLevel = reader.ReadInt32();
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		mClaimedBy = entityManager.Entity(reader.ReadUInt32()) as Character;
		int num = reader.ReadInt32();
		mRequiredComponents = new List<JobComponent>(num);
		for (int i = 0; i < num; i++)
		{
			mRequiredComponents.Add(new JobComponent(reader));
		}
		num = reader.ReadInt32();
		mClaimedComponents = new List<Item>(num);
		for (int i = 0; i < num; i++)
		{
			if (entityManager.Entity(reader.ReadUInt32()) is Item item)
			{
				mClaimedComponents.Add(item);
			}
		}
		mNextComponent = reader.ReadInt32();
		if (GnomanEmpire.Instance.LoadingSaveVersion < 74)
		{
			mRequiredTool = Item.ConvertItemID(reader.ReadInt32());
		}
		else
		{
			mRequiredTool = reader.ReadString();
		}
		mRequiredCharacter = entityManager.Entity(reader.ReadUInt32()) as Character;
		if (GnomanEmpire.Instance.LoadingSaveVersion < 74)
		{
			reader.ReadInt32();
		}
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(mPosition);
		if (cell.ProposedJob == null)
		{
			cell.ProposedJob = this;
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 29)
		{
			mAutoQueueCraftJobs = reader.ReadBoolean();
		}
		else
		{
			mAutoQueueCraftJobs = GnomanEmpire.Instance.Settings.AutoGenerateJobs;
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 28)
		{
			uint num2 = reader.ReadUInt32();
			if (num2 != uint.MaxValue)
			{
				int num3 = reader.ReadInt32();
				Workshop workshop = GnomanEmpire.Instance.EntityManager.Entity(num2) as Workshop;
				if (num3 > -1 && num3 < workshop.JobQueue.Count)
				{
					mChildJob = workshop.JobQueue[num3];
				}
				else
				{
					Console.WriteLine("Invalid mChildJob index");
				}
			}
		}
		else
		{
			mChildJob = null;
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 38)
		{
			mWheelbarrow = entityManager.Entity(reader.ReadUInt32()) as StorageContainer;
		}
		else
		{
			mWheelbarrow = null;
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 89)
		{
			mSuspended = reader.ReadBoolean();
		}
		else
		{
			mSuspended = false;
		}
		if (mDifficulty == 0f)
		{
			mDifficulty = 1f;
		}
		if (float.IsNaN(mProgression))
		{
			mProgression = mDifficulty;
		}
	}

	public virtual void Serialize(BinaryWriter writer)
	{
		writer.Write((int)mType);
		writer.Write((int)mPosition.X);
		writer.Write((int)mPosition.Y);
		writer.Write((int)mPosition.Z);
		writer.Write(mAdjacent);
		writer.Write(mAdjacentComponents);
		writer.Write(mDifficulty);
		writer.Write(mProgression);
		writer.Write(mSkillUsed);
		writer.Write((int)mAttributeUsed);
		writer.Write(mRequiredSkillLevel);
		if (mClaimedBy == null)
		{
			writer.Write(uint.MaxValue);
		}
		else
		{
			writer.Write(mClaimedBy.ID);
		}
		writer.Write(mRequiredComponents.Count);
		foreach (JobComponent mRequiredComponent in mRequiredComponents)
		{
			mRequiredComponent.Serialize(writer);
		}
		writer.Write(mClaimedComponents.Count);
		foreach (Item mClaimedComponent in mClaimedComponents)
		{
			writer.Write(mClaimedComponent.ID);
		}
		writer.Write(mNextComponent);
		writer.Write(mRequiredTool);
		if (mRequiredCharacter == null)
		{
			writer.Write(uint.MaxValue);
		}
		else
		{
			writer.Write(mRequiredCharacter.ID);
		}
		writer.Write(mAutoQueueCraftJobs);
		if (mChildJob != null)
		{
			Workshop workshop = GnomanEmpire.Instance.EntityManager.Entity(mChildJob.Workshop) as Workshop;
			writer.Write(mChildJob.Workshop);
			writer.Write(workshop.JobQueue.IndexOf(mChildJob));
		}
		else
		{
			writer.Write(uint.MaxValue);
		}
		if (mWheelbarrow == null)
		{
			writer.Write(uint.MaxValue);
		}
		else
		{
			writer.Write(mWheelbarrow.ID);
		}
		writer.Write(mSuspended);
	}

	public virtual void Validate()
	{
	}

	public virtual void Claim(Character character)
	{
		mClaimedBy = character;
		ClaimAllComponents();
	}

	protected virtual void TryToClaimWheelBarrow()
	{
		if (mRequiredComponents.Count <= 1 || mClaimedBy == null)
		{
			return;
		}
		ItemSettings itemSettings = GnomanEmpire.Instance.GameDefs.ItemSettings;
		HashSet<string> transportContainers = itemSettings.TransportContainers;
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		foreach (string item in transportContainers)
		{
			StorageDef storageDef = gameDefs.StorageDef(itemSettings.ItemIDToStorageID(item));
			bool flag = false;
			foreach (JobComponent mRequiredComponent in mRequiredComponents)
			{
				if (!storageDef.AllowedItems.IsItemAllowed(mRequiredComponent.ItemID))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				mWheelbarrow = stockManager.FindClosestItem(mClaimedBy.Position, item, "MATERIALID_NONE") as StorageContainer;
				if (mWheelbarrow != null)
				{
					mWheelbarrow.Claim(mClaimedBy);
					break;
				}
			}
		}
	}

	protected virtual void AbandonWheelBarrow()
	{
		if (mWheelbarrow != null)
		{
			if (mClaimedBy != null)
			{
				mClaimedBy.DropItem(mWheelbarrow);
			}
			mWheelbarrow.Abandon();
			mWheelbarrow.DropAllItems();
			mWheelbarrow = null;
		}
	}

	protected virtual void ClaimAllComponents()
	{
		if (mClaimedBy == null || mClaimedComponents.Count > 0)
		{
			return;
		}
		Vector3 pos = (AdjacentComponents ? mClaimedBy.Position : ComponentPosition);
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		int i = 0;
		while (i < mRequiredComponents.Count)
		{
			uint num = 1u;
			JobComponent jobComponent;
			for (jobComponent = mRequiredComponents[i++]; i < mRequiredComponents.Count && jobComponent.ItemID == mRequiredComponents[i].ItemID && jobComponent.MaterialID == mRequiredComponents[i].MaterialID; i++)
			{
				num++;
			}
			List<Item> list = GnomanEmpire.Instance.Fortress.StockManager.FindClosestItems(pos, jobComponent.ItemID, num, jobComponent.MaterialID);
			if (list.Count < num)
			{
				ClearClaimedComponents();
				break;
			}
			foreach (Item item in list)
			{
				item.Claim(mClaimedBy);
				mClaimedComponents.Add(item);
			}
		}
	}

	public virtual bool Progress(Character character, float dt)
	{
		UpdateSFX();
		dt *= 5f * character.SkillModifier(mSkillUsed) * character.AttributeLevel(mAttributeUsed) / mDifficulty;
		mProgression += dt;
		return mProgression > mDifficulty;
	}

	public virtual void Complete(Character character)
	{
		mSFX?.Stop();
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(Position);
		if (cell.ProposedJob == this)
		{
			cell.ProposedJob = null;
		}
	}

	public virtual void Cancel()
	{
		if (mClaimedBy != null && mClaimedBy.Job == this)
		{
			mClaimedBy.JobIsCanceling();
		}
		AbandonWheelBarrow();
		mClaimedBy = null;
		mNextComponent = 0;
		ClearClaimedComponents();
		if (mSFX != null)
		{
			mSFX.Paused = true;
		}
	}

	public virtual void Clear()
	{
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(Position);
		if (cell.ProposedJob == this)
		{
			cell.ProposedJob = null;
		}
		Cancel();
	}

	public virtual void RemoveJob()
	{
		if (mClaimedBy != null)
		{
			mClaimedBy.KillJob();
		}
		if (mChildJob != null)
		{
			mChildJob.RemoveJob();
		}
		GnomanEmpire.Instance.Fortress.JobBoard.RemoveJob(this);
	}

	public virtual void CancelCheck()
	{
		if (IsSuspended())
		{
			GnomanEmpire.Instance.Fortress.JobBoard.CancelJob(this);
		}
	}

	public virtual void ClearClaimedComponents()
	{
		AbandonWheelBarrow();
		foreach (Item mClaimedComponent in mClaimedComponents)
		{
			mClaimedComponent.Abandon();
		}
		if (mRequiredCharacter != null)
		{
			mRequiredCharacter.Abandon();
		}
		mClaimedComponents.Clear();
	}

	public virtual Item NextComponent()
	{
		foreach (Item mClaimedComponent in mClaimedComponents)
		{
			if (!ComponentInPosition(mClaimedComponent) && !ComponentInWheelbarrow(mClaimedComponent))
			{
				return mClaimedComponent;
			}
		}
		return null;
	}

	public virtual Item NextComponentToDrop()
	{
		foreach (Item mClaimedComponent in mClaimedComponents)
		{
			if (!ComponentInPosition(mClaimedComponent))
			{
				return mClaimedComponent;
			}
		}
		return null;
	}

	public JobComponent NextJobComponent()
	{
		if (mNextComponent >= mRequiredComponents.Count)
		{
			return null;
		}
		return mRequiredComponents[mNextComponent];
	}

	public virtual void PickingUpComponent(Item item)
	{
	}

	public virtual void ClaimNextComponent()
	{
		if (mClaimedBy != null)
		{
		}
	}

	protected virtual bool ComponentInPosition(Item item)
	{
		if (item.Position != ComponentPosition && (!AdjacentComponents || !Pathfinder.IsAdjacent(item.Position, ComponentPosition)))
		{
			return false;
		}
		if (item.Parent != null)
		{
			if (item.Parent is ResourcePile)
			{
				return true;
			}
			return false;
		}
		if (mWheelbarrow != null && mWheelbarrow.ContainedResources.Contains(item))
		{
			return false;
		}
		return !mClaimedBy.HasItem(item);
	}

	protected virtual bool ComponentInWheelbarrow(Item item)
	{
		if (mWheelbarrow == null)
		{
			return false;
		}
		return mClaimedBy.HasItem(mWheelbarrow) && mWheelbarrow.ContainedResources.Contains(item);
	}

	public virtual bool ComponentGathered(Item item)
	{
		if (mNextComponent >= mRequiredComponents.Count)
		{
			return false;
		}
		if (item.Position != ComponentPosition && (!AdjacentComponents || !Pathfinder.IsAdjacent(item.Position, ComponentPosition)))
		{
			return false;
		}
		if (NextComponent() == item)
		{
			mNextComponent++;
			return true;
		}
		return false;
	}

	public virtual bool AreComponentsGathered()
	{
		foreach (Item mClaimedComponent in mClaimedComponents)
		{
			if (!ComponentInPosition(mClaimedComponent))
			{
				return false;
			}
		}
		return true;
	}

	protected virtual void SetNextComponent(Item item)
	{
		if (item != null)
		{
			mClaimedComponents.Add(item);
		}
	}

	public virtual bool ToolRequired()
	{
		return mRequiredTool != "ITEMID_NONE";
	}

	public virtual Item FindTool()
	{
		if (!ToolRequired())
		{
			return null;
		}
		return GnomanEmpire.Instance.Fortress.StockManager.FindClosestItem(Position, mRequiredTool, "MATERIALID_NONE");
	}

	public virtual bool CanReach(Character character)
	{
		return character.CanReach(Position, mAdjacent);
	}

	public virtual bool PathTo(Character character)
	{
		return character.PathTo(Position, mAdjacent);
	}

	public virtual bool AtSite(Vector3 position)
	{
		if (mAdjacent)
		{
			return Pathfinder.IsAdjacent(position, Position);
		}
		return position == Position;
	}

	public virtual bool IsSuspended()
	{
		return mSuspended;
	}

	public virtual void Suspend(bool suspend)
	{
		mSuspended = suspend;
		CancelCheck();
	}

	public virtual void ToggleSuspend()
	{
		Suspend(!mSuspended);
	}

	public virtual bool AllComponentsExist(Character character)
	{
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		int i = 0;
		while (i < mRequiredComponents.Count)
		{
			uint num = 1u;
			JobComponent jobComponent;
			for (jobComponent = mRequiredComponents[i++]; i < mRequiredComponents.Count && jobComponent.ItemID == mRequiredComponents[i].ItemID && jobComponent.MaterialID == mRequiredComponents[i].MaterialID; i++)
			{
				num++;
			}
			if (stockManager.AreItemsAvailable(character.Position, jobComponent.ItemID, num, jobComponent.MaterialID))
			{
				continue;
			}
			Vector3 position = (mAdjacent ? character.Position : Position);
			if (mChildJob == null && mAutoQueueCraftJobs)
			{
				mChildJob = GnomanEmpire.Instance.Fortress.GenerateWorkshopJob(position, jobComponent.ItemID, jobComponent.MaterialID);
				if (mChildJob != null)
				{
					mChildJob.AutoQueue = true;
					mChildJob.SetJobParent(this);
				}
			}
			return false;
		}
		if (mChildJob != null)
		{
			mChildJob.RemoveJob();
			ChildJobComplete();
		}
		return true;
	}

	public void ChildJobComplete()
	{
		mChildJob = null;
	}

	protected virtual void SetAutoQueue(bool autoQueue)
	{
		if (autoQueue != mAutoQueueCraftJobs)
		{
			mAutoQueueCraftJobs = autoQueue;
			if (!mAutoQueueCraftJobs && mChildJob != null)
			{
				mChildJob.RemoveJob();
				ChildJobComplete();
			}
		}
	}

	protected void IncreaseSkills(Character character)
	{
		JobSetting jobSetting = GnomanEmpire.Instance.GameDefs.JobSettings.GetJobSetting(mType);
		float num = jobSetting?.SkillIncreaseScale ?? 0.3f;
		character.IncreaseSkill(mSkillUsed, num * mDifficulty);
		if (jobSetting == null)
		{
			return;
		}
		foreach (ScaledSkill additionalSkillID in jobSetting.AdditionalSkillIDs)
		{
			character.IncreaseSkill(additionalSkillID.SkillID, additionalSkillID.SkillIncreaseScale * mDifficulty);
		}
	}

	protected void UpdateSFX()
	{
		if (mSFX != null)
		{
			mSFX.Update();
			if (GnomanEmpire.Instance.World.Paused.Value)
			{
				mSFX.Paused = true;
			}
			else if (mSFX.Paused)
			{
				mSFX.Paused = false;
			}
		}
	}

	public virtual void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Vector2 pos = GnomanEmpire.Instance.Camera.MapIndexToScreenCoords(position);
		Color color = new Color(0.75f, 0.75f, 0f, 0.5f);
		if (Claimed)
		{
			color = new Color(0f, 0.75f, 0f, 0.5f);
		}
		else if (IsSuspended())
		{
			color = new Color(0.75f, 0f, 0f, 0.5f);
		}
		JobSettings jobSettings = gameDefs.JobSettings;
		SpriteDesc[] array = jobSettings.DefaultJobSprite;
		JobSetting jobSetting = jobSettings.GetJobSetting(mType);
		if (jobSetting != null)
		{
			array = jobSetting.Sprites;
		}
		SpriteDesc[] array2 = array;
		foreach (SpriteDesc spriteDesc in array2)
		{
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, color);
		}
	}

	public virtual void ShowUI()
	{
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new ViewJobUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}

	public virtual string JobName()
	{
		switch (mType)
		{
		case JobType.Mine:
			return "Mine Wall";
		case JobType.MineStairsUp:
			return "Mine Stairs Up";
		case JobType.MineRampUp:
			return "Mine Ramp Up";
		case JobType.DigHole:
			return "Dig Hole";
		case JobType.DigRampDown:
			return "Dig Ramp Down";
		case JobType.DigStairsDown:
			return "Dig Stairs Down";
		case JobType.RemoveFloor:
			return "Remove Floor";
		case JobType.RemoveRamp:
			return "Flatten Ramp";
		case JobType.BuildWall:
			return "Build Wall";
		case JobType.BuildFloor:
			return "Build Floor";
		case JobType.BuildStairsUp:
			return "Build Stairs Up";
		case JobType.BuildStairsDown:
			return "Build Stairs Down";
		case JobType.BuildRampUp:
		case JobType.BuildRampDown:
			return "Build Ramp";
		case JobType.BuildDoor:
			return "Build Door";
		case JobType.BuildWell:
			return "Build Well";
		case JobType.BuildConstruction:
			return "Build Construction";
		case JobType.Deconstruct:
			return "Deconstruct";
		case JobType.StockItem:
			return "Stock item";
		case JobType.TradeItem:
			return "Move item to market stall";
		case JobType.BuildWorkshop:
			return "Build Workshop";
		case JobType.CraftItem:
			return "Craft Item";
		case JobType.Butcher:
		case JobType.ButcherLiveAnimal:
			return "Butcher";
		case JobType.Tinker:
			return "Tinker";
		case JobType.TurnCrank:
			return "Turn Hand Crank";
		case JobType.ToggleEngine:
			return "Toggle Steam Engine";
		case JobType.Refuel:
			return "Refuel Engine";
		case JobType.FlipLever:
			return "Flip Lever";
		case JobType.ReversePressurePlate:
			return "Adjust Pressure Plate";
		case JobType.ResetTrap:
			return "Reset Trap";
		case JobType.FellTree:
			return "Fell Tree";
		case JobType.CutClipping:
			return "Take Clipping";
		case JobType.PlantTree:
			return "Plant Tree";
		case JobType.CreateFarm:
			return "Create Farm";
		case JobType.TillSoil:
			return "Till Soil";
		case JobType.PlantSeed:
			return "Plant Seed";
		case JobType.CreatePasture:
			return "Create Pasture";
		case JobType.PastureAnimal:
			return "Pasture Animal";
		case JobType.FarmAnimal:
			return "Tend Animal";
		case JobType.Forage:
			return "Forage";
		case JobType.DefendOrder:
			return "Defend";
		case JobType.AttackOrder:
			return "Attack";
		case JobType.BuildContainer:
			return "Build Construction";
		case JobType.BuildFurniture:
			return "Build Construction";
		case JobType.BuildContainers:
			return "Build Construction";
		case JobType.BuildWorkshops:
			return "Build Workshop";
		case JobType.BuildMechanism:
			return "Build Mechanism";
		case JobType.BuildMechanisms:
			return "Build Mechanism";
		case JobType.ReplaceWall:
			return "Replace Wall";
		case JobType.ReplaceFloor:
			return "Replace Floor";
		case JobType.TrainOrder:
			return "Train";
		case JobType.HealPatientJob:
			return "Heal Patient";
		case JobType.FeedPatientJob:
			return "Feed Patient";
		case JobType.MakeCocoon:
			return "";
		case JobType.CreateGrove:
			return "Create Grove";
		case JobType.SmeltItem:
			return "Smelt Item";
		case JobType.FillHole:
			return "Fill Hole";
		case JobType.BuildTrough:
			return "Build Trough";
		case JobType.FillTrough:
			return "Fill Trough";
		case JobType.StockMultiple:
			return "Stock items";
		case JobType.CleanFloor:
			return "Clean Floor";
		case JobType.Prospect:
			return "Prospect";
		case JobType.SoundAlarm:
			return "Sound Alarm";
		case JobType.ForeignTrade:
			return "Foreign Trade";
		case JobType.BuildScaffolding:
			return "Build Scaffolding";
		case JobType.StockResourcePile:
		case JobType.StockResource:
			return "Stock items";
		case JobType.InstallLimb:
			return "Attach Prosthetic Limb";
		case JobType.RemoveLimb:
			return "Remove Prosthetic Limb";
		case JobType.RefuelAutomaton:
			return "Refuel automaton";
		case JobType.RepairAutomaton:
			return "Repair automaton";
		case JobType.DisassembleAutomaton:
			return "Disassemble Automaton";
		case JobType.RebuildAutomaton:
			return "Rebuild Automaton";
		default:
			return "";
		}
	}

	public virtual string JobActionName()
	{
		switch (mType)
		{
		case JobType.Mine:
			return "Mining";
		case JobType.MineStairsUp:
			return "Mining stairs up";
		case JobType.MineRampUp:
			return "Mining ramp up";
		case JobType.DigHole:
			return "Digging hole";
		case JobType.DigRampDown:
			return "Digging ramp down";
		case JobType.DigStairsDown:
			return "Digging stairs down";
		case JobType.RemoveFloor:
			return "Removing floor";
		case JobType.RemoveRamp:
			return "Flattening ramp";
		case JobType.BuildWall:
			return "Building wall";
		case JobType.BuildFloor:
			return "Building floor";
		case JobType.BuildStairsUp:
		case JobType.BuildStairsDown:
			return "Building stairs";
		case JobType.BuildRampUp:
		case JobType.BuildRampDown:
			return "Building ramp";
		case JobType.BuildDoor:
			return "Building door";
		case JobType.BuildWell:
			return "Building well";
		case JobType.BuildConstruction:
			return "Building construction";
		case JobType.Deconstruct:
			return "Taking down construction";
		case JobType.StockItem:
			return "Stocking item";
		case JobType.TradeItem:
			return "Moving item to market stall";
		case JobType.BuildWorkshop:
			return "Building workshop";
		case JobType.CraftItem:
			return "Crafting item";
		case JobType.Butcher:
		case JobType.ButcherLiveAnimal:
			return "Butchering";
		case JobType.Tinker:
			return "Tinkering";
		case JobType.TurnCrank:
			return "Turning hand crank";
		case JobType.ToggleEngine:
			return "Toggling steam engine";
		case JobType.Refuel:
			return "Refueling engine";
		case JobType.FlipLever:
			return "Flipping lever";
		case JobType.ReversePressurePlate:
			return "Adjusting pressure plate";
		case JobType.ResetTrap:
			return "Resetting trap";
		case JobType.FellTree:
			return "Chopping tree";
		case JobType.CutClipping:
			return "Clipping tree";
		case JobType.PlantTree:
			return "Planting tree";
		case JobType.CreateFarm:
			return "Creating farm";
		case JobType.TillSoil:
			return "Tilling soil";
		case JobType.PlantSeed:
			return "Planting seed";
		case JobType.CreatePasture:
			return "Creating pasture";
		case JobType.PastureAnimal:
			return "Pasturing animal";
		case JobType.FarmAnimal:
			return "Tending animal";
		case JobType.Forage:
			return "Foraging";
		case JobType.DefendOrder:
			return "On Duty";
		case JobType.AttackOrder:
			return "Attacking";
		case JobType.BuildContainer:
			return "Building Construction";
		case JobType.BuildFurniture:
			return "Building Construction";
		case JobType.BuildContainers:
			return "Building Construction";
		case JobType.BuildWorkshops:
			return "Building Workshop";
		case JobType.BuildMechanism:
			return "Building Mechanism";
		case JobType.BuildMechanisms:
			return "Building Mechanism";
		case JobType.ReplaceWall:
			return "Replacing Wall";
		case JobType.ReplaceFloor:
			return "Replacing Floor";
		case JobType.TrainOrder:
			return "Training";
		case JobType.HealPatientJob:
			return "Healing Patient";
		case JobType.FeedPatientJob:
			return "Feeding Patient";
		case JobType.MakeCocoon:
			return "";
		case JobType.CreateGrove:
			return "Creating Grove";
		case JobType.SmeltItem:
			return "Smelting Item";
		case JobType.FillHole:
			return "Filling Hole";
		case JobType.BuildTrough:
			return "Building Trough";
		case JobType.FillTrough:
			return "Filling Trough";
		case JobType.StockMultiple:
			return "Stocking items";
		case JobType.CleanFloor:
			return "Cleaning Floor";
		case JobType.Prospect:
			return "Prospecting";
		case JobType.SoundAlarm:
			return "Sounding Alarm";
		case JobType.ForeignTrade:
			return "Trading";
		case JobType.BuildScaffolding:
			return "Building Scaffolding";
		case JobType.StockResourcePile:
		case JobType.StockResource:
			return "Stocking items";
		case JobType.InstallLimb:
			return "Attaching Prosthetic Limb";
		case JobType.RemoveLimb:
			return "Removing Prosthetic Limb";
		case JobType.RefuelAutomaton:
			return "Refueling automaton";
		case JobType.RepairAutomaton:
			return "Repairing automaton";
		case JobType.DisassembleAutomaton:
			return "Disassembling Automaton";
		case JobType.RebuildAutomaton:
			return "Rebuilding Automaton";
		default:
			return "";
		}
	}
}
