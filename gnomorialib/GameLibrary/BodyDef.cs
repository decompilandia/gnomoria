using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class BodyDef
{
	public string ID;

	[ContentSerializer(Optional = true)]
	public bool ShowEquipment = false;

	[ContentSerializer(Optional = true)]
	public string BaseSprite = "SPRITEID_NONE";

	[ContentSerializer(Optional = true)]
	public List<float> CorpseAngles = new List<float> { 90f, -90f };

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "AdditionalEquipmentSlot")]
	public List<EquipmentType> AdditionalEquipmentSlots = new List<EquipmentType>();

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "FarmedItem")]
	public List<FarmedAnimalItemDef> FarmedItems = new List<FarmedAnimalItemDef>();

	public BodySectionDef MainBody;

	public static BodyDef ParseXML(XmlNode xmlNode)
	{
		BodyDef bodyDef = new BodyDef();
		bodyDef.AdditionalEquipmentSlots = new List<EquipmentType>();
		bodyDef.FarmedItems = new List<FarmedAnimalItemDef>();
		List<float> list = new List<float>();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "ID":
				bodyDef.ID = childNode.InnerText;
				break;
			case "ShowEquipment":
			{
				if (bool.TryParse(childNode.InnerText, out var result2))
				{
					bodyDef.ShowEquipment = result2;
				}
				break;
			}
			case "BaseSprite":
				bodyDef.BaseSprite = childNode.InnerText;
				break;
			case "CorpseAngles":
			{
				string[] array = childNode.InnerText.Split(',');
				string[] array2 = array;
				foreach (string text in array2)
				{
					if (float.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result3))
					{
						list.Add(result3);
					}
				}
				break;
			}
			case "AdditionalEquipmentSlot":
			{
				if (Enum.TryParse<EquipmentType>(childNode.InnerText, out var result))
				{
					bodyDef.AdditionalEquipmentSlots.Add(result);
				}
				break;
			}
			case "FarmedItem":
				bodyDef.FarmedItems.Add(FarmedAnimalItemDef.ParseXML(childNode));
				break;
			case "MainBody":
				bodyDef.MainBody = BodySectionDef.ParseXML(childNode);
				break;
			}
		}
		if (list.Count > 0)
		{
			bodyDef.CorpseAngles = list;
		}
		return bodyDef;
	}
}
