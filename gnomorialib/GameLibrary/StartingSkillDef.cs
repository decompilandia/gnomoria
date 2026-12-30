using System.Xml;

namespace GameLibrary;

public class StartingSkillDef
{
	public string Skill;

	public int Min;

	public int Max;

	public int Mean;

	public static StartingSkillDef ParseXML(XmlNode xmlNode)
	{
		StartingSkillDef startingSkillDef = new StartingSkillDef();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "Skill":
				startingSkillDef.Skill = childNode.InnerText;
				break;
			case "Min":
			{
				if (int.TryParse(childNode.InnerText, out var result2))
				{
					startingSkillDef.Min = result2;
				}
				break;
			}
			case "Max":
			{
				if (int.TryParse(childNode.InnerText, out var result3))
				{
					startingSkillDef.Max = result3;
				}
				break;
			}
			case "Mean":
			{
				if (int.TryParse(childNode.InnerText, out var result))
				{
					startingSkillDef.Mean = result;
				}
				break;
			}
			}
		}
		return startingSkillDef;
	}
}
