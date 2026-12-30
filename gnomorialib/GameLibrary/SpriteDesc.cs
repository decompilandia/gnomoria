using System.Collections.Generic;
using System.IO;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class SpriteDesc
{
	public const string SPRITEID_NONE = "SPRITEID_NONE";

	[ContentSerializer(Optional = true)]
	public string SpriteID = "SPRITEID_NONE";

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "SpriteIDByMaterialID")]
	public Dictionary<string, string> SpriteIDByMaterialID = new Dictionary<string, string>();

	[ContentSerializer(Optional = true)]
	public int MaterialIndex = 0;

	public SpriteDesc()
	{
	}

	public SpriteDesc(BinaryReader reader, uint saveFileVersion)
	{
		SpriteID = reader.ReadString();
		int num = reader.ReadInt32();
		SpriteIDByMaterialID = new Dictionary<string, string>(num);
		if (saveFileVersion < 75)
		{
			for (int i = 0; i < num; i++)
			{
				SpriteIDByMaterialID.Add(((Material)reader.ReadInt32()).ToString(), reader.ReadString());
			}
		}
		else
		{
			for (int i = 0; i < num; i++)
			{
				SpriteIDByMaterialID.Add(reader.ReadString(), reader.ReadString());
			}
		}
		MaterialIndex = reader.ReadInt32();
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(SpriteID);
		writer.Write(SpriteIDByMaterialID.Count);
		foreach (KeyValuePair<string, string> item in SpriteIDByMaterialID)
		{
			writer.Write(item.Key);
			writer.Write(item.Value);
		}
		writer.Write(MaterialIndex);
	}

	public string GetSpriteID(string materialID)
	{
		if (SpriteIDByMaterialID.TryGetValue(materialID, out var value))
		{
			return value;
		}
		return SpriteID;
	}

	public static SpriteDesc ParseXML(XmlNode xmlNode)
	{
		SpriteDesc spriteDesc = new SpriteDesc();
		spriteDesc.SpriteID = "SPRITEID_NONE";
		foreach (XmlNode item in xmlNode)
		{
			switch (item.Name)
			{
			case "SpriteID":
				spriteDesc.SpriteID = item.InnerText;
				break;
			case "SpriteIDByMaterialID":
				ParseXMLHelper.StringStringDictionary(item, spriteDesc.SpriteIDByMaterialID);
				break;
			case "MaterialIndex":
			{
				if (int.TryParse(item.InnerText, out var result))
				{
					spriteDesc.MaterialIndex = result;
				}
				break;
			}
			}
		}
		return spriteDesc;
	}
}
