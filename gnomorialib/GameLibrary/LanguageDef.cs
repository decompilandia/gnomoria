using System.Xml;

namespace GameLibrary;

public class LanguageDef
{
	public string LanguageID;

	public string MaleNameID;

	public string FemaleNameID;

	public static LanguageDef ParseXML(XmlNode xmlNode)
	{
		LanguageDef languageDef = new LanguageDef();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "LanguageID":
				languageDef.LanguageID = childNode.InnerText;
				break;
			case "MaleNameID":
				languageDef.MaleNameID = childNode.InnerText;
				break;
			case "FemaleNameID":
				languageDef.FemaleNameID = childNode.InnerText;
				break;
			}
		}
		return languageDef;
	}
}
