using System.Collections.Generic;
using System.IO;
using Game.GUI;
using Microsoft.Xna.Framework;

namespace Game;

public class MarketStall : Workshop
{
	private Merchant mMerchant;

	private uint mMerchantID;

	private MarketStallGoods mTradeGoods;

	public Merchant Merchant => mMerchant;

	public bool HasMerchant => mMerchant != null && mMerchant.Position == CraftPos();

	public List<AvailableGood> OfferedItems => mTradeGoods.OfferedItems;

	public uint YourOfferAmount => mTradeGoods.YourOfferAmount;

	public bool Trading => mTradeGoods.Trading;

	public MarketStall(Vector3 pos, List<Item> components)
		: base(pos, GnomanEmpire.Instance.GameDefs.WorkshopSettings.MarketStallID, components)
	{
		mMerchant = null;
		mTradeGoods = new MarketStallGoods();
	}

	public MarketStall(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		mMerchant = null;
		mMerchantID = reader.ReadUInt32();
		mTradeGoods = new MarketStallGoods(reader, entMan);
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		if (mMerchantID != uint.MaxValue)
		{
			mMerchant = entityManager.Entity(mMerchantID) as Merchant;
		}
		mMerchantID = uint.MaxValue;
		mTradeGoods.OnSerializationComplete();
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		if (mMerchant == null)
		{
			writer.Write(uint.MaxValue);
		}
		else
		{
			writer.Write(mMerchant.ID);
		}
		mTradeGoods.Serialize(writer);
	}

	public override int TypeID()
	{
		return 30;
	}

	public override void OnDelete()
	{
		base.OnDelete();
		SetMerchant(null);
	}

	public override void ShowBuildMenu()
	{
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new MarketStallUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}

	public void SetMerchant(Merchant merchant)
	{
		if (mMerchant != null)
		{
			Merchant merchant2 = mMerchant;
			mMerchant = null;
			merchant2.SetMarketStall(null);
		}
		mMerchant = merchant;
	}

	public int OfferNewItem(AvailableGood good, int quantity = 1)
	{
		return mTradeGoods.OfferNewItem(good, mMerchant.TradeGoods, quantity);
	}

	public int RemoveItem(int itemIndex, int quantity = 1)
	{
		return mTradeGoods.RemoveItem(itemIndex, mMerchant.TradeGoods, quantity);
	}

	public bool CanTrade()
	{
		if (mMerchant == null || mTradeGoods.YourOfferAmount < mMerchant.OfferAmount)
		{
			return false;
		}
		return mTradeGoods.CanTrade();
	}

	public void CancelTrade()
	{
		mTradeGoods.CancelTrade();
	}

	public void Trade()
	{
		if (mTradeGoods.Trade())
		{
			mMerchant.SpawnGoods();
		}
	}

	public void AddItemToTrade(Item item)
	{
		if (mTradeGoods.AddItemToTrade(item))
		{
			mMerchant.SpawnGoods();
		}
	}

	public void CheckOfferedItems()
	{
		mTradeGoods.CheckOfferedItems(Position, mMerchant.TradeGoods);
	}
}
