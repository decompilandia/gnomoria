using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class BodySectionDef
{
	public string Name;

	public string BodyPartID;

	public string MaterialID;

	[ContentSerializer(Optional = true)]
	public int TemplateMaterialIndex = -1;

	[ContentSerializer(Optional = true)]
	public uint TemplatePartsQuantity = 0u;

	public float ToHitWeight;

	[ContentSerializer(Optional = true)]
	public bool Limb = true;

	[ContentSerializer(Optional = true)]
	public bool Connection = false;

	[ContentSerializer(Optional = true)]
	public bool Symmetrical = false;

	[ContentSerializer(Optional = true)]
	public EquipmentType EquipType = EquipmentType.None;

	[ContentSerializer(Optional = true)]
	public bool Hand = false;

	[ContentSerializer(Optional = true)]
	public BodySectionTilesDef Tile = null;

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "ConnectsTo")]
	public List<BodySectionDef> ConnectedSections;

	public static BodySectionDef ParseXML(XmlNode xmlNode)
	{
		BodySectionDef bodySectionDef = new BodySectionDef();
		bodySectionDef.ConnectedSections = new List<BodySectionDef>();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "Name":
				bodySectionDef.Name = childNode.InnerText;
				break;
			case "BodyPartID":
				bodySectionDef.BodyPartID = childNode.InnerText;
				break;
			case "MaterialID":
				bodySectionDef.MaterialID = childNode.InnerText;
				break;
			case "TemplateMaterialIndex":
			{
				if (int.TryParse(childNode.InnerText, out var result6))
				{
					bodySectionDef.TemplateMaterialIndex = result6;
				}
				break;
			}
			case "TemplatePartsQuantity":
			{
				if (uint.TryParse(childNode.InnerText, out var result3))
				{
					bodySectionDef.TemplatePartsQuantity = result3;
				}
				break;
			}
			case "ToHitWeight":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result8))
				{
					bodySectionDef.ToHitWeight = result8;
				}
				break;
			}
			case "Limb":
			{
				if (bool.TryParse(childNode.InnerText, out var result7))
				{
					bodySectionDef.Limb = result7;
				}
				break;
			}
			case "Connection":
			{
				if (bool.TryParse(childNode.InnerText, out var result5))
				{
					bodySectionDef.Connection = result5;
				}
				break;
			}
			case "Symmetrical":
			{
				if (bool.TryParse(childNode.InnerText, out var result4))
				{
					bodySectionDef.Symmetrical = result4;
				}
				break;
			}
			case "EquipType":
			{
				if (Enum.TryParse<EquipmentType>(childNode.InnerText, out var result2))
				{
					bodySectionDef.EquipType = result2;
				}
				break;
			}
			case "Hand":
			{
				if (bool.TryParse(childNode.InnerText, out var result))
				{
					bodySectionDef.Hand = result;
				}
				break;
			}
			case "Tile":
				bodySectionDef.Tile = BodySectionTilesDef.ParseXML(childNode);
				break;
			case "ConnectsTo":
				bodySectionDef.ConnectedSections.Add(ParseXML(childNode));
				break;
			}
		}
		return bodySectionDef;
	}

	public uint RecursivePartsQuantity()
	{
		uint num = TemplatePartsQuantity;
		foreach (BodySectionDef connectedSection in ConnectedSections)
		{
			num += connectedSection.RecursivePartsQuantity();
		}
		if (Symmetrical)
		{
			num *= 2;
		}
		return num;
	}
}
