using System.Globalization;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class StartingItem
{
	public string ItemID;

	[ContentSerializer(Optional = true)]
	public float Weight = 1f;

	public static StartingItem ParseXML(XmlNode xmlNode)
	{
		StartingItem startingItem = new StartingItem();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "ItemID":
				startingItem.ItemID = childNode.InnerText;
				break;
			case "Weight":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					startingItem.Weight = result;
				}
				break;
			}
			}
		}
		return startingItem;
	}
}
