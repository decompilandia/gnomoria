using System.Collections.Generic;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class LiquidSettings
{
	[ContentSerializer(FlattenContent = true, CollectionItemName = "MaterialIDToLiquidID")]
	public Dictionary<string, string> MaterialIDToLiquidIDs;

	public void AddLiquidSettings(LiquidSettings liquidSettings)
	{
		foreach (KeyValuePair<string, string> materialIDToLiquidID in liquidSettings.MaterialIDToLiquidIDs)
		{
			if (!MaterialIDToLiquidIDs.ContainsKey(materialIDToLiquidID.Key))
			{
				MaterialIDToLiquidIDs.Add(materialIDToLiquidID.Key, materialIDToLiquidID.Value);
			}
		}
	}

	public static LiquidSettings ParseXML(string path)
	{
		LiquidSettings liquidSettings = new LiquidSettings();
		liquidSettings.MaterialIDToLiquidIDs = new Dictionary<string, string>();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			string name = childNode.Name;
			if (name != null && name == "MaterialIDToLiquidID")
			{
				ParseXMLHelper.StringStringDictionary(childNode, liquidSettings.MaterialIDToLiquidIDs);
			}
		}
		return liquidSettings;
	}

	public string MaterialIDToLiquidID(string materialID)
	{
		if (MaterialIDToLiquidIDs.TryGetValue(materialID, out var value))
		{
			return value;
		}
		return "LIQUIDID_NONE";
	}
}
