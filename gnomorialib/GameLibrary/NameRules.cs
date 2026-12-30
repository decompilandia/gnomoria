using System.Xml;

namespace GameLibrary;

public class NameRules
{
	public NameRule Faction;

	public NameRule Squad;

	public NameRule Item;

	public NameRule EnemyName;

	public static NameRules ParseXML(string path)
	{
		NameRules nameRules = new NameRules();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "Faction":
				nameRules.Faction = NameRule.ParseXML(childNode);
				break;
			case "Squad":
				nameRules.Squad = NameRule.ParseXML(childNode);
				break;
			case "Item":
				nameRules.Item = NameRule.ParseXML(childNode);
				break;
			case "EnemyName":
				nameRules.EnemyName = NameRule.ParseXML(childNode);
				break;
			}
		}
		return nameRules;
	}
}
