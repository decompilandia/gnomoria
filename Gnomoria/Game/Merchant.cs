using System;
using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class Merchant : Character
{
	private Vector3 mExitPoint;

	private bool mLeaving;

	private uint mStartDay;

	private MarketStall mMarketStall;

	private uint mMarketStallID;

	private MerchantGoods mTradeGoods;

	public bool ReadyToLeave => mLeaving;

	public MarketStall MarketStall => mMarketStall;

	public List<AvailableGood> AvailableGoods => mTradeGoods.AvailableGoods;

	public List<AvailableGood> OfferedGoods => mTradeGoods.OfferedGoods;

	public Dictionary<string, float> BuyRates => mTradeGoods.BuyRates;

	public Dictionary<string, float> SellRates => mTradeGoods.SellRates;

	public uint OfferAmount => mTradeGoods.OfferAmount;

	public MerchantGoods TradeGoods => mTradeGoods;

	public Merchant(Vector3 position, RaceClassDef raceClass, uint factionID)
		: base(position, raceClass, factionID)
	{
		mExitPoint = position;
		mLeaving = false;
		mMarketStall = null;
		mMarketStallID = uint.MaxValue;
		mTradeGoods = new MerchantGoods(raceClass.TradeGoods, raceClass.TradeModifiers);
	}

	public Merchant(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		mExitPoint = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
		mLeaving = reader.ReadBoolean();
		mStartDay = reader.ReadUInt32();
		mMarketStall = null;
		mMarketStallID = reader.ReadUInt32();
		mTradeGoods = new MerchantGoods(reader, entMan);
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		if (mMarketStallID != uint.MaxValue)
		{
			mMarketStall = GnomanEmpire.Instance.EntityManager.Entity(mMarketStallID) as MarketStall;
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 52)
		{
			Faction faction = GnomanEmpire.Instance.World.AIDirector.Faction(base.FactionID);
			if (faction.FactionDef.SubType == "Merchant City-State")
			{
				mTradeGoods.RegenerateRates(base.RaceClassDef.TradeModifiers);
				mTradeGoods.CancelTrade();
				if (mMarketStall != null)
				{
					mMarketStall.CancelTrade();
				}
			}
		}
		Region region = GnomanEmpire.Instance.Region;
		region.OnNightStart = (NightStartEventHandler)Delegate.Combine(region.OnNightStart, new NightStartEventHandler(OnNightStart));
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mExitPoint.X);
		writer.Write(mExitPoint.Y);
		writer.Write(mExitPoint.Z);
		writer.Write(mLeaving);
		writer.Write(mStartDay);
		if (mMarketStall == null)
		{
			writer.Write(uint.MaxValue);
		}
		else
		{
			writer.Write(mMarketStall.ID);
		}
		mTradeGoods.Serialize(writer);
	}

	public override int TypeID()
	{
		return 32;
	}

	public override void OnSpawn()
	{
		base.OnSpawn();
		mStartDay = GnomanEmpire.Instance.Region.Day;
		Region region = GnomanEmpire.Instance.Region;
		region.OnNightStart = (NightStartEventHandler)Delegate.Combine(region.OnNightStart, new NightStartEventHandler(OnNightStart));
	}

	public override void OnDelete()
	{
		base.OnDelete();
		SetMarketStall(null);
		Region region = GnomanEmpire.Instance.Region;
		region.OnNightStart = (NightStartEventHandler)Delegate.Remove(region.OnNightStart, new NightStartEventHandler(OnNightStart));
	}

	public override void MoveTo(Vector3 position, bool stopPathing = false)
	{
		base.MoveTo(position, stopPathing);
		if (mLeaving && Position == mExitPoint)
		{
			LeftRegion();
		}
	}

	public void SetMarketStall(MarketStall marketStall)
	{
		if (mMarketStall != null)
		{
			MarketStall marketStall2 = mMarketStall;
			mMarketStall = null;
			marketStall2.SetMerchant(null);
		}
		mMarketStall = marketStall;
		if (mMarketStall != null)
		{
			mMarketStall.SetMerchant(this);
			PathToMarketStall();
		}
	}

	public bool IsAtMarketStall()
	{
		if (mMarketStall == null)
		{
			return false;
		}
		return mMarketStall.HasMerchant;
	}

	public bool IsHeadingToMarketStall()
	{
		if (mMarketStall == null)
		{
			return false;
		}
		WorkshopDef workshopDef = GnomanEmpire.Instance.GameDefs.WorkshopDef(mMarketStall.WorkshopID);
		return base.DesiredPosition == mMarketStall.CraftPos();
	}

	public bool PathToMarketStall()
	{
		if (mMarketStall == null)
		{
			return false;
		}
		WorkshopDef workshopDef = GnomanEmpire.Instance.GameDefs.WorkshopDef(mMarketStall.WorkshopID);
		return PathTo(mMarketStall.CraftPos(), adjacent: false);
	}

	public bool IsLeaving()
	{
		if (!mLeaving)
		{
			return false;
		}
		return base.DesiredPosition == mExitPoint;
	}

	public bool PathToExit()
	{
		if (mMarketStall == null || !mMarketStall.Trading)
		{
			if (!PathTo(mExitPoint, adjacent: false))
			{
				Vector3 vector = GnomanEmpire.Instance.World.AIDirector.Faction(base.FactionID).FindRegionEntryPosition();
				if (vector != -Vector3.One)
				{
					mExitPoint = vector;
					return PathTo(mExitPoint, adjacent: false);
				}
			}
			return true;
		}
		return false;
	}

	public bool FindNewMarketStall()
	{
		List<MarketStall> list = new List<MarketStall>();
		List<Workshop> workshops = GnomanEmpire.Instance.Fortress.Workshops;
		foreach (Workshop item in workshops)
		{
			if (item is MarketStall { Merchant: null } marketStall)
			{
				list.Add(marketStall);
			}
		}
		if (list.Count == 0)
		{
			return false;
		}
		SetMarketStall(list[GnomanEmpire.Instance.Rand.Next(list.Count)]);
		return true;
	}

	public int OfferGood(int index, int quantity = 1)
	{
		return mTradeGoods.OfferGood(index, quantity);
	}

	public int RetractGood(int index, int quantity = 1)
	{
		return mTradeGoods.RetractGood(index, quantity);
	}

	public void SpawnGoods()
	{
		Vector3 newItemPos = mMarketStall.NewItemPos();
		mTradeGoods.SpawnGoods(newItemPos);
		if (mLeaving)
		{
			PathToExit();
		}
	}

	public float BuyRate(string itemID)
	{
		return mTradeGoods.BuyRate(itemID);
	}

	public float SellRate(string itemID)
	{
		return mTradeGoods.SellRate(itemID);
	}

	private void OnNightStart(object e, EventArgs args)
	{
		if (GnomanEmpire.Instance.Region.Day - mStartDay >= 2)
		{
			mLeaving = true;
			PathToExit();
		}
	}
}
