using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class WorkshopSettings
{
	public Dictionary<string, string> ConstructionIDToWorkshopID;

	[ContentSerializer(CollectionItemName = "SpriteID")]
	public SpriteDesc[] FloorSprite;

	public string SmeltItemID;

	public string ButcherShopID;

	public string TinkerBenchID;

	public string MarketStallID;

	public string SmelterID;

	public string ProspectorID;

	public string TrainingGroundsID;

	[ContentSerializer(CollectionItemName = "CoreItemIDToMaterialIDs")]
	public Dictionary<string, List<WeightedMaterial>> CoreItemIDsToMaterialIDs;

	public void AddWorkshopSettings(WorkshopSettings newWorkshopSettings)
	{
		foreach (KeyValuePair<string, string> item in newWorkshopSettings.ConstructionIDToWorkshopID)
		{
			if (!ConstructionIDToWorkshopID.ContainsKey(item.Key))
			{
				ConstructionIDToWorkshopID.Add(item.Key, item.Value);
			}
		}
		foreach (KeyValuePair<string, List<WeightedMaterial>> coreItemIDsToMaterialID in newWorkshopSettings.CoreItemIDsToMaterialIDs)
		{
			if (CoreItemIDsToMaterialIDs.TryGetValue(coreItemIDsToMaterialID.Key, out var value))
			{
				foreach (WeightedMaterial item2 in coreItemIDsToMaterialID.Value)
				{
					bool flag = true;
					foreach (WeightedMaterial item3 in value)
					{
						if (item3.MaterialID == item2.MaterialID)
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						value.Add(item2);
					}
				}
			}
			else
			{
				CoreItemIDsToMaterialIDs.Add(coreItemIDsToMaterialID.Key, new List<WeightedMaterial>(coreItemIDsToMaterialID.Value));
			}
		}
	}

	public static WorkshopSettings ParseXML(string path)
	{
		WorkshopSettings workshopSettings = new WorkshopSettings();
		workshopSettings.ConstructionIDToWorkshopID = new Dictionary<string, string>();
		workshopSettings.CoreItemIDsToMaterialIDs = new Dictionary<string, List<WeightedMaterial>>();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "ConstructionIDToWorkshopID":
				foreach (XmlNode childNode2 in childNode.ChildNodes)
				{
					if (childNode2.Name == "Item")
					{
						ParseXMLHelper.StringStringDictionary(childNode2, workshopSettings.ConstructionIDToWorkshopID);
					}
				}
				break;
			case "FloorSprite":
			{
				workshopSettings.FloorSprite = new SpriteDesc[childNode.ChildNodes.Count];
				int num = 0;
				foreach (XmlNode childNode3 in childNode.ChildNodes)
				{
					workshopSettings.FloorSprite[num++] = SpriteDesc.ParseXML(childNode3);
				}
				break;
			}
			case "SmeltItemID":
				workshopSettings.SmeltItemID = childNode.InnerText;
				break;
			case "ButcherShopID":
				workshopSettings.ButcherShopID = childNode.InnerText;
				break;
			case "TinkerBenchID":
				workshopSettings.TinkerBenchID = childNode.InnerText;
				break;
			case "MarketStallID":
				workshopSettings.MarketStallID = childNode.InnerText;
				break;
			case "SmelterID":
				workshopSettings.SmelterID = childNode.InnerText;
				break;
			case "ProspectorID":
				workshopSettings.ProspectorID = childNode.InnerText;
				break;
			case "TrainingGroundsID":
				workshopSettings.TrainingGroundsID = childNode.InnerText;
				break;
			case "CoreItemIDsToMaterialIDs":
				foreach (XmlNode childNode4 in childNode.ChildNodes)
				{
					if (childNode4.Name == "CoreItemIDToMaterialIDs")
					{
						ReadCoreItemIDToMaterialIDs(childNode4, workshopSettings.CoreItemIDsToMaterialIDs);
					}
				}
				break;
			}
		}
		return workshopSettings;
	}

	public string PickWeightedMaterial(string itemID, Random rand, string materialID = "MATERIALID_NONE")
	{
		if (!CoreItemIDsToMaterialIDs.TryGetValue(itemID, out var value))
		{
			return "MATERIALID_NONE";
		}
		float num = 0f;
		foreach (WeightedMaterial item in value)
		{
			if (item.MaterialID == materialID)
			{
				return materialID;
			}
			num += item.Weight;
		}
		float num2 = (float)rand.NextDouble() * num;
		float num3 = 0f;
		foreach (WeightedMaterial item2 in value)
		{
			num3 += item2.Weight;
			if (num2 < num3)
			{
				return item2.MaterialID;
			}
		}
		return "MATERIALID_NONE";
	}

	private static void ReadCoreItemIDToMaterialIDs(XmlNode xmlNode, Dictionary<string, List<WeightedMaterial>> coreItemIDToMaterialIDs)
	{
		string text = null;
		List<WeightedMaterial> list = new List<WeightedMaterial>();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "Key":
				text = childNode.InnerText;
				break;
			case "Value":
				foreach (XmlNode childNode2 in childNode.ChildNodes)
				{
					if (childNode2.Name == "Item")
					{
						list.Add(WeightedMaterial.ParseXML(childNode2));
					}
				}
				break;
			}
		}
		if (text != null)
		{
			coreItemIDToMaterialIDs.Add(text, list);
		}
	}
}
