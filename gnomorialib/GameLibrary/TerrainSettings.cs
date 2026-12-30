using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class TerrainSettings
{
	public enum GrowthType
	{
		Vein,
		Cluster
	}

	public class GrowthSettings
	{
		public GrowthType Type;

		public List<WeightedMaterial> WeightedMaterialIDs;

		[ContentSerializer(Optional = true)]
		public int StartDepth = 0;

		[ContentSerializer(Optional = true)]
		public int EndDepth = 128;

		public int MinQuantity;

		public int MaxQuantity;

		public int MinSize;

		public int MaxSize;

		public string SelectMaterial(Random rand)
		{
			if (WeightedMaterialIDs.Count == 0)
			{
				return "MATERIALID_NONE";
			}
			float num = 0f;
			foreach (WeightedMaterial weightedMaterialID in WeightedMaterialIDs)
			{
				num += weightedMaterialID.Weight;
			}
			float num2 = (float)rand.NextDouble() * num;
			float num3 = 0f;
			foreach (WeightedMaterial weightedMaterialID2 in WeightedMaterialIDs)
			{
				num3 += weightedMaterialID2.Weight;
				if (num2 < num3)
				{
					return weightedMaterialID2.MaterialID;
				}
			}
			return "MATERIALID_NONE";
		}

		public static GrowthSettings ParseXML(XmlNode xmlNode)
		{
			GrowthSettings growthSettings = new GrowthSettings();
			growthSettings.WeightedMaterialIDs = new List<WeightedMaterial>();
			foreach (XmlNode childNode in xmlNode.ChildNodes)
			{
				switch (childNode.Name)
				{
				case "Type":
				{
					if (Enum.TryParse<GrowthType>(childNode.InnerText, out var result7))
					{
						growthSettings.Type = result7;
					}
					break;
				}
				case "WeightedMaterialIDs":
					foreach (XmlNode childNode2 in childNode.ChildNodes)
					{
						growthSettings.WeightedMaterialIDs.Add(WeightedMaterial.ParseXML(childNode2));
					}
					break;
				case "StartDepth":
				{
					if (int.TryParse(childNode.InnerText, out var result5))
					{
						growthSettings.StartDepth = result5;
					}
					break;
				}
				case "EndDepth":
				{
					if (int.TryParse(childNode.InnerText, out var result2))
					{
						growthSettings.EndDepth = result2;
					}
					break;
				}
				case "MinQuantity":
				{
					if (int.TryParse(childNode.InnerText, out var result6))
					{
						growthSettings.MinQuantity = result6;
					}
					break;
				}
				case "MaxQuantity":
				{
					if (int.TryParse(childNode.InnerText, out var result4))
					{
						growthSettings.MaxQuantity = result4;
					}
					break;
				}
				case "MinSize":
				{
					if (int.TryParse(childNode.InnerText, out var result3))
					{
						growthSettings.MinSize = result3;
					}
					break;
				}
				case "MaxSize":
				{
					if (int.TryParse(childNode.InnerText, out var result))
					{
						growthSettings.MaxSize = result;
					}
					break;
				}
				}
			}
			return growthSettings;
		}
	}

	public string HiddenCellSpriteID;

	public Vector4 HiddenCellColor;

	public string DarknessIndicatorSpriteID;

	public Vector4 DarknessIndicatorColor;

	public string TopLeftBorderID;

	public string TopRightBorderID;

	public string TopLeftWallBorderID;

	public string TopRightWallBorderID;

	public string LeftBorderID;

	public string RightBorderID;

	public string LeftWallBorderID;

	public string RightWallBorderID;

	public string BottomLeftBorderID;

	public string BottomRightBorderID;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "TerrainSprites")]
	public Dictionary<string, TerrainSprites> TerrainSprites;

	[ContentSerializer(CollectionItemName = "MaterialIDToStairID")]
	public Dictionary<string, string> MaterialIDsToStairIDs;

	[ContentSerializer(CollectionItemName = "MaterialIDToRampID")]
	public Dictionary<string, string> MaterialIDsToRampIDs;

	[ContentSerializer(CollectionItemName = "MaterialIDToEmbeddedSprite")]
	public Dictionary<string, SpriteDesc[]> MaterialIDsToEmbeddedSprites;

	public string AirMaterialID;

	public string WaterMaterialID;

	public string RainMaterialID;

	public string LavaMaterialID;

	public string ObsidianMaterialID;

	public string DirtMaterialID;

	public string ClayMaterialID;

	public string MudMaterialID;

	[ContentSerializer(CollectionItemName = "StoneMaterialID")]
	public List<string> StoneMaterialIDs;

	[ContentSerializer(CollectionItemName = "TreeGrowthSetting")]
	public List<GrowthSettings> Trees;

	[ContentSerializer(CollectionItemName = "PlantGrowthSetting")]
	public List<GrowthSettings> Plants;

	[ContentSerializer(CollectionItemName = "MineralGrowthSetting")]
	public List<GrowthSettings> Minerals;

	public static TerrainSettings ParseXML(string path)
	{
		TerrainSettings terrainSettings = new TerrainSettings();
		terrainSettings.TerrainSprites = new Dictionary<string, TerrainSprites>();
		terrainSettings.MaterialIDsToStairIDs = new Dictionary<string, string>();
		terrainSettings.MaterialIDsToRampIDs = new Dictionary<string, string>();
		terrainSettings.MaterialIDsToEmbeddedSprites = new Dictionary<string, SpriteDesc[]>();
		terrainSettings.StoneMaterialIDs = new List<string>();
		terrainSettings.Trees = new List<GrowthSettings>();
		terrainSettings.Plants = new List<GrowthSettings>();
		terrainSettings.Minerals = new List<GrowthSettings>();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "HiddenCellSpriteID":
				terrainSettings.HiddenCellSpriteID = childNode.InnerText;
				break;
			case "HiddenCellColor":
				ParseXMLHelper.Vector4(childNode, out terrainSettings.HiddenCellColor);
				break;
			case "DarknessIndicatorSpriteID":
				terrainSettings.DarknessIndicatorSpriteID = childNode.InnerText;
				break;
			case "DarknessIndicatorColor":
				ParseXMLHelper.Vector4(childNode, out terrainSettings.DarknessIndicatorColor);
				break;
			case "TopLeftBorderID":
				terrainSettings.TopLeftBorderID = childNode.InnerText;
				break;
			case "TopRightBorderID":
				terrainSettings.TopRightBorderID = childNode.InnerText;
				break;
			case "TopLeftWallBorderID":
				terrainSettings.TopLeftWallBorderID = childNode.InnerText;
				break;
			case "TopRightWallBorderID":
				terrainSettings.TopRightWallBorderID = childNode.InnerText;
				break;
			case "LeftBorderID":
				terrainSettings.LeftBorderID = childNode.InnerText;
				break;
			case "RightBorderID":
				terrainSettings.RightBorderID = childNode.InnerText;
				break;
			case "LeftWallBorderID":
				terrainSettings.LeftWallBorderID = childNode.InnerText;
				break;
			case "RightWallBorderID":
				terrainSettings.RightWallBorderID = childNode.InnerText;
				break;
			case "BottomLeftBorderID":
				terrainSettings.BottomLeftBorderID = childNode.InnerText;
				break;
			case "BottomRightBorderID":
				terrainSettings.BottomRightBorderID = childNode.InnerText;
				break;
			case "TerrainSprites":
				ParseTerrainSprites(childNode, terrainSettings.TerrainSprites);
				break;
			case "MaterialIDsToStairIDs":
				foreach (XmlNode childNode2 in childNode.ChildNodes)
				{
					if (childNode2.Name == "MaterialIDToStairID")
					{
						ParseXMLHelper.StringStringDictionary(childNode2, terrainSettings.MaterialIDsToStairIDs);
					}
				}
				break;
			case "MaterialIDsToRampIDs":
				foreach (XmlNode childNode3 in childNode.ChildNodes)
				{
					if (childNode3.Name == "MaterialIDToRampID")
					{
						ParseXMLHelper.StringStringDictionary(childNode3, terrainSettings.MaterialIDsToRampIDs);
					}
				}
				break;
			case "MaterialIDsToEmbeddedSprites":
				foreach (XmlNode childNode4 in childNode.ChildNodes)
				{
					if (!(childNode4.Name != "MaterialIDToEmbeddedSprite"))
					{
						ParseXMLHelper.StateSprite(childNode4, terrainSettings.MaterialIDsToEmbeddedSprites);
					}
				}
				break;
			case "AirMaterialID":
				terrainSettings.AirMaterialID = childNode.InnerText;
				break;
			case "WaterMaterialID":
				terrainSettings.WaterMaterialID = childNode.InnerText;
				break;
			case "RainMaterialID":
				terrainSettings.RainMaterialID = childNode.InnerText;
				break;
			case "LavaMaterialID":
				terrainSettings.LavaMaterialID = childNode.InnerText;
				break;
			case "ObsidianMaterialID":
				terrainSettings.ObsidianMaterialID = childNode.InnerText;
				break;
			case "DirtMaterialID":
				terrainSettings.DirtMaterialID = childNode.InnerText;
				break;
			case "ClayMaterialID":
				terrainSettings.ClayMaterialID = childNode.InnerText;
				break;
			case "MudMaterialID":
				terrainSettings.MudMaterialID = childNode.InnerText;
				break;
			case "StoneMaterialIDs":
				foreach (XmlNode childNode5 in childNode.ChildNodes)
				{
					terrainSettings.StoneMaterialIDs.Add(childNode5.InnerText);
				}
				break;
			case "Trees":
				foreach (XmlNode childNode6 in childNode.ChildNodes)
				{
					if (childNode6.Name == "TreeGrowthSetting")
					{
						terrainSettings.Trees.Add(GrowthSettings.ParseXML(childNode6));
					}
				}
				break;
			case "Plants":
				foreach (XmlNode childNode7 in childNode.ChildNodes)
				{
					if (childNode7.Name == "PlantGrowthSetting")
					{
						terrainSettings.Plants.Add(GrowthSettings.ParseXML(childNode7));
					}
				}
				break;
			case "Minerals":
				foreach (XmlNode childNode8 in childNode.ChildNodes)
				{
					if (childNode8.Name == "MineralGrowthSetting")
					{
						terrainSettings.Minerals.Add(GrowthSettings.ParseXML(childNode8));
					}
				}
				break;
			}
		}
		return terrainSettings;
	}

	private static void ParseTerrainSprites(XmlNode xmlNode, Dictionary<string, TerrainSprites> terrainSprites)
	{
		string text = null;
		TerrainSprites terrainSprites2 = null;
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "Key":
				text = childNode.InnerText;
				break;
			case "Value":
				terrainSprites2 = GameLibrary.TerrainSprites.ParseXML(childNode);
				break;
			}
		}
		if (text != null && terrainSprites2 != null)
		{
			terrainSprites.Add(text, terrainSprites2);
		}
	}
}
