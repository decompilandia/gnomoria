using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class BodySectionTilesDef
{
	public BodySectionTileDef BodyTiles;

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "MaleDecoration")]
	public List<BodySectionTileDef> MaleDecorations = null;

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "FemaleDecoration")]
	public List<BodySectionTileDef> FemaleDecorations = null;

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "NeuterDecoration")]
	public List<BodySectionTileDef> NeuterDecorations = null;

	public float DrawOrder;

	public Vector2 Offset;

	public static BodySectionTilesDef ParseXML(XmlNode xmlNode)
	{
		BodySectionTilesDef bodySectionTilesDef = new BodySectionTilesDef();
		List<BodySectionTileDef> list = new List<BodySectionTileDef>();
		List<BodySectionTileDef> list2 = new List<BodySectionTileDef>();
		List<BodySectionTileDef> list3 = new List<BodySectionTileDef>();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "BodyTiles":
				bodySectionTilesDef.BodyTiles = BodySectionTileDef.ParseXML(childNode);
				break;
			case "MaleDecoration":
				list.Add(BodySectionTileDef.ParseXML(childNode));
				break;
			case "FemaleDecoration":
				list2.Add(BodySectionTileDef.ParseXML(childNode));
				break;
			case "NeuterDecoration":
				list3.Add(BodySectionTileDef.ParseXML(childNode));
				break;
			case "DrawOrder":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					bodySectionTilesDef.DrawOrder = result;
				}
				break;
			}
			case "Offset":
				ParseXMLHelper.Vector2(childNode, out bodySectionTilesDef.Offset);
				break;
			}
		}
		if (list.Count > 0)
		{
			bodySectionTilesDef.MaleDecorations = list;
		}
		if (list2.Count > 0)
		{
			bodySectionTilesDef.FemaleDecorations = list2;
		}
		if (list3.Count > 0)
		{
			bodySectionTilesDef.NeuterDecorations = list3;
		}
		return bodySectionTilesDef;
	}
}
