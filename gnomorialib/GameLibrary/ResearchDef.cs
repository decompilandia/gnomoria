using System.Xml;

namespace GameLibrary;

public class ResearchDef
{
	public const string RESEARCHID_NONE = "RESEARCHID_NONE";

	public string ResearchID;

	public string SkillID;

	public float BaseDifficulty;

	public float PerLevelDifficulty;

	public static ResearchDef ParseXML(XmlNode xmlNode)
	{
		ResearchDef researchDef = new ResearchDef();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "ResearchID":
				researchDef.ResearchID = childNode.InnerText;
				break;
			case "SkillID":
				researchDef.SkillID = childNode.InnerText;
				break;
			case "BaseDifficulty":
			{
				if (float.TryParse(childNode.InnerText, out var result2))
				{
					researchDef.BaseDifficulty = result2;
				}
				break;
			}
			case "PerLevelDifficulty":
			{
				if (float.TryParse(childNode.InnerText, out var result))
				{
					researchDef.PerLevelDifficulty = result;
				}
				break;
			}
			}
		}
		return researchDef;
	}
}
