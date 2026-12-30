using System.Collections.Generic;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class MantSettings
{
	[ContentSerializer(FlattenContent = true, CollectionItemName = "DesirableItemID")]
	public List<string> DesirableItemIDs;

	public void AddMantSettings(MantSettings newMantSettings)
	{
		foreach (string desirableItemID in newMantSettings.DesirableItemIDs)
		{
			if (!DesirableItemIDs.Contains(desirableItemID))
			{
				DesirableItemIDs.Add(desirableItemID);
			}
		}
	}

	public static MantSettings ParseXML(string path)
	{
		MantSettings mantSettings = new MantSettings();
		mantSettings.DesirableItemIDs = new List<string>();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			string name = childNode.Name;
			if (name != null && name == "DesirableItemID")
			{
				mantSettings.DesirableItemIDs.Add(childNode.InnerText);
			}
		}
		return mantSettings;
	}
}
