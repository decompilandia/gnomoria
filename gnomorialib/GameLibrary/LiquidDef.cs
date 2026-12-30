using System.Globalization;
using System.Xml;

namespace GameLibrary;

public class LiquidDef
{
	public const string LIQUIDID_NONE = "LIQUIDID_NONE";

	public string LiquidID;

	public float Viscosity;

	public float Compression;

	public byte StaticAlpha;

	public string Description;

	public string SpriteID;

	public string LeftWallSpriteID;

	public string RightWallSpriteID;

	public static LiquidDef ParseXML(XmlNode xmlNode)
	{
		LiquidDef liquidDef = new LiquidDef();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "LiquidID":
				liquidDef.LiquidID = childNode.InnerText;
				break;
			case "Viscosity":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
				{
					liquidDef.Viscosity = result2;
				}
				break;
			}
			case "Compression":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result3))
				{
					liquidDef.Compression = result3;
				}
				break;
			}
			case "StaticAlpha":
			{
				if (byte.TryParse(childNode.InnerText, out var result))
				{
					liquidDef.StaticAlpha = result;
				}
				break;
			}
			case "Description":
				liquidDef.Description = childNode.InnerText;
				break;
			case "SpriteID":
				liquidDef.SpriteID = childNode.InnerText;
				break;
			case "LeftWallSpriteID":
				liquidDef.LeftWallSpriteID = childNode.InnerText;
				break;
			case "RightWallSpriteID":
				liquidDef.RightWallSpriteID = childNode.InnerText;
				break;
			}
		}
		return liquidDef;
	}
}
