using System.Collections.Generic;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class TerrainSprites
{
	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "StateSprite")]
	public Dictionary<string, SpriteDesc[]> StateSprites = null;

	public static TerrainSprites ParseXML(XmlNode node)
	{
		TerrainSprites terrainSprites = new TerrainSprites();
		if (!node.HasChildNodes)
		{
			return terrainSprites;
		}
		terrainSprites.StateSprites = new Dictionary<string, SpriteDesc[]>();
		foreach (XmlNode childNode in node.ChildNodes)
		{
			if (!(childNode.Name != "StateSprite"))
			{
				ParseXMLHelper.StateSprite(childNode, terrainSprites.StateSprites);
			}
		}
		return terrainSprites;
	}
}
