using System;
using System.Xml;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace GameLibrary;

public class SpriteDef
{
	public string SpriteID;

	[ContentSerializer(Optional = true)]
	public string SpritePath = "default.png";

	public Rectangle SourceRectangle;

	[ContentSerializer(Optional = true)]
	public Vector2 Offset = new Vector2(0f, 0f);

	[ContentSerializer(Optional = true)]
	public SpriteEffects SpriteEffect = SpriteEffects.None;

	public static Vector4 NoTintVector = new Vector4(255f, 255f, 255f, 255f);

	public static Color NoTintColor = new Color((int)NoTintVector.X, (int)NoTintVector.Y, (int)NoTintVector.Z, (int)NoTintVector.W);

	public static SpriteDef Copy(SpriteDef source)
	{
		SpriteDef spriteDef = new SpriteDef();
		spriteDef.SpriteID = source.SpriteID;
		spriteDef.SpritePath = source.SpritePath;
		spriteDef.SourceRectangle = source.SourceRectangle;
		spriteDef.Offset = source.Offset;
		spriteDef.SpriteEffect = source.SpriteEffect;
		return spriteDef;
	}

	public static SpriteDef ParseXML(XmlNode xmlNode)
	{
		SpriteDef spriteDef = new SpriteDef();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "SpriteID":
				spriteDef.SpriteID = childNode.InnerText;
				break;
			case "SpritePath":
				spriteDef.SpritePath = childNode.InnerText;
				break;
			case "SourceRectangle":
			{
				if (ParseXMLHelper.Rectangle(childNode, out var rect))
				{
					spriteDef.SourceRectangle = rect;
				}
				break;
			}
			case "Offset":
			{
				if (ParseXMLHelper.Vector2(childNode, out var vector))
				{
					spriteDef.Offset = vector;
				}
				break;
			}
			case "SpriteEffect":
			{
				if (Enum.TryParse<SpriteEffects>(childNode.InnerText, out var result))
				{
					spriteDef.SpriteEffect = result;
				}
				break;
			}
			}
		}
		return spriteDef;
	}
}
