using System.Globalization;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class WeightedItem
{
	public string ItemID;

	[ContentSerializer(Optional = true)]
	public float Weight = 1f;

	public static WeightedItem ParseXML(XmlNode xmlNode)
	{
		WeightedItem weightedItem = new WeightedItem();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "ItemID":
				weightedItem.ItemID = childNode.InnerText;
				break;
			case "Weight":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					weightedItem.Weight = result;
				}
				break;
			}
			}
		}
		return weightedItem;
	}
}
