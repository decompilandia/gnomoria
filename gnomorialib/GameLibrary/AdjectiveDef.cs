using System.Xml;

namespace GameLibrary;

public class AdjectiveDef
{
	public string Adjective;

	public static AdjectiveDef ParseXML(XmlNode xmlNode)
	{
		AdjectiveDef adjectiveDef = new AdjectiveDef();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			string name = childNode.Name;
			if (name != null && name == "Adjective")
			{
				adjectiveDef.Adjective = childNode.InnerText;
			}
		}
		return adjectiveDef;
	}
}
