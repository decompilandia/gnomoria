using System.IO;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class Byproduct
{
	public string ItemID;

	[ContentSerializer(Optional = true)]
	public int MaterialIndex = 0;

	[ContentSerializer(Optional = true)]
	public string ConversionMaterial = "MATERIALID_NONE";

	[ContentSerializer(Optional = true)]
	public uint Quantity = 1u;

	public static Byproduct ParseXML(XmlNode xmlNode)
	{
		Byproduct byproduct = new Byproduct();
		foreach (XmlNode item in xmlNode)
		{
			switch (item.Name)
			{
			case "ItemID":
				byproduct.ItemID = item.InnerText;
				break;
			case "MaterialIndex":
			{
				if (int.TryParse(item.InnerText, out var result2))
				{
					byproduct.MaterialIndex = result2;
				}
				break;
			}
			case "ConversionMaterial":
				byproduct.ConversionMaterial = item.InnerText;
				break;
			case "Quantity":
			{
				if (uint.TryParse(item.InnerText, out var result))
				{
					byproduct.Quantity = result;
				}
				break;
			}
			}
		}
		return byproduct;
	}

	public static Byproduct Construct(BinaryReader reader)
	{
		Byproduct byproduct = new Byproduct();
		byproduct.ItemID = reader.ReadString();
		byproduct.MaterialIndex = reader.ReadInt32();
		byproduct.ConversionMaterial = reader.ReadString();
		byproduct.Quantity = reader.ReadUInt32();
		return byproduct;
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(ItemID);
		writer.Write(MaterialIndex);
		writer.Write(ConversionMaterial);
		writer.Write(Quantity);
	}
}
