using System.Collections.Generic;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class NameDef
{
	public string NameID;

	public int Order;

	public int MinLength;

	public int MaxLength;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "Name")]
	public List<string> Names;

	public static NameDef ParseXML(XmlNode xmlNode)
	{
		NameDef nameDef = new NameDef();
		nameDef.Names = new List<string>();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "NameID":
				nameDef.NameID = childNode.InnerText;
				break;
			case "Order":
			{
				if (int.TryParse(childNode.InnerText, out var result2))
				{
					nameDef.Order = result2;
				}
				break;
			}
			case "MinLength":
			{
				if (int.TryParse(childNode.InnerText, out var result3))
				{
					nameDef.MinLength = result3;
				}
				break;
			}
			case "MaxLength":
			{
				if (int.TryParse(childNode.InnerText, out var result))
				{
					nameDef.MaxLength = result;
				}
				break;
			}
			case "Name":
				nameDef.Names.Add(childNode.InnerText);
				break;
			}
		}
		return nameDef;
	}
}
