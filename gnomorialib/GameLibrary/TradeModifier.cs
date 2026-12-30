using System.Globalization;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class TradeModifier
{
	public string ItemID;

	[ContentSerializer(Optional = true)]
	public float BuyModifier = 1f;

	[ContentSerializer(Optional = true)]
	public float SellModifier = 1f;

	public static TradeModifier ParseXML(XmlNode xmlNode)
	{
		TradeModifier tradeModifier = new TradeModifier();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			float result;
			switch (childNode.Name)
			{
			case "ItemID":
				tradeModifier.ItemID = childNode.InnerText;
				break;
			case "BuyModifier":
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
				{
					tradeModifier.BuyModifier = result;
				}
				break;
			case "SellModifier":
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
				{
					tradeModifier.SellModifier = result;
				}
				break;
			}
		}
		return tradeModifier;
	}
}
