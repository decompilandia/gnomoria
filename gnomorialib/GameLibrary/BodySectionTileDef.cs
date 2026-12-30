using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class BodySectionTileDef
{
	[ContentSerializer(FlattenContent = true, CollectionItemName = "TileDetails")]
	public List<BodySectionTileDetails> TileDetails = new List<BodySectionTileDetails>();

	public static BodySectionTileDef ParseXML(XmlNode xmlNode)
	{
		BodySectionTileDef bodySectionTileDef = new BodySectionTileDef();
		bodySectionTileDef.TileDetails = new List<BodySectionTileDetails>();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			string name = childNode.Name;
			if (name != null && name == "TileDetails")
			{
				bodySectionTileDef.TileDetails.Add(BodySectionTileDetails.ParseXML(childNode));
			}
		}
		return bodySectionTileDef;
	}

	public BodySectionTileDetails RandomTileDetails(Random rand)
	{
		float num = 0f;
		foreach (BodySectionTileDetails tileDetail in TileDetails)
		{
			num += tileDetail.Weight;
		}
		float num2 = (float)rand.NextDouble() * num;
		float num3 = 0f;
		foreach (BodySectionTileDetails tileDetail2 in TileDetails)
		{
			num3 += tileDetail2.Weight;
			if (num2 < num3)
			{
				return tileDetail2;
			}
		}
		return null;
	}
}
