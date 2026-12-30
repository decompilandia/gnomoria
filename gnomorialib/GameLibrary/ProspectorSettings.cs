using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class ProspectorSettings
{
	public string MetalSliverItemID;

	[ContentSerializer(CollectionItemName = "WeightedMaterialIDs")]
	public Dictionary<MaterialType, List<WeightedMaterial>> WeightedMaterialIDsByMaterialType;

	public string SilicaItemID;

	public string SilicaMaterialID;

	public void AddProspectorSettings(ProspectorSettings newProspectorSettings)
	{
		foreach (KeyValuePair<MaterialType, List<WeightedMaterial>> item in newProspectorSettings.WeightedMaterialIDsByMaterialType)
		{
			if (WeightedMaterialIDsByMaterialType.TryGetValue(item.Key, out var value))
			{
				foreach (WeightedMaterial item2 in item.Value)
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
				WeightedMaterialIDsByMaterialType.Add(item.Key, new List<WeightedMaterial>(item.Value));
			}
		}
	}

	public static ProspectorSettings ParseXML(string path)
	{
		ProspectorSettings prospectorSettings = new ProspectorSettings();
		prospectorSettings.WeightedMaterialIDsByMaterialType = new Dictionary<MaterialType, List<WeightedMaterial>>();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "MetalSliverItemID":
				prospectorSettings.MetalSliverItemID = childNode.InnerText;
				break;
			case "WeightedMaterialIDsByMaterialType":
				foreach (XmlNode childNode2 in childNode.ChildNodes)
				{
					if (childNode2.Name == "WeightedMaterialIDs")
					{
						ParseWeightedMaterialIDs(childNode2, prospectorSettings.WeightedMaterialIDsByMaterialType);
					}
				}
				break;
			case "SilicaItemID":
				prospectorSettings.SilicaItemID = childNode.InnerText;
				break;
			case "SilicaMaterialID":
				prospectorSettings.SilicaMaterialID = childNode.InnerText;
				break;
			}
		}
		return prospectorSettings;
	}

	private static void ParseWeightedMaterialIDs(XmlNode xmlNode, Dictionary<MaterialType, List<WeightedMaterial>> weightedMaterialIDsByMaterialType)
	{
		bool flag = false;
		bool flag2 = false;
		MaterialType result = MaterialType.Air;
		List<WeightedMaterial> list = new List<WeightedMaterial>();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "Key":
				if (Enum.TryParse<MaterialType>(childNode.InnerText, out result))
				{
					flag = true;
				}
				break;
			case "Value":
				flag2 = true;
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
		if (flag && flag2)
		{
			weightedMaterialIDsByMaterialType.Add(result, list);
		}
	}
}
