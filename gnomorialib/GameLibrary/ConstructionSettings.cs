using System.Collections.Generic;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class ConstructionSettings
{
	[ContentSerializer(CollectionItemName = "ConstructionID")]
	public List<string> Doors;

	[ContentSerializer(CollectionItemName = "ConstructionID")]
	public List<string> ConstructedContainers;

	[ContentSerializer(CollectionItemName = "ConstructionID")]
	public List<string> Torches;

	[ContentSerializer(CollectionItemName = "ConstructionID")]
	public List<string> Fences;

	[ContentSerializer(CollectionItemName = "ConstructionID")]
	public List<string> Wells;

	[ContentSerializer(CollectionItemName = "ConstructionID")]
	public List<string> Troughs;

	[ContentSerializer(CollectionItemName = "ConstructionID")]
	public List<string> AlarmBells;

	[ContentSerializer(CollectionItemName = "ConstructionID")]
	public List<string> SkullPikes;

	public string DefaultFloorConstructionID;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "ConstructionFloorPair")]
	public Dictionary<string, string> ConstructionToMatchingFloorID;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "ConvertConstructionIDToNaturalTerrain")]
	public List<string> ConvertToNaturalTerrainIDs;

	[ContentSerializer(CollectionItemName = "SpriteID")]
	public SpriteDesc[] GoblinTunnelSprite;

	public static ConstructionSettings ParseXML(string path)
	{
		ConstructionSettings constructionSettings = new ConstructionSettings();
		constructionSettings.Doors = new List<string>();
		constructionSettings.ConstructedContainers = new List<string>();
		constructionSettings.Torches = new List<string>();
		constructionSettings.Fences = new List<string>();
		constructionSettings.Wells = new List<string>();
		constructionSettings.Troughs = new List<string>();
		constructionSettings.AlarmBells = new List<string>();
		constructionSettings.SkullPikes = new List<string>();
		constructionSettings.ConstructionToMatchingFloorID = new Dictionary<string, string>();
		constructionSettings.ConvertToNaturalTerrainIDs = new List<string>();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "Doors":
				foreach (XmlNode item in childNode)
				{
					if (item.Name == "ConstructionID")
					{
						constructionSettings.Doors.Add(item.InnerText);
					}
				}
				break;
			case "ConstructedContainers":
				foreach (XmlNode item2 in childNode)
				{
					if (item2.Name == "ConstructionID")
					{
						constructionSettings.ConstructedContainers.Add(item2.InnerText);
					}
				}
				break;
			case "Torches":
				foreach (XmlNode item3 in childNode)
				{
					if (item3.Name == "ConstructionID")
					{
						constructionSettings.Torches.Add(item3.InnerText);
					}
				}
				break;
			case "Fences":
				foreach (XmlNode item4 in childNode)
				{
					if (item4.Name == "ConstructionID")
					{
						constructionSettings.Fences.Add(item4.InnerText);
					}
				}
				break;
			case "Wells":
				foreach (XmlNode item5 in childNode)
				{
					if (item5.Name == "ConstructionID")
					{
						constructionSettings.Wells.Add(item5.InnerText);
					}
				}
				break;
			case "Troughs":
				foreach (XmlNode item6 in childNode)
				{
					if (item6.Name == "ConstructionID")
					{
						constructionSettings.Troughs.Add(item6.InnerText);
					}
				}
				break;
			case "AlarmBells":
				foreach (XmlNode item7 in childNode)
				{
					if (item7.Name == "ConstructionID")
					{
						constructionSettings.AlarmBells.Add(item7.InnerText);
					}
				}
				break;
			case "SkullPikes":
				foreach (XmlNode item8 in childNode)
				{
					if (item8.Name == "ConstructionID")
					{
						constructionSettings.SkullPikes.Add(item8.InnerText);
					}
				}
				break;
			case "DefaultFloorConstructionID":
				constructionSettings.DefaultFloorConstructionID = childNode.InnerText;
				break;
			case "ConstructionFloorPair":
				ParseXMLHelper.StringStringDictionary(childNode, constructionSettings.ConstructionToMatchingFloorID);
				break;
			case "ConvertConstructionIDToNaturalTerrain":
				constructionSettings.ConvertToNaturalTerrainIDs.Add(childNode.InnerText);
				break;
			case "GoblinTunnelSprite":
				constructionSettings.GoblinTunnelSprite = ParseXMLHelper.SpriteDescArray(childNode);
				break;
			}
		}
		return constructionSettings;
	}
}
