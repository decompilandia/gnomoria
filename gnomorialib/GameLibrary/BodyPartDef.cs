using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class BodyPartDef
{
	public const string BODYPARTID_NONE = "BODYPARTID_NONE";

	[ContentSerializer(Optional = true)]
	public string ID;

	public string Name;

	public string MaterialID;

	[ContentSerializer(Optional = true)]
	public int TemplateMaterialIndex = -1;

	[ContentSerializer(Optional = true)]
	public BodyFunction BodyFunction = BodyFunction.None;

	[ContentSerializer(Optional = true)]
	public BodyPartProperty BodyProperties = BodyPartProperty.None;

	[ContentSerializer(Optional = true)]
	public float Thickness = 1f;

	[ContentSerializer(Optional = true)]
	public float ToHitWeight = 1f;

	[ContentSerializer(Optional = true)]
	public string HarvestedItem = "ITEMID_NONE";

	[ContentSerializer(Optional = true)]
	public int HarvestedQuantity = 1;

	[ContentSerializer(Optional = true)]
	public bool Symmetrical = false;

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "Contains")]
	public List<BodyPartDef> ContainedParts = new List<BodyPartDef>();

	[ContentSerializer(Optional = true)]
	public NaturalWeaponDef NaturalWeapon = null;

	public static BodyPartDef ParseXML(XmlNode xmlNode)
	{
		BodyPartDef bodyPartDef = new BodyPartDef();
		bodyPartDef.ContainedParts = new List<BodyPartDef>();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "ID":
				bodyPartDef.ID = childNode.InnerText;
				break;
			case "Name":
				bodyPartDef.Name = childNode.InnerText;
				break;
			case "MaterialID":
				bodyPartDef.MaterialID = childNode.InnerText;
				break;
			case "TemplateMaterialIndex":
			{
				if (int.TryParse(childNode.InnerText, out var result5))
				{
					bodyPartDef.TemplateMaterialIndex = result5;
				}
				break;
			}
			case "BodyFunction":
			{
				if (Enum.TryParse<BodyFunction>(childNode.InnerText, out var result2))
				{
					bodyPartDef.BodyFunction = result2;
				}
				break;
			}
			case "BodyProperties":
			{
				string[] array = childNode.InnerText.Split(',');
				string[] array2 = array;
				foreach (string text in array2)
				{
					if (Enum.TryParse<BodyPartProperty>(text.Trim(), out var result7))
					{
						bodyPartDef.BodyProperties |= result7;
					}
				}
				break;
			}
			case "Thickness":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result6))
				{
					bodyPartDef.Thickness = result6;
				}
				break;
			}
			case "ToHitWeight":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result4))
				{
					bodyPartDef.ToHitWeight = result4;
				}
				break;
			}
			case "HarvestedItem":
				bodyPartDef.HarvestedItem = childNode.InnerText;
				break;
			case "HarvestedQuantity":
			{
				if (int.TryParse(childNode.InnerText, out var result3))
				{
					bodyPartDef.HarvestedQuantity = result3;
				}
				break;
			}
			case "Symmetrical":
			{
				if (bool.TryParse(childNode.InnerText, out var result))
				{
					bodyPartDef.Symmetrical = result;
				}
				break;
			}
			case "Contains":
				bodyPartDef.ContainedParts.Add(ParseXML(childNode));
				break;
			case "NaturalWeapon":
				bodyPartDef.NaturalWeapon = NaturalWeaponDef.ParseXML(childNode);
				break;
			}
		}
		return bodyPartDef;
	}
}
