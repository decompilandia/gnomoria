using System.Collections.Generic;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class MechanismSettings
{
	[ContentSerializer(CollectionItemName = "MechanismID")]
	public List<string> Axles;

	[ContentSerializer(CollectionItemName = "MechanismID")]
	public List<string> Switches;

	[ContentSerializer(CollectionItemName = "MechanismID")]
	public List<string> Traps;

	[ContentSerializer(CollectionItemName = "MechanismID")]
	public List<string> MechanicalWalls;

	[ContentSerializer(CollectionItemName = "MechanismID")]
	public List<string> Hatches;

	[ContentSerializer(CollectionItemName = "MechanismID")]
	public List<string> Pumps;

	[ContentSerializer(CollectionItemName = "MechanismID")]
	public List<string> Handcranks;

	[ContentSerializer(CollectionItemName = "MechanismID")]
	public List<string> SteamEngines;

	[ContentSerializer(CollectionItemName = "MechanismID")]
	public List<string> Windmills;

	public Dictionary<string, string> ConstructionIDToMechanismID;

	public Dictionary<string, string> MechanismIDToTrapID;

	public static MechanismSettings ParseXML(string path)
	{
		MechanismSettings mechanismSettings = new MechanismSettings();
		mechanismSettings.Axles = new List<string>();
		mechanismSettings.Switches = new List<string>();
		mechanismSettings.Traps = new List<string>();
		mechanismSettings.MechanicalWalls = new List<string>();
		mechanismSettings.Hatches = new List<string>();
		mechanismSettings.Pumps = new List<string>();
		mechanismSettings.Handcranks = new List<string>();
		mechanismSettings.SteamEngines = new List<string>();
		mechanismSettings.Windmills = new List<string>();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "Axles":
				foreach (XmlNode item in childNode)
				{
					if (item.Name == "MechanismID")
					{
						mechanismSettings.Axles.Add(item.InnerText);
					}
				}
				break;
			case "Switches":
				foreach (XmlNode item2 in childNode)
				{
					if (item2.Name == "MechanismID")
					{
						mechanismSettings.Switches.Add(item2.InnerText);
					}
				}
				break;
			case "Traps":
				foreach (XmlNode item3 in childNode)
				{
					if (item3.Name == "MechanismID")
					{
						mechanismSettings.Traps.Add(item3.InnerText);
					}
				}
				break;
			case "MechanicalWalls":
				foreach (XmlNode item4 in childNode)
				{
					if (item4.Name == "MechanismID")
					{
						mechanismSettings.MechanicalWalls.Add(item4.InnerText);
					}
				}
				break;
			case "Hatches":
				foreach (XmlNode item5 in childNode)
				{
					if (item5.Name == "MechanismID")
					{
						mechanismSettings.Hatches.Add(item5.InnerText);
					}
				}
				break;
			case "Pumps":
				foreach (XmlNode item6 in childNode)
				{
					if (item6.Name == "MechanismID")
					{
						mechanismSettings.Pumps.Add(item6.InnerText);
					}
				}
				break;
			case "Handcranks":
				foreach (XmlNode item7 in childNode)
				{
					if (item7.Name == "MechanismID")
					{
						mechanismSettings.Handcranks.Add(item7.InnerText);
					}
				}
				break;
			case "SteamEngines":
				foreach (XmlNode item8 in childNode)
				{
					if (item8.Name == "MechanismID")
					{
						mechanismSettings.SteamEngines.Add(item8.InnerText);
					}
				}
				break;
			case "Windmills":
				foreach (XmlNode item9 in childNode)
				{
					if (item9.Name == "MechanismID")
					{
						mechanismSettings.Windmills.Add(item9.InnerText);
					}
				}
				break;
			case "ConstructionIDToMechanismID":
				mechanismSettings.ConstructionIDToMechanismID = new Dictionary<string, string>();
				foreach (XmlNode childNode2 in childNode.ChildNodes)
				{
					if (childNode2.Name == "Item")
					{
						ParseXMLHelper.StringStringDictionary(childNode2, mechanismSettings.ConstructionIDToMechanismID);
					}
				}
				break;
			case "MechanismIDToTrapID":
				mechanismSettings.MechanismIDToTrapID = new Dictionary<string, string>();
				foreach (XmlNode childNode3 in childNode.ChildNodes)
				{
					if (childNode3.Name == "Item")
					{
						ParseXMLHelper.StringStringDictionary(childNode3, mechanismSettings.MechanismIDToTrapID);
					}
				}
				break;
			}
		}
		return mechanismSettings;
	}
}
