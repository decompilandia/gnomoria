using System.Collections.Generic;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class NameRule
{
	[ContentSerializer(FlattenContent = true, CollectionItemName = "Rule")]
	public List<SpeechRule> Rules;

	public static NameRule ParseXML(XmlNode xmlNode)
	{
		NameRule nameRule = new NameRule();
		nameRule.Rules = new List<SpeechRule>();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			string name = childNode.Name;
			if (name != null && name == "Rule")
			{
				nameRule.Rules.Add(SpeechRule.ParseXML(childNode));
			}
		}
		return nameRule;
	}
}
