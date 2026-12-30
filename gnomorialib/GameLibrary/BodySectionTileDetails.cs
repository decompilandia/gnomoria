using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class BodySectionTileDetails
{
	public string SpriteID;

	[ContentSerializer(Optional = true)]
	public float Weight = 1f;

	[ContentSerializer(Optional = true)]
	public bool UseSkinColor = true;

	[ContentSerializer(Optional = true)]
	public bool UseHairColor = false;

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "Color")]
	public List<WeightedColor> Colors = new List<WeightedColor>();

	public static BodySectionTileDetails ParseXML(XmlNode xmlNode)
	{
		BodySectionTileDetails bodySectionTileDetails = new BodySectionTileDetails();
		bodySectionTileDetails.Colors = new List<WeightedColor>();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			bool result;
			switch (childNode.Name)
			{
			case "SpriteID":
				bodySectionTileDetails.SpriteID = childNode.InnerText;
				break;
			case "Weight":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
				{
					bodySectionTileDetails.Weight = result2;
				}
				break;
			}
			case "UseSkinColor":
				if (bool.TryParse(childNode.InnerText, out result))
				{
					bodySectionTileDetails.UseSkinColor = result;
				}
				break;
			case "UseHairColor":
				if (bool.TryParse(childNode.InnerText, out result))
				{
					bodySectionTileDetails.UseHairColor = result;
				}
				break;
			case "Color":
				bodySectionTileDetails.Colors.Add(WeightedColor.ParseXML(childNode));
				break;
			}
		}
		return bodySectionTileDetails;
	}

	public Vector4 RandomColor(Random rand)
	{
		float num = 0f;
		foreach (WeightedColor color in Colors)
		{
			num += color.Weight;
		}
		float num2 = (float)rand.NextDouble() * num;
		float num3 = 0f;
		foreach (WeightedColor color2 in Colors)
		{
			num3 += color2.Weight;
			if (num2 < num3)
			{
				return color2.Color;
			}
		}
		return SpriteDef.NoTintVector;
	}
}
