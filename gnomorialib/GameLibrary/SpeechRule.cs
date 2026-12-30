using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class SpeechRule
{
	[ContentSerializer(FlattenContent = true, CollectionItemName = "Part")]
	public List<PartOfSpeech> SpeechParts;

	public static SpeechRule ParseXML(XmlNode xmlNode)
	{
		SpeechRule speechRule = new SpeechRule();
		speechRule.SpeechParts = new List<PartOfSpeech>();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			string name = childNode.Name;
			if (name != null && name == "Part" && Enum.TryParse<PartOfSpeech>(childNode.InnerText, out var result))
			{
				speechRule.SpeechParts.Add(result);
			}
		}
		return speechRule;
	}
}
