using System.Globalization;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class ScaledSkill
{
	public string SkillID;

	[ContentSerializer(Optional = true)]
	public float SkillIncreaseScale = 0.05f;

	public static ScaledSkill ParseXML(XmlNode xmlNode)
	{
		ScaledSkill scaledSkill = new ScaledSkill();
		foreach (XmlNode item in xmlNode)
		{
			switch (item.Name)
			{
			case "SkillID":
				scaledSkill.SkillID = item.InnerText;
				break;
			case "SkillIncreaseScale":
			{
				if (float.TryParse(item.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					scaledSkill.SkillIncreaseScale = result;
				}
				break;
			}
			}
		}
		return scaledSkill;
	}
}
