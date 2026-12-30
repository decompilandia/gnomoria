using System.Collections.Generic;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class StartingItemDef
{
	[ContentSerializer(Optional = true, FlattenContent = true)]
	public List<StartingItem> IDs;

	public string MaterialID;

	public static StartingItemDef ParseXML(XmlNode xmlNode)
	{
		StartingItemDef startingItemDef = new StartingItemDef();
		startingItemDef.IDs = new List<StartingItem>();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "Item":
				startingItemDef.IDs.Add(StartingItem.ParseXML(childNode));
				break;
			case "MaterialID":
				startingItemDef.MaterialID = childNode.InnerText;
				break;
			}
		}
		return startingItemDef;
	}
}
