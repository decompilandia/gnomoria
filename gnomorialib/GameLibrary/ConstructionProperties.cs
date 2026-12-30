using System;
using System.Xml;

namespace GameLibrary;

public class ConstructionProperties
{
	public ConstructionProperty Flags;

	public ConstructionProperties()
	{
		Flags = ConstructionProperty.None;
	}

	public static ConstructionProperties ParseXML(XmlNode xmlNode)
	{
		ConstructionProperties constructionProperties = new ConstructionProperties();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			if (!(childNode.Name == "Flags"))
			{
				continue;
			}
			string[] array = childNode.InnerText.Split(',');
			string[] array2 = array;
			foreach (string value in array2)
			{
				if (Enum.TryParse<ConstructionProperty>(value, out var result))
				{
					constructionProperties.AddFlag(result);
				}
			}
		}
		return constructionProperties;
	}

	public ConstructionProperties(ConstructionProperty flags)
	{
		Flags = flags;
	}

	public bool HasFlag(ConstructionProperty flag)
	{
		return (Flags & flag) != 0;
	}

	public void AddFlag(ConstructionProperty flag)
	{
		Flags |= flag;
	}

	public void ClearFlag(ConstructionProperty flag)
	{
		Flags &= ~flag;
	}
}
