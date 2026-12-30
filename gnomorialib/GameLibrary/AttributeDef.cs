using System;
using System.Xml;

namespace GameLibrary;

public class AttributeDef
{
	public CharacterAttributeType Attribute;

	public int Min;

	public int Max;

	public int Mean;

	public static AttributeDef ParseXML(XmlNode xmlNode)
	{
		AttributeDef attributeDef = new AttributeDef();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "Attribute":
			{
				if (Enum.TryParse<CharacterAttributeType>(childNode.InnerText, out var result4))
				{
					attributeDef.Attribute = result4;
				}
				break;
			}
			case "Min":
			{
				if (int.TryParse(childNode.InnerText, out var result2))
				{
					attributeDef.Min = result2;
				}
				break;
			}
			case "Max":
			{
				if (int.TryParse(childNode.InnerText, out var result3))
				{
					attributeDef.Max = result3;
				}
				break;
			}
			case "Mean":
			{
				if (int.TryParse(childNode.InnerText, out var result))
				{
					attributeDef.Mean = result;
				}
				break;
			}
			}
		}
		return attributeDef;
	}
}
