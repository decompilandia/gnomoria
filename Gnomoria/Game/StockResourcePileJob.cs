using System.Collections.Generic;
using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class StockResourcePileJob : Job
{
	private List<StockResourceJob> mStockItemJobs;

	public List<StockResourceJob> Jobs => mStockItemJobs;

	public StockResourcePileJob(Vector3 position, List<StockResourceJob> itemJobs)
		: base(JobType.StockResourcePile, position, adjacent: false, 1f, null, setInCell: false)
	{
		mStockItemJobs = itemJobs;
		foreach (StockResourceJob mStockItemJob in mStockItemJobs)
		{
			foreach (JobComponent requiredComponent in mStockItemJob.RequiredComponents)
			{
				base.RequiredComponents.Add(requiredComponent);
			}
			foreach (Item claimedComponent in mStockItemJob.ClaimedComponents)
			{
				base.SetNextComponent(claimedComponent);
			}
		}
	}

	public StockResourcePileJob(BinaryReader reader)
		: base(reader)
	{
		int num = reader.ReadInt32();
		mStockItemJobs = new List<StockResourceJob>(num);
		for (int i = 0; i < num; i++)
		{
			mStockItemJobs.Add(new StockResourceJob(reader));
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mStockItemJobs.Count);
		foreach (StockResourceJob mStockItemJob in mStockItemJobs)
		{
			mStockItemJob.Serialize(writer);
		}
	}

	public override void Claim(Character character)
	{
		base.Claim(character);
		mWheelbarrow = mStockItemJobs[0].ClaimedComponents[0].Parent as StorageContainer;
		if (mWheelbarrow == null)
		{
			return;
		}
		if (mWheelbarrow.OpenSlots() < mClaimedComponents.Count)
		{
			int num = 0;
			foreach (Item containedResource in mWheelbarrow.ContainedResources)
			{
				if (mClaimedComponents.Contains(containedResource))
				{
					num++;
				}
			}
			if (mWheelbarrow.OpenSlots() < mClaimedComponents.Count - num)
			{
				ClearingWheelbarrow();
				mWheelbarrow = null;
				return;
			}
		}
		if (mWheelbarrow.HasReservations())
		{
			ClearingWheelbarrow();
			mWheelbarrow = null;
			return;
		}
		foreach (Item containedResource2 in mWheelbarrow.ContainedResources)
		{
			if (containedResource2.Claimed && containedResource2.ClaimedBy != character)
			{
				ClearingWheelbarrow();
				mWheelbarrow = null;
				return;
			}
		}
		mWheelbarrow.Claim(character);
		if (mWheelbarrow.InStockpile)
		{
			Stockpile stockpile = mWheelbarrow.Cell().Designation as Stockpile;
			mWheelbarrow.InStockpile = false;
			stockpile.RemoveItem(mWheelbarrow);
		}
		foreach (StockResourceJob mStockItemJob in mStockItemJobs)
		{
			mStockItemJob.SetWheelbarrow(mWheelbarrow);
		}
		List<Item> list = new List<Item>();
		Item item = ClosestClaimedItemTo(mWheelbarrow.Position);
		if (item == null)
		{
			FreezeWatchdog.BoundHit("StockResourcePileJob.Claim", 0L, "empty claimed components");
			return;
		}
		mClaimedComponents.Remove(item);
		list.Add(item);
		int claimGuard = 0;
		while (mClaimedComponents.Count > 0)
		{
			if (++claimGuard > 4096)
			{
				FreezeWatchdog.BoundHit("StockResourcePileJob.Claim", claimGuard, "remaining=" + mClaimedComponents.Count);
				break;
			}
			item = ClosestClaimedItemTo(list[list.Count - 1].Position);
			if (item == null)
			{
				FreezeWatchdog.BoundHit("StockResourcePileJob.Claim.null", claimGuard, "remaining=" + mClaimedComponents.Count);
				break;
			}
			if (!mClaimedComponents.Remove(item))
			{
				FreezeWatchdog.BoundHit("StockResourcePileJob.Claim.stuck", claimGuard, "remaining=" + mClaimedComponents.Count);
				break;
			}
			list.Add(item);
		}
		mClaimedComponents = list;
	}

	private void ClearingWheelbarrow()
	{
		foreach (StockResourceJob mStockItemJob in mStockItemJobs)
		{
			mStockItemJob.ClearingWheelbarrow(mWheelbarrow);
		}
	}

	private Item ClosestClaimedItemTo(Vector3 position)
	{
		Item result = null;
		float num = float.MaxValue;
		foreach (Item mClaimedComponent in mClaimedComponents)
		{
			float num2 = Map.DistanceSquaredWithBias(mClaimedComponent.Position, position);
			if (num2 < num)
			{
				result = mClaimedComponent;
				num = num2;
			}
		}
		return result;
	}

	public override bool Progress(Character character, float dt)
	{
		if (mStockItemJobs.Count > 0)
		{
			StockResourceJob stockResourceJob = mStockItemJobs[0];
			mStockItemJobs.RemoveAt(0);
			stockResourceJob.Progress(character, dt);
			stockResourceJob.Complete(character);
			foreach (JobComponent requiredComponent in stockResourceJob.RequiredComponents)
			{
				base.RequiredComponents.Remove(requiredComponent);
			}
			foreach (Item claimedComponent in stockResourceJob.ClaimedComponents)
			{
				claimedComponent.Abandon();
				base.ClaimedComponents.Remove(claimedComponent);
			}
			if (mStockItemJobs.Count > 0)
			{
				MapCell cell = GnomanEmpire.Instance.Map.GetCell(mPosition);
				if (cell.ProposedJob == this)
				{
					cell.ProposedJob = null;
				}
				mPosition = mStockItemJobs[0].Position;
			}
			return false;
		}
		mProgression = mDifficulty + dt;
		return true;
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		if (mWheelbarrow != null)
		{
			if (mWheelbarrow.ClaimedBy == character)
			{
				mWheelbarrow.Abandon();
			}
			else
			{
				foreach (Item containedResource in mWheelbarrow.ContainedResources)
				{
					if (containedResource.ClaimedBy == character)
					{
						containedResource.Abandon();
					}
				}
			}
		}
		mWheelbarrow = null;
		foreach (StockResourceJob mStockItemJob in mStockItemJobs)
		{
			mStockItemJob.Complete(character);
		}
	}

	public override void Cancel()
	{
		base.Cancel();
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(mPosition);
		if (cell.ProposedJob == this)
		{
			cell.ProposedJob = null;
		}
		foreach (StockResourceJob mStockItemJob in mStockItemJobs)
		{
			mStockItemJob.Cancel();
		}
	}

	public override void Clear()
	{
		base.Clear();
		foreach (StockResourceJob mStockItemJob in mStockItemJobs)
		{
			mStockItemJob.Clear();
		}
	}

	public override Item NextComponent()
	{
		foreach (Item mClaimedComponent in mClaimedComponents)
		{
			if (ComponentInWheelbarrow(mClaimedComponent) || ComponentInPosition(mClaimedComponent))
			{
				continue;
			}
			return mClaimedComponent;
		}
		return null;
	}

	public override Item NextComponentToDrop()
	{
		if (mStockItemJobs.Count > 0)
		{
			return mStockItemJobs[0].NextComponentToDrop();
		}
		return null;
	}

	public override void PickingUpComponent(Item item)
	{
		base.PickingUpComponent(item);
		if (mWheelbarrow != null || mStockItemJobs.Count == 0 || (mStockItemJobs.Count == 1 && mStockItemJobs[0].ClaimedComponents.Count == 1))
		{
			return;
		}
		mClaimedBy.DropItem(item);
		if (!(item.Parent is ResourcePile))
		{
			return;
		}
		mWheelbarrow = item.Parent as StorageContainer;
		mWheelbarrow.Claim(mClaimedBy);
		mClaimedBy.PickupItem(mWheelbarrow);
		foreach (StockResourceJob mStockItemJob in mStockItemJobs)
		{
			mStockItemJob.SetWheelbarrow(mWheelbarrow);
		}
	}

	public override bool AreComponentsGathered()
	{
		if (mStockItemJobs.Count > 0)
		{
			return mStockItemJobs[0].AreComponentsGathered();
		}
		return true;
	}

	private Vector3 NextComponentPosition()
	{
		if (mStockItemJobs.Count > 0)
		{
			return mStockItemJobs[0].ComponentPosition;
		}
		return base.ComponentPosition;
	}

	protected override bool ComponentInPosition(Item item)
	{
		if (item.Position != ComponentPosition && (!AdjacentComponents || !Pathfinder.IsAdjacent(item.Position, ComponentPosition)))
		{
			return false;
		}
		if (item.Parent != null && !(item.Parent is ResourcePile))
		{
			return false;
		}
		if (mWheelbarrow != null && mWheelbarrow.ContainedResources.Contains(item))
		{
			return false;
		}
		return !mClaimedBy.HasItem(item);
	}

	public override void ShowUI()
	{
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new ViewStockJobUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}
}
