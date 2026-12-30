using System.Collections.Generic;
using System.Xml;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class BloodSettings
{
	public Vector4 Color;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "WeightedBigBloodSpriteID")]
	public List<WeightedSprite> BigBloodSpriteIDs;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "WeightedLittleBloodSpriteID")]
	public List<WeightedSprite> LittleBloodSpriteIDs;

	public Vector2 Duration;

	public void AddBloodSettings(BloodSettings bloodSettings)
	{
		BigBloodSpriteIDs.AddRange(bloodSettings.BigBloodSpriteIDs);
		LittleBloodSpriteIDs.AddRange(bloodSettings.LittleBloodSpriteIDs);
	}

	public static BloodSettings ParseXML(string path)
	{
		BloodSettings bloodSettings = new BloodSettings();
		bloodSettings.BigBloodSpriteIDs = new List<WeightedSprite>();
		bloodSettings.LittleBloodSpriteIDs = new List<WeightedSprite>();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "Color":
			{
				if (ParseXMLHelper.Vector4(childNode, out var vector2))
				{
					bloodSettings.Color = vector2;
				}
				break;
			}
			case "WeightedBigBloodSpriteID":
				bloodSettings.BigBloodSpriteIDs.Add(WeightedSprite.ParseXML(childNode));
				break;
			case "WeightedLittleBloodSpriteID":
				bloodSettings.LittleBloodSpriteIDs.Add(WeightedSprite.ParseXML(childNode));
				break;
			case "Duration":
			{
				if (ParseXMLHelper.Vector2(childNode, out var vector))
				{
					bloodSettings.Duration = vector;
				}
				break;
			}
			}
		}
		return bloodSettings;
	}
}
