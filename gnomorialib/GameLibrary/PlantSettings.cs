using System.Collections.Generic;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class PlantSettings
{
	[ContentSerializer(FlattenContent = true, CollectionItemName = "MaterialIDToPlantID")]
	public Dictionary<string, string> MaterialIDToPlantIDs;

	public void AddPlantSettings(PlantSettings plantSettings)
	{
		foreach (KeyValuePair<string, string> materialIDToPlantID in plantSettings.MaterialIDToPlantIDs)
		{
			if (!MaterialIDToPlantIDs.ContainsKey(materialIDToPlantID.Key))
			{
				MaterialIDToPlantIDs.Add(materialIDToPlantID.Key, materialIDToPlantID.Value);
			}
		}
	}

	public static PlantSettings ParseXML(string path)
	{
		PlantSettings plantSettings = new PlantSettings();
		plantSettings.MaterialIDToPlantIDs = new Dictionary<string, string>();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			string name = childNode.Name;
			if (name != null && name == "MaterialIDToPlantID")
			{
				ParseXMLHelper.StringStringDictionary(childNode, plantSettings.MaterialIDToPlantIDs);
			}
		}
		return plantSettings;
	}

	public string MaterialIDToPlantID(string materialID)
	{
		if (MaterialIDToPlantIDs.TryGetValue(materialID, out var value))
		{
			return value;
		}
		return "PLANTID_NONE";
	}
}
