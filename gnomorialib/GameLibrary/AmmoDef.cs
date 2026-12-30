using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class AmmoDef
{
	public const string AMMOID_NONE = "AMMOID_NONE";

	public string AmmoID;

	[ContentSerializer(Optional = true)]
	public float WeaponSize = 1f;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "Damage")]
	public DamageType[] DamageTypes;

	[ContentSerializer(Optional = true)]
	public float Point = 0f;

	[ContentSerializer(Optional = true)]
	public float Edge = 0f;

	[ContentSerializer(Optional = true)]
	public float BluntModifier = 1f;

	[ContentSerializer(Optional = true)]
	public float VelocityModifier = 1f;

	public static AmmoDef ParseXML(XmlNode xmlNode)
	{
		AmmoDef ammoDef = new AmmoDef();
		List<DamageType> list = new List<DamageType>();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "AmmoID":
				ammoDef.AmmoID = childNode.InnerText;
				break;
			case "WeaponSize":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
				{
					ammoDef.WeaponSize = result2;
				}
				break;
			}
			case "Damage":
			{
				if (Enum.TryParse<DamageType>(childNode.InnerText, out var result4))
				{
					list.Add(result4);
				}
				break;
			}
			case "Point":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result6))
				{
					ammoDef.Point = result6;
				}
				break;
			}
			case "Edge":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result5))
				{
					ammoDef.Edge = result5;
				}
				break;
			}
			case "BluntModifier":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result3))
				{
					ammoDef.BluntModifier = result3;
				}
				break;
			}
			case "VelocityModifier":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					ammoDef.VelocityModifier = result;
				}
				break;
			}
			}
		}
		ammoDef.DamageTypes = list.ToArray();
		return ammoDef;
	}
}
