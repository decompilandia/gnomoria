using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.Xna.Framework;

namespace GameLibrary;

public class ParseXMLHelper
{
	public static SpriteDesc[] SpriteDescArray(XmlNode xmlNode)
	{
		SpriteDesc[] array = new SpriteDesc[xmlNode.ChildNodes.Count];
		int num = 0;
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			array[num++] = SpriteDesc.ParseXML(childNode);
		}
		return array;
	}

	public static void StateSprite(XmlNode xmlNode, Dictionary<string, SpriteDesc[]> stateSprites)
	{
		string text = null;
		SpriteDesc[] array = null;
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "Key":
				text = childNode.InnerText;
				break;
			case "Value":
				array = SpriteDescArray(childNode);
				break;
			}
		}
		if (text != null && array != null)
		{
			stateSprites.Add(text, array);
		}
	}

	public static void StringStringDictionary(XmlNode xmlNode, Dictionary<string, string> stringStringDict)
	{
		string text = null;
		string text2 = null;
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "Key":
				text = childNode.InnerText;
				break;
			case "Value":
				text2 = childNode.InnerText;
				break;
			}
		}
		if (text != null && text2 != null)
		{
			stringStringDict.Add(text, text2);
		}
	}

	public static void StringFloatDictionary(XmlNode xmlNode, Dictionary<string, float> stringFloatDict)
	{
		string text = null;
		float num = float.NaN;
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "Key":
				text = childNode.InnerText;
				break;
			case "Value":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					num = result;
				}
				break;
			}
			}
		}
		if (text != null && !float.IsNaN(num))
		{
			stringFloatDict.Add(text, num);
		}
	}

	public static bool Vector4(XmlNode xmlNode, out Vector4 vector4)
	{
		vector4 = Microsoft.Xna.Framework.Vector4.Zero;
		string[] array = xmlNode.InnerText.Split(' ');
		if (array.Length != 4)
		{
			return false;
		}
		if (float.TryParse(array[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && float.TryParse(array[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var result2) && float.TryParse(array[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var result3) && float.TryParse(array[3], NumberStyles.Float, CultureInfo.InvariantCulture, out var result4))
		{
			vector4 = new Vector4(result, result2, result3, result4);
			return true;
		}
		return false;
	}

	public static bool Vector2(XmlNode xmlNode, out Vector2 vector2)
	{
		vector2 = Microsoft.Xna.Framework.Vector2.Zero;
		string[] array = xmlNode.InnerText.Split(' ');
		if (array.Length != 2)
		{
			return false;
		}
		if (float.TryParse(array[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && float.TryParse(array[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
		{
			vector2 = new Vector2(result, result2);
			return true;
		}
		return false;
	}

	public static bool Rectangle(XmlNode xmlNode, out Rectangle rect)
	{
		rect = Microsoft.Xna.Framework.Rectangle.Empty;
		string[] array = xmlNode.InnerText.Split(' ');
		if (array.Length != 4)
		{
			return false;
		}
		if (int.TryParse(array[0], out var result) && int.TryParse(array[1], out var result2) && int.TryParse(array[2], out var result3) && int.TryParse(array[3], out var result4))
		{
			rect = new Rectangle(result, result2, result3, result4);
			return true;
		}
		return false;
	}
}
