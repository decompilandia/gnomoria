using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;

namespace Game;

public class MarketStallGoods
{
	private List<AvailableGood> mOfferedItems;

	private uint mYourOfferAmount;

	private bool mTrading;

	private uint mTotalTrading;

	private List<Item> mGatheredItems;

	private List<uint> mGatheredIDs;

	public List<AvailableGood> OfferedItems => mOfferedItems;

	public uint YourOfferAmount => mYourOfferAmount;

	public bool Trading => mTrading;

	public MarketStallGoods()
	{
		mOfferedItems = new List<AvailableGood>();
		mTrading = false;
		mTotalTrading = 0u;
		mGatheredItems = new List<Item>();
		mGatheredIDs = null;
	}

	public MarketStallGoods(BinaryReader reader, GameEntityManager entMan)
	{
		int num = reader.ReadInt32();
		mOfferedItems = new List<AvailableGood>(num);
		for (int i = 0; i < num; i++)
		{
			mOfferedItems.Add(new AvailableGood(reader));
		}
		mYourOfferAmount = reader.ReadUInt32();
		mTrading = reader.ReadBoolean();
		mTotalTrading = reader.ReadUInt32();
		num = reader.ReadInt32();
		mGatheredIDs = new List<uint>(num);
		mGatheredItems = new List<Item>(num);
		for (int i = 0; i < num; i++)
		{
			mGatheredIDs.Add(reader.ReadUInt32());
		}
	}

	public void OnSerializationComplete()
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		foreach (uint mGatheredID in mGatheredIDs)
		{
			mGatheredItems.Add(entityManager.Entity(mGatheredID) as Item);
		}
		mGatheredIDs = null;
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mOfferedItems.Count);
		foreach (AvailableGood mOfferedItem in mOfferedItems)
		{
			mOfferedItem.Serialize(writer);
		}
		writer.Write(mYourOfferAmount);
		writer.Write(mTrading);
		writer.Write(mTotalTrading);
		writer.Write(mGatheredItems.Count);
		foreach (Item mGatheredItem in mGatheredItems)
		{
			writer.Write(mGatheredItem.ID);
		}
	}

	public int OfferNewItem(AvailableGood good, MerchantGoods merchantGoods, int quantity = 1)
	{
		for (int i = 0; i < mOfferedItems.Count; i++)
		{
			if (mOfferedItems[i].Equals(good))
			{
				mOfferedItems[i].mQuantity += quantity;
				RecalcOfferAmount(merchantGoods);
				return i;
			}
		}
		mOfferedItems.Add(new AvailableGood(good, quantity));
		RecalcOfferAmount(merchantGoods);
		return -1;
	}

	public int RemoveItem(int itemIndex, MerchantGoods merchantGoods, int quantity = 1)
	{
		if (itemIndex < 0 || itemIndex >= mOfferedItems.Count)
		{
			return -1;
		}
		AvailableGood availableGood = mOfferedItems[itemIndex];
		availableGood.mQuantity -= quantity;
		if (availableGood.mQuantity <= 0)
		{
			mOfferedItems.RemoveAt(itemIndex);
		}
		RecalcOfferAmount(merchantGoods);
		return availableGood.mQuantity;
	}

	private void RecalcOfferAmount(MerchantGoods merchantGoods)
	{
		float num = 0f;
		foreach (AvailableGood mOfferedItem in mOfferedItems)
		{
			num += merchantGoods.BuyRate(mOfferedItem.ItemID) * (float)mOfferedItem.Value() * (float)mOfferedItem.mQuantity;
		}
		mYourOfferAmount = (uint)Math.Floor(num);
	}

	public bool CanTrade()
	{
		if (mTrading)
		{
			return false;
		}
		return mOfferedItems.Count > 0;
	}

	public bool Trade()
	{
		if (!CanTrade())
		{
			return false;
		}
		bool result = false;
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		foreach (AvailableGood mOfferedItem in mOfferedItems)
		{
			mTotalTrading += (uint)mOfferedItem.mQuantity;
		}
		foreach (AvailableGood mOfferedItem2 in mOfferedItems)
		{
			ItemsByQuality itemsByQuality = stockManager.ItemsByQuality(mOfferedItem2.ItemID);
			Dictionary<string, List<Item>> items = itemsByQuality.ItemsOfQuality(mOfferedItem2.Quality, atLeastQuality: false).Items;
			int num = 0;
			for (int i = 0; i < mOfferedItem2.mQuantity; i++)
			{
				Item item = items[mOfferedItem2.MaterialID][num];
				int claimGuard = 0;
				while (item.Claimed && num + 1 < items[mOfferedItem2.MaterialID].Count)
				{
					if (++claimGuard > 100000)
					{
						FreezeWatchdog.BoundHit("MarketStallGoods.Trade", claimGuard, "item=" + mOfferedItem2.ItemID);
						break;
					}
					item = items[mOfferedItem2.MaterialID][++num];
				}
				if (item is StorageContainer)
				{
					(item as StorageContainer).DropAllItems();
				}
				if (AddItemToTrade(item))
				{
					result = true;
				}
			}
			if (mOfferedItems.Count == 0)
			{
				break;
			}
		}
		return result;
	}

	public void CancelTrade()
	{
		mTrading = false;
		mTotalTrading = 0u;
		mGatheredItems.Clear();
		mOfferedItems.Clear();
		mYourOfferAmount = 0u;
	}

	public bool AddItemToTrade(Item item)
	{
		mGatheredItems.Add(item);
		if (item.Parent != null && item.Parent is StorageContainer)
		{
			(item.Parent as StorageContainer).RemoveItem(item);
		}
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		fortress.RemoveItem(item);
		if (mTotalTrading == mGatheredItems.Count)
		{
			foreach (Item mGatheredItem in mGatheredItems)
			{
				mGatheredItem.InStockpile = false;
				mGatheredItem.Destroy();
			}
			mTrading = false;
			mTotalTrading = 0u;
			mGatheredItems.Clear();
			mOfferedItems.Clear();
			mYourOfferAmount = 0u;
			return true;
		}
		return false;
	}

	public void CheckOfferedItems(Vector3 position, MerchantGoods merchantGoods, List<Item> claimedItems = null)
	{
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		int num = 0;
		while (num < mOfferedItems.Count)
		{
			AvailableGood availableGood = mOfferedItems[num];
			if (claimedItems != null)
			{
				uint num2 = 0u;
				foreach (Item claimedItem in claimedItems)
				{
					if (availableGood.ItemID == claimedItem.ItemID && availableGood.MaterialID == claimedItem.MaterialID && availableGood.Quality == claimedItem.Quality)
					{
						num2++;
					}
				}
				if (num2 >= availableGood.mQuantity)
				{
					num++;
					continue;
				}
			}
			if (stockManager.AreItemsAvailable(position, availableGood.ItemID, (uint)availableGood.mQuantity, availableGood.MaterialID, availableGood.Quality, atLeastQuality: false))
			{
				num++;
			}
			else
			{
				RemoveItem(num, merchantGoods, availableGood.mQuantity);
			}
		}
	}
}
