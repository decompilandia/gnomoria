using System.Globalization;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class WeightedSprite
{
	public float Weight;

	[ContentSerializer(CollectionItemName = "SpriteID")]
	public SpriteDesc[] Sprites;

	public static WeightedSprite ParseXML(XmlNode xmlNode)
	{
		WeightedSprite weightedSprite = new WeightedSprite();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "Weight":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					weightedSprite.Weight = result;
				}
				break;
			}
			case "Sprites":
				weightedSprite.Sprites = ParseXMLHelper.SpriteDescArray(childNode);
				break;
			}
		}
		return weightedSprite;
	}
}
