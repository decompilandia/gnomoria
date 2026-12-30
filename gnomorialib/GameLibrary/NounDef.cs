using System.Xml;

namespace GameLibrary;

public class NounDef
{
	public string Singular;

	public string Plural;

	public static NounDef ParseXML(XmlNode xmlNode)
	{
		NounDef nounDef = new NounDef();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "Singular":
				nounDef.Singular = childNode.InnerText;
				break;
			case "Plural":
				nounDef.Plural = childNode.InnerText;
				break;
			}
		}
		return nounDef;
	}
}
