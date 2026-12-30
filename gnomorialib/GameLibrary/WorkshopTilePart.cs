using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class WorkshopTilePart
{
	public string SpriteID;

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "SpriteIDByMaterialID")]
	public Dictionary<string, string> SpriteIDByMaterialID = new Dictionary<string, string>();

	[ContentSerializer(Optional = true)]
	public CameraOrientation Orientation = CameraOrientation.Count;

	[ContentSerializer(Optional = true)]
	public int MaterialIndex = -1;

	[ContentSerializer(Optional = true)]
	public Vector4 FixedMaterialColor = SpriteDef.NoTintVector;

	[ContentSerializer(Optional = true)]
	public Vector2 Offset = new Vector2(0f, 0f);

	public static WorkshopTilePart ParseXML(XmlNode xmlNode)
	{
		WorkshopTilePart workshopTilePart = new WorkshopTilePart();
		foreach (XmlNode item in xmlNode)
		{
			switch (item.Name)
			{
			case "SpriteID":
				workshopTilePart.SpriteID = item.InnerText;
				break;
			case "SpriteIDByMaterialID":
				ParseXMLHelper.StringStringDictionary(item, workshopTilePart.SpriteIDByMaterialID);
				break;
			case "Orientation":
			{
				if (Enum.TryParse<CameraOrientation>(item.InnerText, out var result))
				{
					workshopTilePart.Orientation = result;
				}
				break;
			}
			case "MaterialIndex":
			{
				if (int.TryParse(item.InnerText, out var result2))
				{
					workshopTilePart.MaterialIndex = result2;
				}
				break;
			}
			case "FixedMaterialColor":
			{
				if (ParseXMLHelper.Vector4(item, out var vector2))
				{
					workshopTilePart.FixedMaterialColor = vector2;
				}
				break;
			}
			case "Offset":
			{
				if (ParseXMLHelper.Vector2(item, out var vector))
				{
					workshopTilePart.Offset = vector;
				}
				break;
			}
			}
		}
		return workshopTilePart;
	}

	public string GetTileID(string materialID)
	{
		if (SpriteIDByMaterialID.TryGetValue(materialID, out var value))
		{
			return value;
		}
		return SpriteID;
	}
}
