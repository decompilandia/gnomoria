using System.Collections.Generic;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class GoblinSettings
{
	[ContentSerializer(FlattenContent = true, CollectionItemName = "DesirableItemID")]
	public List<string> DesirableItemIDs;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "MaterialID")]
	public List<string> MaterialIDs;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "InsultAmount")]
	public Dictionary<string, uint> InsultAmounts;

	public void AddGoblinSettings(GoblinSettings newGoblinSettings)
	{
		foreach (string desirableItemID in newGoblinSettings.DesirableItemIDs)
		{
			if (!DesirableItemIDs.Contains(desirableItemID))
			{
				DesirableItemIDs.Add(desirableItemID);
			}
		}
		foreach (string materialID in newGoblinSettings.MaterialIDs)
		{
			if (!MaterialIDs.Contains(materialID))
			{
				MaterialIDs.Add(materialID);
			}
		}
		foreach (KeyValuePair<string, uint> insultAmount in newGoblinSettings.InsultAmounts)
		{
			if (!InsultAmounts.ContainsKey(insultAmount.Key))
			{
				InsultAmounts.Add(insultAmount.Key, insultAmount.Value);
			}
		}
	}

	public static GoblinSettings ParseXML(string path)
	{
		GoblinSettings goblinSettings = new GoblinSettings();
		goblinSettings.DesirableItemIDs = new List<string>();
		goblinSettings.MaterialIDs = new List<string>();
		goblinSettings.InsultAmounts = new Dictionary<string, uint>();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "DesirableItemID":
				goblinSettings.DesirableItemIDs.Add(childNode.InnerText);
				break;
			case "MaterialID":
				goblinSettings.MaterialIDs.Add(childNode.InnerText);
				break;
			case "InsultAmount":
				ReadInsultAmount(childNode, goblinSettings.InsultAmounts);
				break;
			}
		}
		return goblinSettings;
	}

	private static void ReadInsultAmount(XmlNode xmlNode, Dictionary<string, uint> insultAmounts)
	{
		string text = null;
		uint num = 0u;
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "Key":
				text = childNode.InnerText;
				break;
			case "Value":
			{
				if (uint.TryParse(childNode.InnerText, out var result))
				{
					num = result;
				}
				break;
			}
			}
		}
		if (text != null && num != 0)
		{
			insultAmounts.Add(text, num);
		}
	}
}
