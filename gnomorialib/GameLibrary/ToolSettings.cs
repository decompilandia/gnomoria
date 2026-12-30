using System.Collections.Generic;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class ToolSettings
{
	public string ItemID;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "Skill")]
	public List<string> RelatedSkills;

	public static ToolSettings ParseXML(XmlNode xmlNode)
	{
		ToolSettings toolSettings = new ToolSettings();
		toolSettings.RelatedSkills = new List<string>();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "ItemID":
				toolSettings.ItemID = childNode.InnerText;
				break;
			case "Skill":
				toolSettings.RelatedSkills.Add(childNode.InnerText);
				break;
			}
		}
		return toolSettings;
	}
}
