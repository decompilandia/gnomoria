using System.Xml;

namespace GameLibrary;

public class SkillDef
{
	public const string SKILLID_NONE = "SKILLID_NONE";

	public string ID;

	public string Name;

	public string Title;

	public static SkillDef ParseXML(XmlNode xmlNode)
	{
		SkillDef skillDef = new SkillDef();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "ID":
				skillDef.ID = childNode.InnerText;
				break;
			case "Name":
				skillDef.Name = childNode.InnerText;
				break;
			case "Title":
				skillDef.Title = childNode.InnerText;
				break;
			}
		}
		return skillDef;
	}
}
