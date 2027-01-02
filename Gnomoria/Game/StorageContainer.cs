using System.Collections.Generic;
using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class StorageContainer : Item
{
	protected List<Item> mContainedResources;

	private List<uint> mContainedResourcesIDs;

	protected int mReservedSlots;

	protected List<Job> mStockJobs;

	public override bool Claimed => base.Claimed || AreAnyContainedResourcesClaimed();

	public List<Item> ContainedResources => mContainedResources;

	public List<Job> StockJobs => mStockJobs;

	public StorageContainer(Vector3 position, string itemID, string materialID)
		: base(position, itemID, materialID)
	{
		mContainedResources = new List<Item>();
		mContainedResourcesIDs = null;
		mReservedSlots = 0;
		mStockJobs = new List<Job>();
	}

	public StorageContainer(Vector3 position, string itemID, List<Item> components)
		: base(position, itemID, components)
	{
		mContainedResources = new List<Item>();
		mContainedResourcesIDs = null;
		mReservedSlots = 0;
		mStockJobs = new List<Job>();
	}

	public StorageContainer(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		int num = reader.ReadInt32();
		mContainedResourcesIDs = new List<uint>(num);
		mContainedResources = new List<Item>(num);
		for (int i = 0; i < num; i++)
		{
			mContainedResourcesIDs.Add(reader.ReadUInt32());
		}
		mReservedSlots = reader.ReadInt32();
		mStockJobs = new List<Job>();
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		foreach (uint mContainedResourcesID in mContainedResourcesIDs)
		{
			if (entityManager.Entity(mContainedResourcesID) is Item item)
			{
				if (item.Parent == this || item.ParentID == ID)
				{
					mContainedResources.Add(item);
				}
				if (item is StorageContainer)
				{
					RemoveItem(item);
					item.MoveTo(Position);
				}
			}
		}
		mContainedResourcesIDs = null;
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mContainedResources.Count);
		foreach (Item mContainedResource in mContainedResources)
		{
			writer.Write(mContainedResource.ID);
		}
		writer.Write(mReservedSlots);
	}

	public void FixWheelbarrow()
	{
		if (base.ItemID != GameLibrary.ItemID.Wheelbarrow.ToString() || (base.ClaimedBy != null && base.ClaimedBy.Job != null && base.ClaimedBy.Job.Wheelbarrow == this))
		{
			return;
		}
		base.Abandon();
		foreach (Item mContainedResource in mContainedResources)
		{
			if (mContainedResource.Claimed && mContainedResource.ClaimedBy.CurrentNeedGoal != mContainedResource && !mContainedResource.ClaimedBy.HasItem(mContainedResource) && (mContainedResource.ClaimedBy.Job == null || !mContainedResource.ClaimedBy.Job.ClaimedComponents.Contains(mContainedResource)))
			{
				mContainedResource.Abandon();
			}
		}
		DropAllItems();
	}

	public override int TypeID()
	{
		return 24;
	}

	public override string Name()
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		ItemDef itemDef = gameDefs.ItemDef(base.ItemID);
		ItemSettings itemSettings = gameDefs.ItemSettings;
		StorageDef storageDef = gameDefs.StorageDef(itemSettings.ItemIDToStorageID(base.ItemID));
		if (storageDef.RequireSame && mContainedResources.Count > 0)
		{
			return $"{base.Name()} ({mContainedResources[0].Name()}) ({mContainedResources.Count}/{itemDef.EffectAmount(ItemEffectType.Storage)})";
		}
		return $"{base.Name()} ({mContainedResources.Count}/{itemDef.EffectAmount(ItemEffectType.Storage)})";
	}

	public override void ShowDetailsUI()
	{
#if ANDROID
		if (Game.GUI.Mobile.MobileUI.Instance?.OpenObjectDetail(this) == true) return;
#endif
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new ViewContainerUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}

	public override void Claim(Character owner)
	{
		base.Claim(owner);
		foreach (Item mContainedResource in mContainedResources)
		{
			mContainedResource.Claim(owner);
		}
	}

	public override void Abandon()
	{
		base.Abandon();
		foreach (Item mContainedResource in mContainedResources)
		{
			mContainedResource.Abandon();
		}
	}

	public override void Destroy()
	{
		int loopGuard = 0;
		while (mContainedResources.Count > 0)
		{
			if (++loopGuard > 4096)
			{
				FreezeWatchdog.BoundHit("StorageContainer.Destroy", loopGuard, "remaining=" + mContainedResources.Count);
				mContainedResources.Clear();
				break;
			}
			Item item = mContainedResources[0];
			item.Parent = null;
			if (mContainedResources.Count > 0 && mContainedResources[0] == item)
			{
				mContainedResources.RemoveAt(0);
			}
			item.Destroy();
		}
		base.Destroy();
	}

	private bool AreAnyContainedResourcesClaimed()
	{
		foreach (Item mContainedResource in mContainedResources)
		{
			if (mContainedResource.Claimed)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasReservations()
	{
		return mReservedSlots > 0;
	}

	public virtual int OpenSlots()
	{
		ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(base.ItemID);
		return (int)itemDef.EffectAmount(ItemEffectType.Storage) - (mReservedSlots + mContainedResources.Count);
	}

	public virtual bool HasOpenSlot()
	{
		ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(base.ItemID);
		return itemDef.EffectAmount(ItemEffectType.Storage) > (float)(mReservedSlots + mContainedResources.Count);
	}

	public virtual bool HasOpenRealSlot()
	{
		ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(base.ItemID);
		return itemDef.EffectAmount(ItemEffectType.Storage) > (float)mContainedResources.Count;
	}

	public virtual bool CanContain(string materialID, string itemID)
	{
		if (!HasOpenSlot())
		{
			return false;
		}
		return IsAllowed(materialID, itemID);
	}

	public virtual bool CanContain(Item item)
	{
		if (!HasOpenSlot())
		{
			return false;
		}
		return IsAllowed(item);
	}

	public virtual bool CanContainIgnoreReserve(Item item)
	{
		if (!HasOpenRealSlot())
		{
			return false;
		}
		return IsAllowed(item);
	}

	protected virtual bool IsAllowed(string materialID, string itemID)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		ItemSettings itemSettings = gameDefs.ItemSettings;
		StorageDef storageDef = gameDefs.StorageDef(itemSettings.ItemIDToStorageID(base.ItemID));
		bool flag = true;
		if (storageDef.RequireSame && mContainedResources.Count > 0)
		{
			flag = mContainedResources[0].MaterialID == materialID && mContainedResources[0].ItemID == itemID;
		}
		return storageDef.AllowedItems.IsItemAllowed(itemID) && flag;
	}

	protected virtual bool IsAllowed(Item item)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		ItemSettings itemSettings = gameDefs.ItemSettings;
		StorageDef storageDef = gameDefs.StorageDef(itemSettings.ItemIDToStorageID(base.ItemID));
		bool flag = true;
		if (storageDef.RequireSame && mContainedResources.Count > 0)
		{
			flag = mContainedResources[0].MaterialID == item.MaterialID && mContainedResources[0].ItemID == item.ItemID;
		}
		return storageDef.AllowedItems.IsItemAllowed(item.ItemID) && flag;
	}

	public virtual void ReserveSlot(Item item)
	{
		mReservedSlots++;
		ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(base.ItemID);
		int num = (int)itemDef.EffectAmount(ItemEffectType.Storage);
		if (mReservedSlots + mContainedResources.Count > num)
		{
			mReservedSlots = num - mContainedResources.Count;
			GnomanEmpire.Instance.GuiManager.AddMessage("Trying to reserve a slot on a storage container when there are no slots available.", ConsoleWindow.Channel.System);
		}
	}

	public void CancelReservations(int amount)
	{
		mReservedSlots -= amount;
		if (mReservedSlots < 0)
		{
			mReservedSlots = 0;
			GnomanEmpire.Instance.GuiManager.AddMessage("Trying to free a slot on a storage container when there are no reserved slots.", ConsoleWindow.Channel.System);
		}
	}

	public void CancelReservation()
	{
		CancelReservations(1);
	}

	public virtual bool AddItem(Item item)
	{
		if (CanContain(item))
		{
			ActuallyAddItem(item);
			return true;
		}
		return false;
	}

	protected virtual void ActuallyAddItem(Item item)
	{
		mContainedResources.Add(item);
		item.Parent = this;
	}

	public virtual void RemoveItem(Item item)
	{
		if (mContainedResources.Remove(item))
		{
			item.Parent = null;
			if (Cell().Designation is Stockpile stockpile && item.InStockpile)
			{
				item.InStockpile = false;
				stockpile.StockStateChanged(item);
			}
		}
	}

	public virtual void DropAllItems()
	{
		int loopGuard = 0;
		while (mContainedResources.Count > 0)
		{
			if (++loopGuard > 4096)
			{
				FreezeWatchdog.BoundHit("StorageContainer.DropAllItems", loopGuard, "remaining=" + mContainedResources.Count);
				mContainedResources.Clear();
				break;
			}
			Item item = mContainedResources[0];
			item.Parent = null;
			if (mContainedResources.Count > 0 && mContainedResources[0] == item)
			{
				mContainedResources.RemoveAt(0);
			}
			item.Abandon();
			item.MoveTo(Position);
		}
		mContainedResources.Clear();
	}

	public virtual bool AllItemsAllowed(Stockpile stockpile)
	{
		foreach (Item mContainedResource in mContainedResources)
		{
			if (!stockpile.IsMaterialAllowed(mContainedResource.ItemID, mContainedResource.MaterialID))
			{
				return false;
			}
		}
		return true;
	}

	public virtual void AddStockJob(Job job)
	{
		if (!mStockJobs.Contains(job))
		{
			mStockJobs.Add(job);
			if (mStockJobs.Count == 1)
			{
				MapCell mapCell = Cell();
				mapCell.ProposedJob = job;
			}
		}
	}

	public virtual void CompleteStockJob(Job job)
	{
		if (mStockJobs.Contains(job))
		{
			mStockJobs.Remove(job);
			if (mStockJobs.Count > 0)
			{
				MapCell mapCell = Cell();
				mapCell.ProposedJob = mStockJobs[0];
			}
			else
			{
				Cell().ProposedJob = null;
				mReservedSlots = 0;
			}
		}
	}

	public virtual void ClearJobs()
	{
		int loopGuard = 0;
		while (mStockJobs.Count > 0)
		{
			if (++loopGuard > 4096)
			{
				FreezeWatchdog.BoundHit("StorageContainer.ClearJobs", loopGuard, "remaining=" + mStockJobs.Count);
				mStockJobs.Clear();
				break;
			}
			int before = mStockJobs.Count;
			Job job = mStockJobs[mStockJobs.Count - 1];
			job.Clear();
			if (mStockJobs.Count >= before && mStockJobs.Count > 0 && mStockJobs[mStockJobs.Count - 1] == job)
			{
				mStockJobs.RemoveAt(mStockJobs.Count - 1);
			}
		}
		mReservedSlots = 0;
	}
}
