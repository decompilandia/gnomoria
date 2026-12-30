using System.Collections.Generic;
using System.IO;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class ItemComponent
{
	public string ItemID;

	[ContentSerializer(Optional = true)]
	public uint Quantity = 1u;

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "AllowedMaterial")]
	public List<string> AllowedMaterials = new List<string>();

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "RestrictedMaterial")]
	public List<string> RestrictedMaterials = new List<string>();

	public static ItemComponent ParseXML(XmlNode xmlNode)
	{
		ItemComponent itemComponent = new ItemComponent();
		foreach (XmlNode item in xmlNode)
		{
			switch (item.Name)
			{
			case "ItemID":
				itemComponent.ItemID = item.InnerText;
				break;
			case "Quantity":
			{
				if (uint.TryParse(item.InnerText, out var result))
				{
					itemComponent.Quantity = result;
				}
				break;
			}
			case "AllowedMaterial":
				itemComponent.AllowedMaterials.Add(item.InnerText);
				break;
			case "RestrictedMaterial":
				itemComponent.RestrictedMaterials.Add(item.InnerText);
				break;
			}
		}
		return itemComponent;
	}

	public static ItemComponent Construct(BinaryReader reader)
	{
		ItemComponent itemComponent = new ItemComponent();
		itemComponent.ItemID = reader.ReadString();
		itemComponent.Quantity = reader.ReadUInt32();
		int num = reader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			itemComponent.AllowedMaterials.Add(reader.ReadString());
		}
		num = reader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			itemComponent.RestrictedMaterials.Add(reader.ReadString());
		}
		return itemComponent;
	}

	public static ItemComponent Construct_Pre83(BinaryReader reader)
	{
		ItemComponent itemComponent = new ItemComponent();
		itemComponent.ItemID = reader.ReadString();
		itemComponent.Quantity = reader.ReadUInt32();
		int num = reader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			itemComponent.AllowedMaterials.Add(reader.ReadString());
		}
		itemComponent.RestrictedMaterials = new List<string>();
		return itemComponent;
	}

	public static ItemComponent Construct_Pre75(BinaryReader reader)
	{
		ItemComponent itemComponent = new ItemComponent();
		itemComponent.ItemID = reader.ReadString();
		itemComponent.Quantity = reader.ReadUInt32();
		int num = reader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			itemComponent.AllowedMaterials.Add(((Material)reader.ReadInt32()).ToString());
		}
		itemComponent.RestrictedMaterials = new List<string>();
		return itemComponent;
	}

	public static ItemComponent Construct_Pre74(BinaryReader reader)
	{
		ItemComponent itemComponent = new ItemComponent();
		itemComponent.ItemID = ((ItemID)reader.ReadInt32()).ToString();
		itemComponent.Quantity = reader.ReadUInt32();
		int num = reader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			itemComponent.AllowedMaterials.Add(((Material)reader.ReadInt32()).ToString());
		}
		itemComponent.RestrictedMaterials = new List<string>();
		return itemComponent;
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(ItemID);
		writer.Write(Quantity);
		writer.Write(AllowedMaterials.Count);
		foreach (string allowedMaterial in AllowedMaterials)
		{
			writer.Write(allowedMaterial);
		}
		writer.Write(RestrictedMaterials.Count);
		foreach (string restrictedMaterial in RestrictedMaterials)
		{
			writer.Write(restrictedMaterial);
		}
	}
}
