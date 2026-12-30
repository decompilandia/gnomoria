using System.Xml;

namespace GameLibrary;

public class VerbDef
{
	public string Verb;

	public string SimplePresent;

	public string SimplePast;

	public string PastParticiple;

	public string PresentParticiple;

	public static VerbDef ParseXML(XmlNode xmlNode)
	{
		VerbDef verbDef = new VerbDef();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "Verb":
				verbDef.Verb = childNode.InnerText;
				break;
			case "SimplePresent":
				verbDef.SimplePresent = childNode.InnerText;
				break;
			case "SimplePast":
				verbDef.SimplePast = childNode.InnerText;
				break;
			case "PastParticiple":
				verbDef.PastParticiple = childNode.InnerText;
				break;
			case "PresentParticiple":
				verbDef.PresentParticiple = childNode.InnerText;
				break;
			}
		}
		return verbDef;
	}
}
