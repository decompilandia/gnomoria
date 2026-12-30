using System.Collections.Generic;
using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class StockResourceJob : Job
{
	private StorageContainer mContainer;

	private List<Item> mItems;

	public StockResourceJob(Vector3 position, List<Item> items, StorageContainer container)
		: base(JobType.StockResource, position, adjacent: false, 1f, null, setInCell: false)
	{
		mItems = items;
		mContainer = container;
		foreach (Item mItem in mItems)
		{
			base.RequiredComponents.Add(new JobComponent(mItem.ItemID, mItem.MaterialID));
			base.SetNextComponent(mItem);
		}
	}

	public StockResourceJob(BinaryReader reader)
		: base(reader)
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		uint id = reader.ReadUInt32();
		mContainer = entityManager.Entity(id) as StorageContainer;
		int num = reader.ReadInt32();
		mItems = new List<Item>(num);
		for (int i = 0; i < num; i++)
		{
			mItems.Add(entityManager.Entity(reader.ReadUInt32()) as Item);
		}
		if (mContainer != null)
		{
			mContainer.AddStockJob(this);
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		if (mContainer != null)
		{
			writer.Write(mContainer.ID);
			StorageContainer storageContainer = GnomanEmpire.Instance.EntityManager.Entity(mContainer.ID) as StorageContainer;
		}
		else
		{
			writer.Write(uint.MaxValue);
		}
		writer.Write(mItems.Count);
		foreach (Item mItem in mItems)
		{
			writer.Write(mItem.ID);
		}
	}

	public void RedirectPosition(Vector3 position)
	{
		mPosition = position;
	}

	public void SetWheelbarrow(StorageContainer wheelbarrow)
	{
		AbandonWheelBarrow();
		mWheelbarrow = wheelbarrow;
		if (mContainer == null)
		{
			mContainer = mWheelbarrow;
		}
	}

	public void ClearingWheelbarrow(StorageContainer wheelbarrow)
	{
		if (wheelbarrow != null && wheelbarrow == mContainer)
		{
			if (mContainer.ClaimedBy == mClaimedBy)
			{
				mContainer.Abandon();
			}
			mContainer.CompleteStockJob(this);
			mContainer = null;
		}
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
			AlreadyClaimedCheck(character, mClaimedComponent);
			mClaimedComponent.Claim(character);
		}
	}

	private void AlreadyClaimedCheck(Character character, Item item)
	{
		Faction playerFaction = GnomanEmpire.Instance.World.AIDirector.PlayerFaction;
		foreach (KeyValuePair<uint, Character> member in playerFaction.Members)
		{
			if (member.Value != character && character.Job != null)
			{
			}
		}
	}

	public override bool Progress(Character character, float dt)
	{
		mProgression = mDifficulty + dt;
		return true;
	}

	public override void Cancel()
	{
		if (mContainer != null)
		{
			mContainer.CancelReservations(mClaimedComponents.Count);
			mContainer.CompleteStockJob(this);
		}
		base.Cancel();
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(mPosition);
		if (cell.ProposedJob == this)
		{
			cell.ProposedJob = null;
		}
	}

	public override void Clear()
	{
		base.Clear();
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
		return !mClaimedBy.HasItem(item);
	}

	public override bool AreComponentsGathered()
	{
		if (mContainer == null && mClaimedComponents.Count > 1)
		{
			return false;
		}
		return base.AreComponentsGathered();
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(Position);
		character.DropItem(mWheelbarrow);
		if (mContainer != mWheelbarrow)
		{
			if (mClaimedComponents.Count == 1)
			{
				ResourcePile resourcePile = mClaimedComponents[0].Parent as ResourcePile;
				if (!mContainer.IsValid())
				{
					mClaimedComponents[0].InStockpile = true;
					resourcePile.InStockpile = true;
					(cell.Designation as Stockpile).AddItem(resourcePile);
				}
				else
				{
					if (resourcePile != mContainer)
					{
						resourcePile.RemoveItem(mClaimedComponents[0]);
						if (resourcePile.ContainedResources.Count == 0)
						{
							cell.RemoveObject(resourcePile);
						}
						mContainer.CancelReservation();
					}
					if (resourcePile != mContainer)
					{
						if (!mContainer.AddItem(mClaimedComponents[0]))
						{
							mClaimedComponents[0].MoveTo(mPosition);
						}
						else
						{
							mClaimedComponents[0].InStockpile = true;
						}
					}
				}
			}
			else
			{
				foreach (Item mClaimedComponent in mClaimedComponents)
				{
					StorageContainer storageContainer = mClaimedComponent.Parent as StorageContainer;
					if (storageContainer != mContainer)
					{
						storageContainer.RemoveItem(mClaimedComponent);
						if (storageContainer.ContainedResources.Count == 0 && storageContainer is ResourcePile)
						{
							cell.RemoveObject(storageContainer);
						}
						mContainer.CancelReservation();
					}
					if (storageContainer != mContainer)
					{
						if (!mContainer.AddItem(mClaimedComponent))
						{
							mClaimedComponent.MoveTo(mPosition);
						}
						else
						{
							mClaimedComponent.InStockpile = true;
						}
					}
				}
			}
			if (mContainer.IsValid() && !mContainer.InStockpile)
			{
				mContainer.InStockpile = true;
			}
			if (mWheelbarrow != null)
			{
				if (mWheelbarrow.ContainedResources.Count == 0)
				{
					if (mWheelbarrow is ResourcePile)
					{
						cell.RemoveObject(mWheelbarrow);
					}
				}
				else
				{
					character.PickupItem(mWheelbarrow);
				}
			}
		}
		else
		{
			StorageContainer storageContainer = mClaimedComponents[0].Parent as StorageContainer;
			if (storageContainer != mContainer)
			{
				storageContainer.RemoveItem(mClaimedComponents[0]);
				if (mContainer == null)
				{
					mClaimedComponents[0].MoveTo(mPosition);
					mClaimedComponents[0].InStockpile = true;
				}
				else if (!mContainer.AddItem(mClaimedComponents[0]))
				{
					mClaimedComponents[0].MoveTo(mPosition);
				}
				else
				{
					mClaimedComponents[0].InStockpile = true;
				}
			}
			if (mContainer != null)
			{
				mContainer.InStockpile = true;
				(cell.Designation as Stockpile).AddItem(mContainer);
			}
		}
		if (mContainer != null)
		{
			mContainer.CompleteStockJob(this);
		}
		IncreaseSkills(character);
	}

	public override void ShowUI()
	{
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new ViewStockJobUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}
}
