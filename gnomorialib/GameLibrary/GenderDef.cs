using System;
using System.Globalization;
using System.Xml;

namespace GameLibrary;

public class GenderDef
{
	public GenderType Gender;

	public string Name;

	public float RandomWeight;

	public static GenderDef ParseXML(XmlNode xmlNode)
	{
		GenderDef genderDef = new GenderDef();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "Gender":
			{
				if (Enum.TryParse<GenderType>(childNode.InnerText, out var result2))
				{
					genderDef.Gender = result2;
				}
				break;
			}
			case "Name":
				genderDef.Name = childNode.InnerText;
				break;
			case "RandomWeight":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					genderDef.RandomWeight = result;
				}
				break;
			}
			}
		}
		return genderDef;
	}
}
