using System;
using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class StockItemJob : Job
{
	public StockItemJob(Vector3 position, Item item, StockItemJobData data)
		: base(JobType.StockItem, position, adjacent: false, 1f, data, setInCell: false)
	{
		base.RequiredComponents.Add(new JobComponent(item.ItemID, item.MaterialID));
		base.SetNextComponent(item);
	}

	public StockItemJob(BinaryReader reader)
		: base(reader)
	{
		mData = new StockItemJobData(reader);
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		mData.Serialize(writer);
	}

	public override void Validate()
	{
		base.Validate();
		StockItemJobData data = GetData();
		if (data == null)
		{
			Clear();
		}
		else if (GnomanEmpire.Instance.EntityManager.Entity(data.ContainerGUID) is StorageContainer storageContainer && (storageContainer.ItemID == ItemID.Wheelbarrow.ToString() || storageContainer.ItemID == ItemID.Trough.ToString()))
		{
			Clear();
		}
	}

	public void RedirectPosition(Vector3 position)
	{
		mPosition = position;
	}

	public override void Claim(Character character)
	{
		base.Claim(character);
		if (mClaimedComponents.Count == 0 || (mClaimedComponents[0].Claimed && mClaimedComponents[0].ClaimedBy != character))
		{
			mClaimedBy = null;
			RemoveJob();
			return;
		}
		foreach (Item mClaimedComponent in mClaimedComponents)
		{
			mClaimedComponent.Claim(character);
		}
	}

	public override bool Progress(Character character, float dt)
	{
		mProgression = mDifficulty + dt;
		return true;
	}

	public override void Cancel()
	{
		base.Cancel();
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(mPosition);
		if (cell.ProposedJob == this)
		{
			cell.ProposedJob = null;
		}
		StockItemJobData data = GetData();
		StorageContainer storageContainer = ((data.ContainerGUID == uint.MaxValue) ? null : (GnomanEmpire.Instance.EntityManager.Entity(data.ContainerGUID) as StorageContainer));
		if (storageContainer != null)
		{
			storageContainer.CancelReservation();
			storageContainer.CompleteStockJob(this);
		}
		if (cell.Designation is Stockpile stockpile)
		{
			stockpile.RemoveJob(this);
		}
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(Position);
		StockItemJobData data = GetData();
		if (data == null)
		{
			Console.WriteLine("StockItemJobData is missing it's JobData");
			return;
		}
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		if (!(entityManager.Entity(data.ItemGUID) is Item item))
		{
			return;
		}
		StorageContainer storageContainer = ((data.ContainerGUID == uint.MaxValue) ? null : (entityManager.Entity(data.ContainerGUID) as StorageContainer));
		Stockpile stockpile = cell.Designation as Stockpile;
		stockpile?.RemoveJob(this);
		if (!(item.Position == Position))
		{
			return;
		}
		if (storageContainer != null)
		{
			storageContainer.CancelReservation();
			if (!storageContainer.CanContain(item))
			{
				return;
			}
			storageContainer.AddItem(item);
			cell.RemoveObject(item);
		}
		else
		{
			stockpile?.AddItem(item);
		}
		item.InStockpile = true;
		if (storageContainer != null)
		{
			storageContainer.CompleteStockJob(this);
		}
		else if (stockpile != null && item.Parent == null)
		{
			stockpile.CheckForNewContainers(item);
		}
		IncreaseSkills(character);
	}

	public override void ShowUI()
	{
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new ViewStockJobUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}

	private StockItemJobData GetData()
	{
		return base.Data as StockItemJobData;
	}
}
