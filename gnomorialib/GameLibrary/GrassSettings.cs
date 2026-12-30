using System.Collections.Generic;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class GrassSettings
{
	[ContentSerializer(FlattenContent = true, CollectionItemName = "WeightedSpriteID")]
	public List<WeightedSprite> SpriteIDs;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "WeightedDetailSpriteID")]
	public List<WeightedSprite> Details;

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "StateSprite")]
	public Dictionary<string, SpriteDesc[]> StateSprites = null;

	[ContentSerializer(Optional = true)]
	public string GrassMaterialID = "Grass";

	public string GrownOnMaterialID;

	public void AddGrassSettings(GrassSettings newGrassSettings)
	{
		SpriteIDs.AddRange(newGrassSettings.SpriteIDs);
		Details.AddRange(newGrassSettings.Details);
	}

	public static GrassSettings ParseXML(string path)
	{
		GrassSettings grassSettings = new GrassSettings();
		grassSettings.SpriteIDs = new List<WeightedSprite>();
		grassSettings.Details = new List<WeightedSprite>();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "WeightedSpriteID":
				grassSettings.SpriteIDs.Add(WeightedSprite.ParseXML(childNode));
				break;
			case "WeightedDetailSpriteID":
				grassSettings.Details.Add(WeightedSprite.ParseXML(childNode));
				break;
			case "StateSprite":
				if (grassSettings.StateSprites == null)
				{
					grassSettings.StateSprites = new Dictionary<string, SpriteDesc[]>();
				}
				ParseXMLHelper.StateSprite(childNode, grassSettings.StateSprites);
				break;
			case "GrassMaterialID":
				grassSettings.GrassMaterialID = childNode.InnerText;
				break;
			case "GrownOnMaterialID":
				grassSettings.GrownOnMaterialID = childNode.InnerText;
				break;
			}
		}
		return grassSettings;
	}
}
