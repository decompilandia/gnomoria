using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class ClearTileJob : Job
{
	private Job mChildJob;

	public override Vector3 Position
	{
		get
		{
			if (mChildJob != null)
			{
				return mChildJob.Position;
			}
			return base.Position;
		}
	}

	public override Vector3 ComponentPosition => NextComponentPosition();

	public override StorageContainer Wheelbarrow
	{
		get
		{
			if (mChildJob != null)
			{
				return mChildJob.Wheelbarrow;
			}
			return base.Wheelbarrow;
		}
	}

	public Job ChildJob
	{
		get
		{
			return mChildJob;
		}
		set
		{
			if (mChildJob != null)
			{
				mChildJob.Clear();
			}
			mChildJob = value;
		}
	}

	public ClearTileJob(Vector3 position)
		: base(JobType.CleanFloor, position, adjacent: false, 1f)
	{
	}

	public ClearTileJob(BinaryReader reader)
		: base(reader)
	{
		switch ((JobType)reader.ReadUInt32())
		{
		case JobType.StockItem:
			mChildJob = new StockItemJob(reader);
			break;
		case JobType.StockMultiple:
			mChildJob = new StockMultiple(reader);
			break;
		case JobType.StockResourcePile:
			mChildJob = new StockResourcePileJob(reader);
			break;
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		if (mChildJob != null)
		{
			writer.Write((uint)mChildJob.Type);
			mChildJob.Serialize(writer);
		}
		else
		{
			writer.Write(uint.MaxValue);
		}
	}

	public override void Claim(Character character)
	{
		if (mChildJob != null)
		{
			mChildJob.Claim(character);
		}
		base.Claim(character);
	}

	public override bool Progress(Character character, float dt)
	{
		if (mChildJob != null)
		{
			return mChildJob.Progress(character, dt);
		}
		return base.Progress(character, dt);
	}

	public override void Complete(Character character)
	{
		if (mChildJob != null)
		{
			mChildJob.Complete(character);
			mChildJob.ClearClaimedComponents();
			mChildJob = null;
			Cancel();
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(this);
		}
		else
		{
			base.Complete(character);
		}
	}

	public override void Cancel()
	{
		if (mChildJob != null)
		{
			mChildJob.Cancel();
			mChildJob = null;
		}
		base.Cancel();
	}

	public override void Clear()
	{
		if (mChildJob != null)
		{
			mChildJob.Clear();
			mChildJob = null;
		}
		base.Clear();
	}

	public override Item NextComponent()
	{
		if (mChildJob != null)
		{
			return mChildJob.NextComponent();
		}
		return base.NextComponent();
	}

	private Vector3 NextComponentPosition()
	{
		if (mChildJob != null)
		{
			return mChildJob.ComponentPosition;
		}
		return base.ComponentPosition;
	}

	public override Item NextComponentToDrop()
	{
		if (mChildJob != null)
		{
			return mChildJob.NextComponentToDrop();
		}
		return null;
	}

	public override bool AreComponentsGathered()
	{
		if (mChildJob != null)
		{
			return mChildJob.AreComponentsGathered();
		}
		return true;
	}

	public override bool CanReach(Character character)
	{
		return character.CanReach(Position, mAdjacent);
	}

	public override bool PathTo(Character character)
	{
		return character.PathTo(Position, mAdjacent);
	}

	public override bool AtSite(Vector3 position)
	{
		if (mAdjacent)
		{
			return Pathfinder.IsAdjacent(position, Position);
		}
		return position == Position;
	}

	public override void ShowUI()
	{
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new ViewStockJobUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}
}
