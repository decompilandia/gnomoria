using System.Collections.Generic;
using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class StockMultiple : Job
{
	private List<StockItemJob> mStockJobs;

	public override Vector3 ComponentPosition => NextComponentPosition();

	public StockMultiple(Vector3 position, List<StockItemJob> jobs)
		: base(JobType.StockMultiple, position, adjacent: false, 1f, null, setInCell: false)
	{
		mStockJobs = jobs;
		foreach (StockItemJob mStockJob in mStockJobs)
		{
			foreach (JobComponent requiredComponent in mStockJob.RequiredComponents)
			{
				base.RequiredComponents.Add(requiredComponent);
			}
			foreach (Item claimedComponent in mStockJob.ClaimedComponents)
			{
				base.SetNextComponent(claimedComponent);
			}
		}
	}

	public StockMultiple(BinaryReader reader)
		: base(reader)
	{
		int num = reader.ReadInt32();
		mStockJobs = new List<StockItemJob>(num);
		for (int i = 0; i < num; i++)
		{
			mStockJobs.Add(new StockItemJob(reader));
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mStockJobs.Count);
		foreach (StockItemJob mStockJob in mStockJobs)
		{
			mStockJob.Serialize(writer);
		}
	}

	public override void Validate()
	{
		base.Validate();
		int num = 0;
		while (num < mStockJobs.Count)
		{
			mStockJobs[num].Validate();
			if (mStockJobs[num].ClaimedBy == null)
			{
				mStockJobs.RemoveAt(num);
			}
			else
			{
				num++;
			}
		}
		if (mStockJobs.Count == 0)
		{
			Clear();
		}
	}

	public override void Claim(Character character)
	{
		base.Claim(character);
		TryToClaimWheelBarrow();
		if (mWheelbarrow != null)
		{
			List<Item> list = new List<Item>();
			Item item = ClosestClaimedItemTo(mWheelbarrow.Position);
			if (item == null)
			{
				FreezeWatchdog.BoundHit("StockMultiple.Claim", 0L, "empty claimed components");
				return;
			}
			mClaimedComponents.Remove(item);
			list.Add(item);
			int claimGuard = 0;
			while (mClaimedComponents.Count > 0)
			{
				if (++claimGuard > 4096)
				{
					FreezeWatchdog.BoundHit("StockMultiple.Claim", claimGuard, "remaining=" + mClaimedComponents.Count);
					break;
				}
				item = ClosestClaimedItemTo(list[list.Count - 1].Position);
				if (item == null)
				{
					FreezeWatchdog.BoundHit("StockMultiple.Claim.null", claimGuard, "remaining=" + mClaimedComponents.Count);
					break;
				}
				if (!mClaimedComponents.Remove(item))
				{
					FreezeWatchdog.BoundHit("StockMultiple.Claim.stuck", claimGuard, "remaining=" + mClaimedComponents.Count);
					break;
				}
				list.Add(item);
			}
			mClaimedComponents = list;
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
		if (mStockJobs.Count > 0)
		{
			StockItemJob stockItemJob = mStockJobs[0];
			mStockJobs.RemoveAt(0);
			stockItemJob.Progress(character, dt);
			stockItemJob.Complete(character);
			foreach (JobComponent requiredComponent in stockItemJob.RequiredComponents)
			{
				base.RequiredComponents.Remove(requiredComponent);
			}
			foreach (Item claimedComponent in stockItemJob.ClaimedComponents)
			{
				claimedComponent.Abandon();
				base.ClaimedComponents.Remove(claimedComponent);
			}
			MapCell cell = GnomanEmpire.Instance.Map.GetCell(mPosition);
			if (mStockJobs.Count > 0)
			{
				if (cell.ProposedJob == this)
				{
					cell.ProposedJob = null;
				}
				mPosition = mStockJobs[0].Position;
			}
			return false;
		}
		mProgression = mDifficulty + dt;
		return true;
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		foreach (StockItemJob mStockJob in mStockJobs)
		{
			mStockJob.Complete(character);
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
		foreach (StockItemJob mStockJob in mStockJobs)
		{
			mStockJob.Cancel();
		}
	}

	public override void Clear()
	{
		base.Clear();
		foreach (StockItemJob mStockJob in mStockJobs)
		{
			mStockJob.Clear();
		}
	}

	public override Item NextComponent()
	{
		foreach (Item mClaimedComponent in mClaimedComponents)
		{
			if (ComponentInWheelbarrow(mClaimedComponent))
			{
				continue;
			}
			return mClaimedComponent;
		}
		return null;
	}

	public override Item NextComponentToDrop()
	{
		if (mStockJobs.Count > 0)
		{
			return mStockJobs[0].NextComponentToDrop();
		}
		return null;
	}

	public override bool AreComponentsGathered()
	{
		if (mStockJobs.Count > 0)
		{
			return mStockJobs[0].AreComponentsGathered();
		}
		return true;
	}

	private Vector3 NextComponentPosition()
	{
		if (mStockJobs.Count > 0)
		{
			return mStockJobs[0].ComponentPosition;
		}
		return base.ComponentPosition;
	}

	public override void ShowUI()
	{
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new ViewStockJobUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}
}
