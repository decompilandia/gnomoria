using System.IO;
using GameLibrary;

namespace Game;

public class EquipmentSlot
{
	public string mItemID;

	public string mMaterialID;

	public ItemQuality mQuality;

	public bool mAtLeastQuality;

	public EquipmentSlot()
	{
		mItemID = "ITEMID_NONE";
		mMaterialID = "MATERIALID_NONE";
		mQuality = ItemQuality.Poor;
		mAtLeastQuality = true;
	}

	public EquipmentSlot(BinaryReader reader)
	{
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
			mQuality = ItemQuality.Poor;
			mAtLeastQuality = true;
		}
		else
		{
			mQuality = (ItemQuality)reader.ReadInt32();
			mAtLeastQuality = reader.ReadBoolean();
		}
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mItemID);
		writer.Write(mMaterialID);
		writer.Write((int)mQuality);
		writer.Write(mAtLeastQuality);
	}
}
