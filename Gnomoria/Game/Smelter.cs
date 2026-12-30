using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class Smelter : Workshop
{
	private int mCurrentJobIndex;

	private SmeltItemJob mSmeltJob;

	private bool mAutoSmeltWornItems;

	public bool AutoSmeltWornItems
	{
		get
		{
			return mAutoSmeltWornItems;
		}
		set
		{
			mAutoSmeltWornItems = value;
		}
	}

	public Smelter(Vector3 pos, List<Item> components)
		: base(pos, GnomanEmpire.Instance.GameDefs.WorkshopSettings.SmelterID, components)
	{
		mCurrentJobIndex = -1;
		mSmeltJob = null;
		mAutoSmeltWornItems = false;
	}

	public Smelter(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		mCurrentJobIndex = reader.ReadInt32();
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 64)
		{
			mAutoSmeltWornItems = reader.ReadBoolean();
		}
		else
		{
			mAutoSmeltWornItems = false;
		}
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(CraftPos());
		mSmeltJob = cell.ProposedJob as SmeltItemJob;
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mCurrentJobIndex);
		writer.Write(mAutoSmeltWornItems);
	}

	public override int TypeID()
	{
		return 42;
	}

	public override void ShowBuildMenu()
	{
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new SmelterUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}

	protected override Color FloorColor()
	{
		return (mSmeltJob == null || !mSmeltJob.Claimed) ? new Color(0.75f, 0.75f, 0f, 0.25f) : new Color(0f, 0.75f, 0f, 0.25f);
	}

	public override Job GetJob(Character character)
	{
		if (IsCluttered() || base.Suspended)
		{
			return null;
		}
		if (mSmeltJob != null)
		{
			if (mSmeltJob.Claimed)
			{
				return null;
			}
			if (AreComponentsAvailable())
			{
				return mSmeltJob;
			}
			mSmeltJob.RemoveJob();
			mSmeltJob = null;
			mCurrentJobIndex = -1;
		}
		if (CraftPos() == Position)
		{
			MapCell mapCell = Cell();
			if (mapCell.ProposedJob != null && !(mapCell.ProposedJob is SmeltItemJob))
			{
				return null;
			}
		}
		for (int i = 0; i < base.JobQueue.Count; i++)
		{
			WorkshopJob workshopJob = base.JobQueue[i];
			if (workshopJob.CraftTo != 0)
			{
				string materialID = workshopJob.MaterialIDs[0];
				if (workshopJob.CraftableItem.ConversionMaterial != "MATERIALID_NONE")
				{
					materialID = workshopJob.CraftableItem.ConversionMaterial;
				}
				StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
				int num = 0;
				for (ItemQuality itemQuality = ((!workshopJob.AtMostQuality) ? workshopJob.Quality : ItemQuality.Poor); itemQuality <= workshopJob.Quality; itemQuality++)
				{
					num += stockManager.QuantityInStock(workshopJob.CraftableItem.ItemID, materialID, itemQuality);
				}
				if (num > workshopJob.CraftTo)
				{
					CreateJob(workshopJob);
				}
			}
			else
			{
				CreateJob(workshopJob);
			}
			if (mSmeltJob != null)
			{
				mCurrentJobIndex = i;
				return mSmeltJob;
			}
		}
		if (mAutoSmeltWornItems)
		{
			Job job = FindWornItems();
			if (job != null)
			{
				if (character.Mind.IsSkillAllowed(job.SkillUsed) && job.PathTo(character))
				{
					return job;
				}
				job.RemoveJob();
				mSmeltJob = null;
			}
		}
		return null;
	}

	public override bool IsIdle()
	{
		return mSmeltJob == null || !mSmeltJob.Claimed;
	}

	public void JobComplete(SmeltItemJob job)
	{
		if (job != mSmeltJob)
		{
			return;
		}
		if (mCurrentJobIndex >= 0 && mCurrentJobIndex < base.JobQueue.Count)
		{
			WorkshopJob workshopJob = base.JobQueue[mCurrentJobIndex];
			if (!workshopJob.Repeat && workshopJob.CraftTo == 0)
			{
				base.JobQueue.RemoveAt(mCurrentJobIndex);
			}
		}
		mSmeltJob = null;
		mCurrentJobIndex = -1;
	}

	public override void MoveJob(int jobIndex, bool moveUp)
	{
		if (jobIndex >= base.JobQueue.Count || jobIndex < 0 || (moveUp && jobIndex == 0) || (!moveUp && jobIndex == base.JobQueue.Count - 1))
		{
			return;
		}
		WorkshopJob item = base.JobQueue[jobIndex];
		int num = (moveUp ? (jobIndex - 1) : (jobIndex + 1));
		base.JobQueue.RemoveAt(jobIndex);
		base.JobQueue.Insert(num, item);
		if (jobIndex == mCurrentJobIndex || num == mCurrentJobIndex)
		{
			if (mSmeltJob != null)
			{
				mSmeltJob.RemoveJob();
			}
			mSmeltJob = null;
			mCurrentJobIndex = -1;
		}
	}

	public override void CancelJob(int jobIndex)
	{
		if (jobIndex >= base.JobQueue.Count)
		{
			return;
		}
		base.JobQueue.RemoveAt(jobIndex);
		if (jobIndex == mCurrentJobIndex)
		{
			if (mSmeltJob != null)
			{
				mSmeltJob.RemoveJob();
			}
			mSmeltJob = null;
			mCurrentJobIndex = -1;
		}
		else if (jobIndex < mCurrentJobIndex)
		{
			mCurrentJobIndex--;
		}
	}

	private Job FindWornItems()
	{
		Dictionary<string, WornEquipmentDef> wornEquipment = GnomanEmpire.Instance.GameDefs.ItemSettings.WornEquipment;
		foreach (string key in wornEquipment.Keys)
		{
			Dictionary<string, List<Item>> dictionary = GnomanEmpire.Instance.Fortress.StockManager.ItemsByItemID(key);
			if (dictionary == null)
			{
				continue;
			}
			foreach (KeyValuePair<string, List<Item>> item in dictionary)
			{
				IOrderedEnumerable<Item> orderedEnumerable = item.Value.OrderBy((Item item) => Map.DistanceSquaredWithBias(Position, item.Position));
				foreach (Item item2 in orderedEnumerable)
				{
					Job job = CreateSmeltJob(item2);
					if (job != null)
					{
						return job;
					}
				}
			}
		}
		return null;
	}

	private Job CreateSmeltJob(Item item)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		WorkshopDef workshopDef = gameDefs.WorkshopDef(base.WorkshopID);
		CraftableItem[] craftableItems = workshopDef.CraftableItems;
		foreach (CraftableItem craftableItem in craftableItems)
		{
			if (craftableItem.ItemID == item.ItemID)
			{
				CreateJob(new WorkshopJob(this, craftableItem, new List<string> { item.MaterialID, "MATERIALID_NONE" }, ItemQuality.Any, atMostQuality: false));
				break;
			}
		}
		return mSmeltJob;
	}

	private bool CanReach(GameEntity ent)
	{
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(CraftPos());
		if (cell == null || cell.NavGraphNode == null)
		{
			return false;
		}
		MapCell cell2 = map.GetCell(ent.Position);
		if (cell2 == null || cell2.NavGraphNode == null)
		{
			return false;
		}
		if (!cell.WillSuffocate() && !cell.HasLava() && (cell2.WillSuffocate() || cell2.HasLava()))
		{
			return false;
		}
		if (cell.NavGraphNode.NavGraphID != cell2.NavGraphNode.NavGraphID)
		{
			return false;
		}
		return true;
	}

	private void CreateJob(WorkshopJob jobDesc)
	{
		CraftableItem craftableItem = jobDesc.CraftableItem;
		List<string> materialIDs = jobDesc.MaterialIDs;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		WorkshopDef workshopDef = gameDefs.WorkshopDef(base.WorkshopID);
		ItemDef itemDef = gameDefs.ItemDef(craftableItem.ItemID);
		if (craftableItem.Components.Length != materialIDs.Count)
		{
			return;
		}
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		mSmeltJob = new SmeltItemJob(CraftPos(), ComponentsPos(), craftableItem.Difficulty, craftableItem.SkillUsed, craftableItem.RequiredSkillLevel, new SmeltItemJobData(ID, craftableItem, jobDesc.Quality, jobDesc.AtMostQuality));
		ItemQuality itemQuality = ((!jobDesc.AtMostQuality) ? jobDesc.Quality : ItemQuality.Poor);
		bool flag = false;
		for (; itemQuality <= jobDesc.Quality; itemQuality++)
		{
			if (stockManager.AreItemsAvailable(CraftPos(), craftableItem.Components[0].ItemID, craftableItem.Components[0].Quantity, materialIDs[0], itemQuality, atLeastQuality: false))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			mSmeltJob.RemoveJob();
			mSmeltJob = null;
			mCurrentJobIndex = -1;
			return;
		}
		for (int i = 0; i < craftableItem.Components[0].Quantity; i++)
		{
			mSmeltJob.RequiredComponents.Add(new JobComponent(craftableItem.Components[0].ItemID, materialIDs[0]));
		}
		for (int j = 1; j < craftableItem.Components.Length; j++)
		{
			if (!stockManager.AreItemsAvailable(CraftPos(), craftableItem.Components[j].ItemID, craftableItem.Components[j].Quantity, materialIDs[j]))
			{
				mSmeltJob.RemoveJob();
				mSmeltJob = null;
				mCurrentJobIndex = -1;
				break;
			}
			for (int i = 0; i < craftableItem.Components[j].Quantity; i++)
			{
				mSmeltJob.RequiredComponents.Add(new JobComponent(craftableItem.Components[j].ItemID, materialIDs[j]));
			}
		}
	}

	private bool AreComponentsAvailable()
	{
		if (mSmeltJob == null)
		{
			return false;
		}
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		SmeltItemJobData smeltItemJobData = mSmeltJob.Data as SmeltItemJobData;
		for (int i = 0; i < mSmeltJob.RequiredComponents.Count; i++)
		{
			JobComponent jobComponent = mSmeltJob.RequiredComponents[i];
			bool flag = false;
			if (i == 0)
			{
				if (smeltItemJobData.AtMostQuality)
				{
					for (ItemQuality itemQuality = ItemQuality.Poor; itemQuality <= smeltItemJobData.Quality; itemQuality++)
					{
						if (stockManager.IsItemAvailable(CraftPos(), jobComponent.ItemID, jobComponent.MaterialID, itemQuality, atLeastQuality: false))
						{
							flag = true;
							break;
						}
					}
				}
				else if (stockManager.IsItemAvailable(CraftPos(), jobComponent.ItemID, jobComponent.MaterialID, smeltItemJobData.Quality, atLeastQuality: false))
				{
					flag = true;
					break;
				}
			}
			else if (stockManager.IsItemAvailable(CraftPos(), jobComponent.ItemID, jobComponent.MaterialID))
			{
				flag = true;
				break;
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	protected override void RemoveJob()
	{
		if (mSmeltJob != null)
		{
			mSmeltJob.RemoveJob();
		}
		mSmeltJob = null;
		mCurrentJobIndex = -1;
	}

	public override void OnDelete()
	{
		RemoveJob();
		base.OnDelete();
	}

	public override bool IsActiveJob(Job job)
	{
		return mSmeltJob == job && job != null;
	}
}
