using System.Globalization;
using System.Xml;

namespace GameLibrary;

public class WeightedMaterial
{
	public string MaterialID;

	public float Weight;

	public static WeightedMaterial ParseXML(XmlNode xmlNode)
	{
		WeightedMaterial weightedMaterial = new WeightedMaterial();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "MaterialID":
				weightedMaterial.MaterialID = childNode.InnerText;
				break;
			case "Weight":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					weightedMaterial.Weight = result;
				}
				break;
			}
			}
		}
		return weightedMaterial;
	}
}
