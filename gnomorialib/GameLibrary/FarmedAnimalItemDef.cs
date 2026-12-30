using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class FarmedAnimalItemDef
{
	public string ItemID;

	public string MaterialID;

	public int Quantity;

	public float RegrowRateMin;

	public float RegrowRateMax;

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "Gender")]
	public GenderType[] Genders;

	public static FarmedAnimalItemDef ParseXML(XmlNode xmlNode)
	{
		FarmedAnimalItemDef farmedAnimalItemDef = new FarmedAnimalItemDef();
		List<GenderType> list = new List<GenderType>();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			float result3;
			switch (childNode.Name)
			{
			case "ItemID":
				farmedAnimalItemDef.ItemID = childNode.InnerText;
				break;
			case "MaterialID":
				farmedAnimalItemDef.MaterialID = childNode.InnerText;
				break;
			case "Quantity":
			{
				if (int.TryParse(childNode.InnerText, out var result2))
				{
					farmedAnimalItemDef.Quantity = result2;
				}
				break;
			}
			case "RegrowRateMin":
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out result3))
				{
					farmedAnimalItemDef.RegrowRateMin = result3;
				}
				break;
			case "RegrowRateMax":
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out result3))
				{
					farmedAnimalItemDef.RegrowRateMax = result3;
				}
				break;
			case "Gender":
			{
				if (Enum.TryParse<GenderType>(childNode.InnerText, out var result))
				{
					list.Add(result);
				}
				break;
			}
			}
		}
		farmedAnimalItemDef.Genders = list.ToArray();
		return farmedAnimalItemDef;
	}
}
