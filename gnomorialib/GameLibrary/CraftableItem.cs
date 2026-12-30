using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class CraftableItem
{
	public string ItemID;

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "Byproduct")]
	public List<Byproduct> Byproducts;

	[ContentSerializer(Optional = true)]
	public string ConversionMaterial = "MATERIALID_NONE";

	[ContentSerializer(Optional = true)]
	public uint Quantity = 1u;

	public string SkillUsed;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "AttributeUsed")]
	public CharacterAttributeType[] AttributeUsed;

	[ContentSerializer(Optional = true)]
	public int RequiredSkillLevel = 1;

	[ContentSerializer(Optional = true)]
	public float Difficulty = 3f;

	[ContentSerializer(Optional = true)]
	public bool DisallowAutoGen = false;

	[ContentSerializer(Optional = true)]
	public string BlueprintID = "BLUEPRINTID_NONE";

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "Component")]
	public ItemComponent[] Components;

	public static CraftableItem ParseXML(XmlNode xmlNode)
	{
		CraftableItem craftableItem = new CraftableItem();
		craftableItem.Byproducts = new List<Byproduct>();
		List<CharacterAttributeType> list = new List<CharacterAttributeType>();
		List<ItemComponent> list2 = new List<ItemComponent>();
		foreach (XmlNode item in xmlNode)
		{
			switch (item.Name)
			{
			case "ItemID":
				craftableItem.ItemID = item.InnerText;
				break;
			case "Byproduct":
				craftableItem.Byproducts.Add(Byproduct.ParseXML(item));
				break;
			case "ConversionMaterial":
				craftableItem.ConversionMaterial = item.InnerText;
				break;
			case "Quantity":
			{
				if (uint.TryParse(item.InnerText, out var result2))
				{
					craftableItem.Quantity = result2;
				}
				break;
			}
			case "SkillUsed":
				craftableItem.SkillUsed = item.InnerText;
				break;
			case "AttributeUsed":
			{
				if (Enum.TryParse<CharacterAttributeType>(item.InnerText, out var result5))
				{
					list.Add(result5);
				}
				break;
			}
			case "RequiredSkillLevel":
			{
				if (int.TryParse(item.InnerText, out var result4))
				{
					craftableItem.RequiredSkillLevel = result4;
				}
				break;
			}
			case "Difficulty":
			{
				if (float.TryParse(item.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result3))
				{
					craftableItem.Difficulty = result3;
				}
				break;
			}
			case "DisallowAutoGen":
			{
				if (bool.TryParse(item.InnerText, out var result))
				{
					craftableItem.DisallowAutoGen = result;
				}
				break;
			}
			case "BlueprintID":
				craftableItem.BlueprintID = item.InnerText;
				break;
			case "Component":
				list2.Add(ItemComponent.ParseXML(item));
				break;
			}
		}
		craftableItem.AttributeUsed = list.ToArray();
		craftableItem.Components = list2.ToArray();
		return craftableItem;
	}

	public void Copy(CraftableItem source)
	{
		ItemID = source.ItemID;
		Byproducts = new List<Byproduct>();
		foreach (Byproduct byproduct in source.Byproducts)
		{
			Byproducts.Add(byproduct);
		}
		ConversionMaterial = source.ConversionMaterial;
		Quantity = source.Quantity;
		SkillUsed = source.SkillUsed;
		AttributeUsed = new CharacterAttributeType[source.AttributeUsed.Length];
		source.AttributeUsed.CopyTo(AttributeUsed, 0);
		RequiredSkillLevel = source.RequiredSkillLevel;
		Difficulty = source.Difficulty;
		DisallowAutoGen = source.DisallowAutoGen;
		BlueprintID = source.BlueprintID;
		Components = new ItemComponent[source.Components.Length];
		for (int i = 0; i < Components.Length; i++)
		{
			Components[i] = new ItemComponent();
			Components[i].ItemID = source.Components[i].ItemID;
			Components[i].Quantity = source.Components[i].Quantity;
			foreach (string allowedMaterial in source.Components[i].AllowedMaterials)
			{
				Components[i].AllowedMaterials.Add(allowedMaterial);
			}
			foreach (string restrictedMaterial in source.Components[i].RestrictedMaterials)
			{
				Components[i].RestrictedMaterials.Add(restrictedMaterial);
			}
		}
	}

	public static CraftableItem Construct(BinaryReader reader)
	{
		CraftableItem craftableItem = new CraftableItem();
		craftableItem.ItemID = reader.ReadString();
		int num = reader.ReadInt32();
		craftableItem.Byproducts = new List<Byproduct>(num);
		for (int i = 0; i < num; i++)
		{
			craftableItem.Byproducts.Add(Byproduct.Construct(reader));
		}
		craftableItem.ConversionMaterial = reader.ReadString();
		craftableItem.Quantity = reader.ReadUInt32();
		craftableItem.SkillUsed = reader.ReadString();
		num = reader.ReadInt32();
		craftableItem.AttributeUsed = new CharacterAttributeType[num];
		for (int i = 0; i < num; i++)
		{
			craftableItem.AttributeUsed[i] = (CharacterAttributeType)reader.ReadInt32();
		}
		craftableItem.RequiredSkillLevel = reader.ReadInt32();
		craftableItem.Difficulty = reader.ReadSingle();
		craftableItem.DisallowAutoGen = reader.ReadBoolean();
		craftableItem.BlueprintID = reader.ReadString();
		num = reader.ReadInt32();
		craftableItem.Components = new ItemComponent[num];
		for (int i = 0; i < num; i++)
		{
			craftableItem.Components[i] = ItemComponent.Construct(reader);
		}
		return craftableItem;
	}

	public static CraftableItem Construct_Pre88(BinaryReader reader)
	{
		CraftableItem craftableItem = new CraftableItem();
		craftableItem.ItemID = reader.ReadString();
		craftableItem.ConversionMaterial = reader.ReadString();
		craftableItem.Quantity = reader.ReadUInt32();
		craftableItem.SkillUsed = reader.ReadString();
		int num = reader.ReadInt32();
		craftableItem.AttributeUsed = new CharacterAttributeType[num];
		for (int i = 0; i < num; i++)
		{
			craftableItem.AttributeUsed[i] = (CharacterAttributeType)reader.ReadInt32();
		}
		craftableItem.RequiredSkillLevel = reader.ReadInt32();
		craftableItem.Difficulty = reader.ReadSingle();
		craftableItem.DisallowAutoGen = reader.ReadBoolean();
		craftableItem.BlueprintID = reader.ReadString();
		num = reader.ReadInt32();
		craftableItem.Components = new ItemComponent[num];
		for (int i = 0; i < num; i++)
		{
			craftableItem.Components[i] = ItemComponent.Construct(reader);
		}
		return craftableItem;
	}

	public static CraftableItem Construct_Pre83(BinaryReader reader)
	{
		CraftableItem craftableItem = new CraftableItem();
		craftableItem.ItemID = reader.ReadString();
		craftableItem.ConversionMaterial = reader.ReadString();
		craftableItem.Quantity = reader.ReadUInt32();
		craftableItem.SkillUsed = reader.ReadString();
		int num = reader.ReadInt32();
		craftableItem.AttributeUsed = new CharacterAttributeType[num];
		for (int i = 0; i < num; i++)
		{
			craftableItem.AttributeUsed[i] = (CharacterAttributeType)reader.ReadInt32();
		}
		craftableItem.RequiredSkillLevel = reader.ReadInt32();
		craftableItem.Difficulty = reader.ReadSingle();
		craftableItem.DisallowAutoGen = reader.ReadBoolean();
		craftableItem.BlueprintID = reader.ReadString();
		num = reader.ReadInt32();
		craftableItem.Components = new ItemComponent[num];
		for (int i = 0; i < num; i++)
		{
			craftableItem.Components[i] = ItemComponent.Construct_Pre83(reader);
		}
		return craftableItem;
	}

	public static CraftableItem Construct_Pre81(BinaryReader reader)
	{
		CraftableItem craftableItem = new CraftableItem();
		craftableItem.ItemID = reader.ReadString();
		craftableItem.ConversionMaterial = reader.ReadString();
		craftableItem.Quantity = reader.ReadUInt32();
		craftableItem.SkillUsed = ((CharacterSkillType)reader.ReadInt32()).ToString();
		int num = reader.ReadInt32();
		craftableItem.AttributeUsed = new CharacterAttributeType[num];
		for (int i = 0; i < num; i++)
		{
			craftableItem.AttributeUsed[i] = (CharacterAttributeType)reader.ReadInt32();
		}
		craftableItem.RequiredSkillLevel = reader.ReadInt32();
		craftableItem.Difficulty = reader.ReadSingle();
		craftableItem.DisallowAutoGen = reader.ReadBoolean();
		craftableItem.BlueprintID = reader.ReadString();
		num = reader.ReadInt32();
		craftableItem.Components = new ItemComponent[num];
		for (int i = 0; i < num; i++)
		{
			craftableItem.Components[i] = ItemComponent.Construct_Pre83(reader);
		}
		return craftableItem;
	}

	public static CraftableItem Construct_Pre79(BinaryReader reader)
	{
		CraftableItem craftableItem = new CraftableItem();
		craftableItem.ItemID = reader.ReadString();
		craftableItem.ConversionMaterial = ((Material)reader.ReadInt32()).ToString();
		craftableItem.Quantity = reader.ReadUInt32();
		craftableItem.SkillUsed = ((CharacterSkillType)reader.ReadInt32()).ToString();
		int num = reader.ReadInt32();
		craftableItem.AttributeUsed = new CharacterAttributeType[num];
		for (int i = 0; i < num; i++)
		{
			craftableItem.AttributeUsed[i] = (CharacterAttributeType)reader.ReadInt32();
		}
		craftableItem.RequiredSkillLevel = reader.ReadInt32();
		craftableItem.Difficulty = reader.ReadSingle();
		craftableItem.DisallowAutoGen = reader.ReadBoolean();
		BlueprintID blueprintID = (BlueprintID)reader.ReadInt32();
		if (blueprintID == GameLibrary.BlueprintID.Count)
		{
			craftableItem.BlueprintID = "BLUEPRINTID_NONE";
		}
		else
		{
			craftableItem.BlueprintID = blueprintID.ToString();
		}
		num = reader.ReadInt32();
		craftableItem.Components = new ItemComponent[num];
		for (int i = 0; i < num; i++)
		{
			craftableItem.Components[i] = ItemComponent.Construct_Pre75(reader);
		}
		return craftableItem;
	}

	public static CraftableItem Construct_Pre75(BinaryReader reader)
	{
		CraftableItem craftableItem = new CraftableItem();
		craftableItem.ItemID = reader.ReadString();
		craftableItem.ConversionMaterial = ((Material)reader.ReadInt32()).ToString();
		craftableItem.Quantity = reader.ReadUInt32();
		craftableItem.SkillUsed = ((CharacterSkillType)reader.ReadInt32()).ToString();
		int num = reader.ReadInt32();
		craftableItem.AttributeUsed = new CharacterAttributeType[num];
		for (int i = 0; i < num; i++)
		{
			craftableItem.AttributeUsed[i] = (CharacterAttributeType)reader.ReadInt32();
		}
		craftableItem.RequiredSkillLevel = reader.ReadInt32();
		craftableItem.Difficulty = reader.ReadSingle();
		craftableItem.DisallowAutoGen = reader.ReadBoolean();
		BlueprintID blueprintID = (BlueprintID)reader.ReadInt32();
		if (blueprintID == GameLibrary.BlueprintID.Count)
		{
			craftableItem.BlueprintID = "BLUEPRINTID_NONE";
		}
		else
		{
			craftableItem.BlueprintID = blueprintID.ToString();
		}
		num = reader.ReadInt32();
		craftableItem.Components = new ItemComponent[num];
		for (int i = 0; i < num; i++)
		{
			craftableItem.Components[i] = ItemComponent.Construct_Pre75(reader);
		}
		return craftableItem;
	}

	public static CraftableItem Construct_Pre74(BinaryReader reader)
	{
		CraftableItem craftableItem = new CraftableItem();
		craftableItem.ItemID = ((ItemID)reader.ReadInt32()).ToString();
		craftableItem.ConversionMaterial = ((Material)reader.ReadInt32()).ToString();
		craftableItem.Quantity = reader.ReadUInt32();
		craftableItem.SkillUsed = ((CharacterSkillType)reader.ReadInt32()).ToString();
		int num = reader.ReadInt32();
		craftableItem.AttributeUsed = new CharacterAttributeType[num];
		for (int i = 0; i < num; i++)
		{
			craftableItem.AttributeUsed[i] = (CharacterAttributeType)reader.ReadInt32();
		}
		craftableItem.RequiredSkillLevel = reader.ReadInt32();
		craftableItem.Difficulty = reader.ReadSingle();
		craftableItem.DisallowAutoGen = reader.ReadBoolean();
		BlueprintID blueprintID = (BlueprintID)reader.ReadInt32();
		if (blueprintID == GameLibrary.BlueprintID.Count)
		{
			craftableItem.BlueprintID = "BLUEPRINTID_NONE";
		}
		else
		{
			craftableItem.BlueprintID = blueprintID.ToString();
		}
		num = reader.ReadInt32();
		craftableItem.Components = new ItemComponent[num];
		for (int i = 0; i < num; i++)
		{
			craftableItem.Components[i] = ItemComponent.Construct_Pre74(reader);
		}
		return craftableItem;
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(ItemID);
		writer.Write(Byproducts.Count);
		foreach (Byproduct byproduct in Byproducts)
		{
			byproduct.Serialize(writer);
		}
		writer.Write(ConversionMaterial);
		writer.Write(Quantity);
		writer.Write(SkillUsed);
		writer.Write(AttributeUsed.Length);
		CharacterAttributeType[] attributeUsed = AttributeUsed;
		foreach (CharacterAttributeType value in attributeUsed)
		{
			writer.Write((int)value);
		}
		writer.Write(RequiredSkillLevel);
		writer.Write(Difficulty);
		writer.Write(DisallowAutoGen);
		writer.Write(BlueprintID);
		writer.Write(Components.Length);
		ItemComponent[] components = Components;
		foreach (ItemComponent itemComponent in components)
		{
			itemComponent.Serialize(writer);
		}
	}
}
