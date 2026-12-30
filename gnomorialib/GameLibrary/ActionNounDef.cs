using System.Xml;

namespace GameLibrary;

public class ActionNounDef
{
	public string Singular;

	public string Plural;

	public static ActionNounDef ParseXML(XmlNode xmlNode)
	{
		ActionNounDef actionNounDef = new ActionNounDef();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "Singular":
				actionNounDef.Singular = childNode.InnerText;
				break;
			case "Plural":
				actionNounDef.Plural = childNode.InnerText;
				break;
			}
		}
		return actionNounDef;
	}
}
