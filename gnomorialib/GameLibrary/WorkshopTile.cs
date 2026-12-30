using System.Collections.Generic;
using System.Xml;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class WorkshopTile
{
	public Vector2 Position;

	[ContentSerializer(FlattenContent = true, Optional = true, CollectionItemName = "Part")]
	public WorkshopTilePart[] TileParts;

	public static WorkshopTile ParseXML(XmlNode xmlNode)
	{
		WorkshopTile workshopTile = new WorkshopTile();
		List<WorkshopTilePart> list = new List<WorkshopTilePart>();
		foreach (XmlNode item in xmlNode)
		{
			switch (item.Name)
			{
			case "Position":
			{
				if (ParseXMLHelper.Vector2(item, out var vector))
				{
					workshopTile.Position = vector;
				}
				break;
			}
			case "Part":
				list.Add(WorkshopTilePart.ParseXML(item));
				break;
			}
		}
		workshopTile.TileParts = list.ToArray();
		return workshopTile;
	}
}
