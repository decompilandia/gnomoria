using System;
using System.Globalization;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class TradeGood
{
	[ContentSerializer(Optional = true)]
	public string RaceID = "RACEID_NONE";

	[ContentSerializer(Optional = true)]
	public GenderType Gender = GenderType.Neuter;

	[ContentSerializer(Optional = true)]
	public string ItemID = "ITEMID_NONE";

	[ContentSerializer(Optional = true)]
	public string MaterialID = "MATERIALID_NONE";

	[ContentSerializer(Optional = true)]
	public ItemQuality Quality = ItemQuality.Average;

	[ContentSerializer(Optional = true)]
	public uint FixedValue = 0u;

	public int Min;

	public int Max;

	[ContentSerializer(Optional = true)]
	public float Chance = 1f;

	public static TradeGood ParseXML(XmlNode xmlNode)
	{
		TradeGood tradeGood = new TradeGood();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "RaceID":
				tradeGood.RaceID = childNode.InnerText;
				break;
			case "Gender":
			{
				if (Enum.TryParse<GenderType>(childNode.InnerText, out var result5))
				{
					tradeGood.Gender = result5;
				}
				break;
			}
			case "ItemID":
				tradeGood.ItemID = childNode.InnerText;
				break;
			case "MaterialID":
				tradeGood.MaterialID = childNode.InnerText;
				break;
			case "Quality":
			{
				if (Enum.TryParse<ItemQuality>(childNode.InnerText, out var result6))
				{
					tradeGood.Quality = result6;
				}
				break;
			}
			case "FixedValue":
			{
				if (uint.TryParse(childNode.InnerText, out var result4))
				{
					tradeGood.FixedValue = result4;
				}
				break;
			}
			case "Min":
			{
				if (int.TryParse(childNode.InnerText, out var result3))
				{
					tradeGood.Min = result3;
				}
				break;
			}
			case "Max":
			{
				if (int.TryParse(childNode.InnerText, out var result2))
				{
					tradeGood.Max = result2;
				}
				break;
			}
			case "Chance":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					tradeGood.Chance = result;
				}
				break;
			}
			}
		}
		return tradeGood;
	}
}
