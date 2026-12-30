using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class ItemSettings
{
	[ContentSerializer(CollectionItemName = "ItemID")]
	public List<string> TransportContainers;

	[ContentSerializer(CollectionItemName = "Item")]
	public List<WornEquipmentDef> WornEquipment;

	[ContentSerializer(CollectionItemName = "ItemID")]
	public List<string> Furniture;

	[ContentSerializer(CollectionItemName = "Tool")]
	public List<ToolSettings> Tools;

	[ContentSerializer(CollectionItemName = "ItemID")]
	public List<string> Weapons;

	[ContentSerializer(CollectionItemName = "ItemID")]
	public List<string> Armor;

	public Dictionary<string, string> ItemIDToPileItemID;

	public Dictionary<string, string> ItemIDToStorageID;

	public Dictionary<MaterialType, string> MaterialTypeToItemID;

	public Dictionary<string, string> ItemIDToAmmoID;

	public Dictionary<string, List<string>> AmmoContainersByAmmoItemID;

	public Dictionary<string, string> ItemIDToArtificialLimbBodyPartID;

	[ContentSerializer(CollectionItemName = "OrderedMaterialID")]
	public List<string> ArtificialLimbMaterialIDs;

	public Dictionary<string, string> BodyPartIDToItemID;

	public string CorpseItemID;

	public string LimbItemID;

	public WeaponDef DefaultWeapon;

	public static ItemSettings ParseXML(string path)
	{
		ItemSettings itemSettings = new ItemSettings();
		itemSettings.TransportContainers = new List<string>();
		itemSettings.WornEquipment = new List<WornEquipmentDef>();
		itemSettings.Furniture = new List<string>();
		itemSettings.Tools = new List<ToolSettings>();
		itemSettings.Weapons = new List<string>();
		itemSettings.Armor = new List<string>();
		itemSettings.ItemIDToPileItemID = new Dictionary<string, string>();
		itemSettings.ItemIDToStorageID = new Dictionary<string, string>();
		itemSettings.MaterialTypeToItemID = new Dictionary<MaterialType, string>();
		itemSettings.ItemIDToAmmoID = new Dictionary<string, string>();
		itemSettings.AmmoContainersByAmmoItemID = new Dictionary<string, List<string>>();
		itemSettings.ItemIDToArtificialLimbBodyPartID = new Dictionary<string, string>();
		itemSettings.ArtificialLimbMaterialIDs = new List<string>();
		itemSettings.BodyPartIDToItemID = new Dictionary<string, string>();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "TransportContainers":
				foreach (XmlNode childNode2 in childNode.ChildNodes)
				{
					if (childNode2.Name == "ItemID")
					{
						itemSettings.TransportContainers.Add(childNode2.InnerText);
					}
				}
				break;
			case "WornEquipment":
				foreach (XmlNode childNode3 in childNode.ChildNodes)
				{
					if (childNode3.Name == "Item")
					{
						itemSettings.WornEquipment.Add(WornEquipmentDef.ParseXML(childNode3));
					}
				}
				break;
			case "Furniture":
				foreach (XmlNode childNode4 in childNode.ChildNodes)
				{
					if (childNode4.Name == "ItemID")
					{
						itemSettings.Furniture.Add(childNode4.InnerText);
					}
				}
				break;
			case "Tools":
				foreach (XmlNode childNode5 in childNode.ChildNodes)
				{
					if (childNode5.Name == "Tool")
					{
						itemSettings.Tools.Add(ToolSettings.ParseXML(childNode5));
					}
				}
				break;
			case "Weapons":
				foreach (XmlNode childNode6 in childNode.ChildNodes)
				{
					if (childNode6.Name == "ItemID")
					{
						itemSettings.Weapons.Add(childNode6.InnerText);
					}
				}
				break;
			case "Armor":
				foreach (XmlNode childNode7 in childNode.ChildNodes)
				{
					if (childNode7.Name == "ItemID")
					{
						itemSettings.Armor.Add(childNode7.InnerText);
					}
				}
				break;
			case "ItemIDToPileItemID":
				foreach (XmlNode childNode8 in childNode.ChildNodes)
				{
					if (childNode8.Name == "Item")
					{
						ParseXMLHelper.StringStringDictionary(childNode8, itemSettings.ItemIDToPileItemID);
					}
				}
				break;
			case "ItemIDToStorageID":
				foreach (XmlNode childNode9 in childNode.ChildNodes)
				{
					if (childNode9.Name == "Item")
					{
						ParseXMLHelper.StringStringDictionary(childNode9, itemSettings.ItemIDToStorageID);
					}
				}
				break;
			case "MaterialTypeToItemID":
				foreach (XmlNode childNode10 in childNode.ChildNodes)
				{
					if (!(childNode10.Name != "Item"))
					{
						ParseMaterialTypeToItemID(childNode10, itemSettings.MaterialTypeToItemID);
					}
				}
				break;
			case "ItemIDToAmmoID":
				foreach (XmlNode childNode11 in childNode.ChildNodes)
				{
					if (childNode11.Name == "Item")
					{
						ParseXMLHelper.StringStringDictionary(childNode11, itemSettings.ItemIDToAmmoID);
					}
				}
				break;
			case "AmmoContainersByAmmoItemID":
				foreach (XmlNode childNode12 in childNode.ChildNodes)
				{
					if (!(childNode12.Name != "Item"))
					{
						ParseAmmoContainersByAmmoItemID(childNode12, itemSettings.AmmoContainersByAmmoItemID);
					}
				}
				break;
			case "ItemIDToArtificialLimbBodyPartID":
				foreach (XmlNode childNode13 in childNode.ChildNodes)
				{
					if (childNode13.Name == "Item")
					{
						ParseXMLHelper.StringStringDictionary(childNode13, itemSettings.ItemIDToArtificialLimbBodyPartID);
					}
				}
				break;
			case "ArtificialLimbMaterialIDs":
				foreach (XmlNode childNode14 in childNode.ChildNodes)
				{
					if (childNode14.Name == "OrderedMaterialID")
					{
						itemSettings.ArtificialLimbMaterialIDs.Add(childNode14.InnerText);
					}
				}
				break;
			case "BodyPartIDToItemID":
				foreach (XmlNode childNode15 in childNode.ChildNodes)
				{
					if (childNode15.Name == "Item")
					{
						ParseXMLHelper.StringStringDictionary(childNode15, itemSettings.BodyPartIDToItemID);
					}
				}
				break;
			case "CorpseItemID":
				itemSettings.CorpseItemID = childNode.InnerText;
				break;
			case "LimbItemID":
				itemSettings.LimbItemID = childNode.InnerText;
				break;
			case "DefaultWeapon":
				itemSettings.DefaultWeapon = WeaponDef.ParseXML(childNode);
				break;
			}
		}
		return itemSettings;
	}

	private static void ParseMaterialTypeToItemID(XmlNode xmlNode, Dictionary<MaterialType, string> materialTypeToItemID)
	{
		bool flag = false;
		MaterialType result = MaterialType.Air;
		string text = null;
		foreach (XmlNode item in xmlNode)
		{
			switch (item.Name)
			{
			case "Key":
				if (Enum.TryParse<MaterialType>(item.InnerText, out result))
				{
					flag = true;
				}
				break;
			case "Value":
				text = item.InnerText;
				break;
			}
		}
		if (flag && text != null)
		{
			materialTypeToItemID.Add(result, text);
		}
	}

	private static void ParseAmmoContainersByAmmoItemID(XmlNode xmlNode, Dictionary<string, List<string>> ammoContainersByAmmoItemID)
	{
		string text = null;
		List<string> list = new List<string>();
		foreach (XmlNode item in xmlNode)
		{
			switch (item.Name)
			{
			case "Key":
				text = item.InnerText;
				break;
			case "Value":
				foreach (XmlNode childNode in item.ChildNodes)
				{
					if (childNode.Name == "Item")
					{
						list.Add(childNode.InnerText);
					}
				}
				break;
			}
		}
		if (text != null)
		{
			ammoContainersByAmmoItemID.Add(text, list);
		}
	}
}
