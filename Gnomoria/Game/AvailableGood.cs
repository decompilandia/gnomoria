using System.IO;
using GameLibrary;

namespace Game;

public class AvailableGood
{
	private string mRaceID;

	private GenderType mGender;

	private string mItemID;

	private string mMaterialID;

	private ItemQuality mQuality;

	public int mQuantity;

	public uint mFixedValue;

	public string RaceID => mRaceID;

	public GenderType Gender => mGender;

	public string ItemID => mItemID;

	public string MaterialID => mMaterialID;

	public ItemQuality Quality => mQuality;

	public AvailableGood(string raceID, GenderType gender, int quantity, uint fixedValue = 0u)
	{
		mRaceID = raceID;
		mGender = gender;
		mItemID = "ITEMID_NONE";
		mMaterialID = "MATERIALID_NONE";
		mQuality = ItemQuality.Average;
		mQuantity = quantity;
		mFixedValue = fixedValue;
	}

	public AvailableGood(string itemID, string materialID, ItemQuality quality, int quantity, uint fixedValue = 0u)
	{
		mRaceID = "RACEID_NONE";
		mGender = GenderType.Neuter;
		mItemID = itemID;
		mMaterialID = materialID;
		mQuality = quality;
		mQuantity = quantity;
		mFixedValue = fixedValue;
		AIDirector aIDirector = GnomanEmpire.Instance.World.AIDirector;
		if (mMaterialID == "MATERIALID_NONE")
		{
			mMaterialID = aIDirector.GuessMaterial(itemID);
		}
		if (fixedValue == 0)
		{
			mFixedValue = (uint)(aIDirector.GuessValue(itemID, mMaterialID, quality) + 0.5f);
		}
	}

	public AvailableGood(AvailableGood good, int quantity)
	{
		mRaceID = good.mRaceID;
		mGender = good.mGender;
		mItemID = good.mItemID;
		mMaterialID = good.mMaterialID;
		mQuality = good.mQuality;
		mQuantity = quantity;
		mFixedValue = good.mFixedValue;
	}

	public AvailableGood(BinaryReader reader)
	{
		if (GnomanEmpire.Instance.LoadingSaveVersion < 82)
		{
			mRaceID = AIDirector.ConvertRaceID(reader.ReadInt32());
		}
		else
		{
			mRaceID = reader.ReadString();
		}
		mGender = (GenderType)reader.ReadInt32();
		if (GnomanEmpire.Instance.LoadingSaveVersion < 74)
		{
			mItemID = Item.ConvertItemID(reader.ReadInt32());
		}
		else
		{
			mItemID = reader.ReadString();
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 75)
		{
			mMaterialID = Map.ConvertMaterialID(reader.ReadInt32());
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 76)
		{
			mMaterialID = Map.ConvertMaterialID_Pre76(reader.ReadString());
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 78)
		{
			mMaterialID = Map.ConvertMaterialID_Pre78(reader.ReadString());
		}
		else
		{
			mMaterialID = reader.ReadString();
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 19)
		{
			mQuality = ItemQuality.Average;
		}
		else
		{
			mQuality = (ItemQuality)reader.ReadInt32();
		}
		mQuantity = reader.ReadInt32();
		mFixedValue = reader.ReadUInt32();
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mRaceID);
		writer.Write((int)mGender);
		writer.Write(mItemID);
		writer.Write(mMaterialID);
		writer.Write((int)mQuality);
		writer.Write(mQuantity);
		writer.Write(mFixedValue);
	}

	public bool Equals(AvailableGood p)
	{
		if (IsItem())
		{
			return mItemID == p.mItemID && mMaterialID == p.mMaterialID && mQuality == p.mQuality && mFixedValue == p.mFixedValue;
		}
		return mRaceID == p.mRaceID && mGender == p.mGender;
	}

	public bool Equals(string itemID, string materialID, ItemQuality quality)
	{
		if (!IsItem())
		{
			return false;
		}
		return mItemID == itemID && mMaterialID == materialID && mQuality == quality;
	}

	public bool Equals(string raceID, GenderType gender)
	{
		if (IsItem())
		{
			return false;
		}
		return mRaceID == raceID && mGender == gender;
	}

	public bool IsItem()
	{
		return mItemID != "ITEMID_NONE";
	}

	public string Name()
	{
		if (IsItem())
		{
			return QualityName() + Item.Name(mItemID, mMaterialID);
		}
		return CharacterHistory.GenderPlusName(mRaceID, mGender);
	}

	public string QualityName()
	{
		return mQuality switch
		{
			ItemQuality.Poor => "poor ", 
			ItemQuality.Fine => "fine ", 
			ItemQuality.Superior => "superior ", 
			ItemQuality.Masterful => "masterful ", 
			ItemQuality.Legendary => "legendary ", 
			_ => "", 
		};
	}

	public uint Value()
	{
		if (IsItem())
		{
			return mFixedValue;
		}
		return mFixedValue;
	}
}
