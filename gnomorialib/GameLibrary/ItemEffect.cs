using System;
using System.Globalization;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class ItemEffect
{
	public ItemEffectType Effect;

	[ContentSerializer(Optional = true)]
	public float Amount = 1f;

	public static ItemEffect ParseXML(XmlNode xmlNode)
	{
		ItemEffect itemEffect = new ItemEffect();
		foreach (XmlNode item in xmlNode)
		{
			switch (item.Name)
			{
			case "Effect":
			{
				if (Enum.TryParse<ItemEffectType>(item.InnerText, out var result2))
				{
					itemEffect.Effect = result2;
				}
				break;
			}
			case "Amount":
			{
				if (float.TryParse(item.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					itemEffect.Amount = result;
				}
				break;
			}
			}
		}
		return itemEffect;
	}
}
