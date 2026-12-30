using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class RaceVisual
{
	public string SpriteID;

	[ContentSerializer(Optional = true)]
	public float Weight = 1f;

	[ContentSerializer(Optional = true)]
	public int SkinColorTemplateIndex = -1;

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "SkinColor")]
	public List<WeightedColor> SkinColors = new List<WeightedColor>
	{
		new WeightedColor()
	};

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "HairColor")]
	public List<WeightedColor> HairColors = new List<WeightedColor>
	{
		new WeightedColor()
	};

	public Vector4 RandomSkinColor(Random rand)
	{
		return RandomColor(SkinColors, rand);
	}

	public Vector4 RandomHairColor(Random rand)
	{
		return RandomColor(HairColors, rand);
	}

	private Vector4 RandomColor(List<WeightedColor> colorList, Random rand)
	{
		float num = 0f;
		foreach (WeightedColor color in colorList)
		{
			num += color.Weight;
		}
		float num2 = (float)rand.NextDouble() * num;
		float num3 = 0f;
		foreach (WeightedColor color2 in colorList)
		{
			num3 += color2.Weight;
			if (num2 < num3)
			{
				return color2.Color;
			}
		}
		return SpriteDef.NoTintVector;
	}

	public static RaceVisual ParseXML(XmlNode xmlNode)
	{
		RaceVisual raceVisual = new RaceVisual();
		raceVisual.SkinColors = new List<WeightedColor>();
		raceVisual.HairColors = new List<WeightedColor>();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "SpriteID":
				raceVisual.SpriteID = childNode.InnerText;
				break;
			case "Weight":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
				{
					raceVisual.Weight = result2;
				}
				break;
			}
			case "SkinColorTemplateIndex":
			{
				if (int.TryParse(childNode.InnerText, out var result))
				{
					raceVisual.SkinColorTemplateIndex = result;
				}
				break;
			}
			case "SkinColor":
				raceVisual.SkinColors.Add(WeightedColor.ParseXML(childNode));
				break;
			case "HairColor":
				raceVisual.HairColors.Add(WeightedColor.ParseXML(childNode));
				break;
			}
		}
		if (raceVisual.SkinColors.Count == 0)
		{
			raceVisual.SkinColors.Add(new WeightedColor());
		}
		if (raceVisual.HairColors.Count == 0)
		{
			raceVisual.HairColors.Add(new WeightedColor());
		}
		return raceVisual;
	}
}
