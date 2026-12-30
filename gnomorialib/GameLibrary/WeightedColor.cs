using System.Globalization;
using System.Xml;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class WeightedColor
{
	[ContentSerializer(Optional = true)]
	public Vector4 Color = SpriteDef.NoTintVector;

	[ContentSerializer(Optional = true)]
	public float Weight = 1f;

	public static WeightedColor ParseXML(XmlNode xmlNode)
	{
		WeightedColor weightedColor = new WeightedColor();
		foreach (XmlNode item in xmlNode)
		{
			switch (item.Name)
			{
			case "Color":
				ParseXMLHelper.Vector4(item, out weightedColor.Color);
				break;
			case "Weight":
			{
				if (float.TryParse(item.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					weightedColor.Weight = result;
				}
				break;
			}
			}
		}
		return weightedColor;
	}
}
