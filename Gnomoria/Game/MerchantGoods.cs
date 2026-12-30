using System;
using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class MerchantGoods
{
	private List<AvailableGood> mAvailableGoods;

	private List<AvailableGood> mOfferedGoods;

	private Dictionary<string, float> mBuyRates;

	private Dictionary<string, float> mSellRates;

	private uint mOfferAmount;

	public List<AvailableGood> AvailableGoods => mAvailableGoods;

	public List<AvailableGood> OfferedGoods => mOfferedGoods;

	public Dictionary<string, float> BuyRates => mBuyRates;

	public Dictionary<string, float> SellRates => mSellRates;

	public uint OfferAmount => mOfferAmount;

	public MerchantGoods(TradeGood[] tradeGoods, TradeModifier[] tradeModifiers)
	{
		mOfferAmount = 0u;
		GenerateGoods(tradeGoods);
		GenerateRates(tradeModifiers);
	}

	public MerchantGoods(BinaryReader reader, GameEntityManager entMan)
	{
		int num = reader.ReadInt32();
		mAvailableGoods = new List<AvailableGood>(num);
		for (int i = 0; i < num; i++)
		{
			mAvailableGoods.Add(new AvailableGood(reader));
		}
		num = reader.ReadInt32();
		mOfferedGoods = new List<AvailableGood>(num);
		for (int i = 0; i < num; i++)
		{
			mOfferedGoods.Add(new AvailableGood(reader));
		}
		mOfferAmount = reader.ReadUInt32();
		num = reader.ReadInt32();
		mBuyRates = new Dictionary<string, float>(num);
		if (GnomanEmpire.Instance.LoadingSaveVersion < 74)
		{
			for (int i = 0; i < num; i++)
			{
				mBuyRates[Item.ConvertItemID(reader.ReadInt32(), skipCount: true)] = reader.ReadSingle();
			}
		}
		else
		{
			for (int i = 0; i < num; i++)
			{
				mBuyRates[reader.ReadString()] = reader.ReadSingle();
			}
		}
		num = reader.ReadInt32();
		mSellRates = new Dictionary<string, float>(num);
		if (GnomanEmpire.Instance.LoadingSaveVersion < 74)
		{
			for (int i = 0; i < num; i++)
			{
				mSellRates[Item.ConvertItemID(reader.ReadInt32(), skipCount: true)] = reader.ReadSingle();
			}
		}
		else
		{
			for (int i = 0; i < num; i++)
			{
				mSellRates[reader.ReadString()] = reader.ReadSingle();
			}
		}
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mAvailableGoods.Count);
		foreach (AvailableGood mAvailableGood in mAvailableGoods)
		{
			mAvailableGood.Serialize(writer);
		}
		writer.Write(mOfferedGoods.Count);
		foreach (AvailableGood mOfferedGood in mOfferedGoods)
		{
			mOfferedGood.Serialize(writer);
		}
		writer.Write(mOfferAmount);
		writer.Write(mBuyRates.Count);
		foreach (KeyValuePair<string, float> mBuyRate in mBuyRates)
		{
			writer.Write(mBuyRate.Key);
			writer.Write(mBuyRate.Value);
		}
		writer.Write(mSellRates.Count);
		foreach (KeyValuePair<string, float> mSellRate in mSellRates)
		{
			writer.Write(mSellRate.Key);
			writer.Write(mSellRate.Value);
		}
	}

	private void GenerateGoods(TradeGood[] tradeGoods)
	{
		Random rand = GnomanEmpire.Instance.Rand;
		mAvailableGoods = new List<AvailableGood>();
		mOfferedGoods = new List<AvailableGood>();
		foreach (TradeGood tradeGood in tradeGoods)
		{
			if (rand.NextDouble() > (double)tradeGood.Chance)
			{
				continue;
			}
			int num = rand.Next(tradeGood.Min, tradeGood.Max + 1);
			if (num > 0)
			{
				if (tradeGood.ItemID == "ITEMID_NONE")
				{
					mAvailableGoods.Add(new AvailableGood(tradeGood.RaceID, tradeGood.Gender, num, tradeGood.FixedValue));
				}
				else
				{
					mAvailableGoods.Add(new AvailableGood(tradeGood.ItemID, tradeGood.MaterialID, tradeGood.Quality, num, tradeGood.FixedValue));
				}
			}
		}
	}

	private void GenerateRates(TradeModifier[] tradeModifiers)
	{
		mBuyRates = new Dictionary<string, float>();
		mSellRates = new Dictionary<string, float>();
		TradeModifier[] defaultTradeModifiers = GnomanEmpire.Instance.GameDefs.CharacterSettings.DefaultTradeModifiers;
		foreach (TradeModifier tradeModifier in defaultTradeModifiers)
		{
			if (tradeModifier.BuyModifier != 1f)
			{
				mBuyRates.Add(tradeModifier.ItemID, tradeModifier.BuyModifier);
			}
			if (tradeModifier.SellModifier != 1f)
			{
				mSellRates.Add(tradeModifier.ItemID, tradeModifier.SellModifier);
			}
		}
		if (tradeModifiers == null)
		{
			return;
		}
		defaultTradeModifiers = tradeModifiers;
		foreach (TradeModifier tradeModifier in defaultTradeModifiers)
		{
			if (tradeModifier.BuyModifier != 1f)
			{
				if (mBuyRates.ContainsKey(tradeModifier.ItemID))
				{
					mBuyRates[tradeModifier.ItemID] = tradeModifier.BuyModifier;
				}
				else
				{
					mBuyRates.Add(tradeModifier.ItemID, tradeModifier.BuyModifier);
				}
			}
			if (tradeModifier.SellModifier != 1f)
			{
				if (mSellRates.ContainsKey(tradeModifier.ItemID))
				{
					mSellRates[tradeModifier.ItemID] = tradeModifier.SellModifier;
				}
				else
				{
					mSellRates.Add(tradeModifier.ItemID, tradeModifier.SellModifier);
				}
			}
		}
	}

	public void RegenerateRates(TradeModifier[] tradeModifiers)
	{
		mBuyRates = new Dictionary<string, float>();
		mSellRates = new Dictionary<string, float>();
		TradeModifier[] defaultTradeModifiers = GnomanEmpire.Instance.GameDefs.CharacterSettings.DefaultTradeModifiers;
		foreach (TradeModifier tradeModifier in defaultTradeModifiers)
		{
			if (tradeModifier.BuyModifier != 1f)
			{
				mBuyRates.Add(tradeModifier.ItemID, tradeModifier.BuyModifier);
			}
			if (tradeModifier.SellModifier != 1f)
			{
				mSellRates.Add(tradeModifier.ItemID, tradeModifier.SellModifier);
			}
		}
		if (tradeModifiers == null)
		{
			return;
		}
		defaultTradeModifiers = tradeModifiers;
		foreach (TradeModifier tradeModifier in defaultTradeModifiers)
		{
			if (tradeModifier.BuyModifier != 1f)
			{
				if (mBuyRates.ContainsKey(tradeModifier.ItemID))
				{
					mBuyRates[tradeModifier.ItemID] = tradeModifier.BuyModifier;
				}
				else
				{
					mBuyRates.Add(tradeModifier.ItemID, tradeModifier.BuyModifier);
				}
			}
			if (tradeModifier.SellModifier != 1f)
			{
				if (mSellRates.ContainsKey(tradeModifier.ItemID))
				{
					mSellRates[tradeModifier.ItemID] = tradeModifier.SellModifier;
				}
				else
				{
					mSellRates.Add(tradeModifier.ItemID, tradeModifier.SellModifier);
				}
			}
		}
	}

	public int OfferGood(int index, int quantity = 1)
	{
		if (index < 0 || index >= mAvailableGoods.Count)
		{
			return -1;
		}
		AvailableGood availableGood = mAvailableGoods[index];
		availableGood.mQuantity -= quantity;
		if (availableGood.mQuantity <= 0)
		{
			mAvailableGoods.RemoveAt(index);
		}
		for (int i = 0; i < mOfferedGoods.Count; i++)
		{
			if (mOfferedGoods[i].Equals(availableGood))
			{
				mOfferedGoods[i].mQuantity += quantity;
				RecalcOfferAmount();
				return i;
			}
		}
		mOfferedGoods.Add(new AvailableGood(availableGood, quantity));
		RecalcOfferAmount();
		return -1;
	}

	public int RetractGood(int index, int quantity = 1)
	{
		if (index < 0 || index >= mOfferedGoods.Count)
		{
			return -1;
		}
		AvailableGood availableGood = mOfferedGoods[index];
		availableGood.mQuantity -= quantity;
		if (availableGood.mQuantity <= 0)
		{
			mOfferedGoods.RemoveAt(index);
		}
		return AddAvailableGood(availableGood, quantity);
	}

	public void AddAvailableGoods(List<AvailableGood> goods)
	{
		foreach (AvailableGood good in goods)
		{
			AddAvailableGood(good, good.mQuantity);
		}
	}

	private int AddAvailableGood(AvailableGood good, int quantity)
	{
		for (int i = 0; i < mAvailableGoods.Count; i++)
		{
			if (mAvailableGoods[i].Equals(good))
			{
				mAvailableGoods[i].mQuantity += quantity;
				RecalcOfferAmount();
				return i;
			}
		}
		mAvailableGoods.Add(new AvailableGood(good, quantity));
		RecalcOfferAmount();
		return -1;
	}

	private void RecalcOfferAmount()
	{
		float num = 0f;
		foreach (AvailableGood mOfferedGood in mOfferedGoods)
		{
			num += SellRate(mOfferedGood.ItemID) * (float)mOfferedGood.Value() * (float)mOfferedGood.mQuantity;
		}
		mOfferAmount = (uint)Math.Round(num);
	}

	public void SpawnGoods(Vector3 newItemPos)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		AIDirector aIDirector = GnomanEmpire.Instance.World.AIDirector;
		foreach (AvailableGood mOfferedGood in mOfferedGoods)
		{
			for (int i = 0; i < mOfferedGood.mQuantity; i++)
			{
				if (mOfferedGood.IsItem())
				{
					ItemDef itemDef = gameDefs.ItemDef(mOfferedGood.ItemID);
					Item item = ((!itemDef.HasEffect(ItemEffectType.Storage)) ? aIDirector.GenerateItem(newItemPos, mOfferedGood.ItemID, mOfferedGood.MaterialID) : aIDirector.GenerateStorageContainer(newItemPos, mOfferedGood.ItemID, mOfferedGood.MaterialID));
					item.Quality = mOfferedGood.Quality;
					GnomanEmpire.Instance.Fortress.CreateItem(item);
				}
				else
				{
					CreateAnimal(newItemPos, mOfferedGood.RaceID, mOfferedGood.Gender);
				}
			}
		}
		mOfferedGoods.Clear();
		mOfferAmount = 0u;
	}

	public void CancelTrade()
	{
		AddAvailableGoods(mOfferedGoods);
		mOfferedGoods.Clear();
		mOfferAmount = 0u;
	}

	private Character CreateAnimal(Vector3 pos, string raceID, GenderType gender)
	{
		Faction neutralFaction = GnomanEmpire.Instance.World.AIDirector.NeutralFaction;
		RaceClassDef raceClassDef = null;
		foreach (SquadDef squad in neutralFaction.FactionDef.Squads)
		{
			foreach (RaceClassDef @class in squad.Classes)
			{
				if (@class.RaceID == raceID)
				{
					raceClassDef = @class;
					break;
				}
			}
			if (raceClassDef != null)
			{
				break;
			}
		}
		if (raceClassDef == null)
		{
			return null;
		}
		Character character = neutralFaction.SpawnMember(pos, raceClassDef);
		character.History.SetGender(gender);
		return character;
	}

	public float BuyRate(string itemID)
	{
		if (mBuyRates.TryGetValue(itemID, out var value))
		{
			return value;
		}
		return 1f;
	}

	public float SellRate(string itemID)
	{
		if (mSellRates.TryGetValue(itemID, out var value))
		{
			return value;
		}
		return 1f;
	}
}
