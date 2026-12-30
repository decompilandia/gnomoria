using System.Xml;

namespace GameLibrary;

public class BlueprintDef
{
	public const string BLUEPRINTID_NONE = "BLUEPRINTID_NONE";

	public string BlueprintID;

	public string ResearchID;

	public string Name;

	public int Difficulty;

	public static BlueprintDef ParseXML(XmlNode xmlNode)
	{
		BlueprintDef blueprintDef = new BlueprintDef();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "BlueprintID":
				blueprintDef.BlueprintID = childNode.InnerText;
				break;
			case "ResearchID":
				blueprintDef.ResearchID = childNode.InnerText;
				break;
			case "Name":
				blueprintDef.Name = childNode.InnerText;
				break;
			case "Difficulty":
			{
				if (int.TryParse(childNode.InnerText, out var result))
				{
					blueprintDef.Difficulty = result;
				}
				break;
			}
			}
		}
		return blueprintDef;
	}
}
