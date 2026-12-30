using System.IO;

namespace Game;

public class JobComponent
{
	public string ItemID;

	public string MaterialID;

	public JobComponent(string id, string materialID)
	{
		ItemID = id;
		MaterialID = materialID;
	}

	public JobComponent(BinaryReader reader)
	{
		if (GnomanEmpire.Instance.LoadingSaveVersion < 74)
		{
			ItemID = Item.ConvertItemID(reader.ReadInt32(), skipCount: true);
		}
		else
		{
			ItemID = reader.ReadString();
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 75)
		{
			MaterialID = Map.ConvertMaterialID(reader.ReadInt32());
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 76)
		{
			MaterialID = Map.ConvertMaterialID_Pre76(reader.ReadString());
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 78)
		{
			MaterialID = Map.ConvertMaterialID_Pre78(reader.ReadString());
		}
		else
		{
			MaterialID = reader.ReadString();
		}
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(ItemID);
		writer.Write(MaterialID);
	}
}
