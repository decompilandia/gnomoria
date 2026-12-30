using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class WordDef
{
	public string Word;

	[ContentSerializer(Optional = true)]
	public NounDef Noun = null;

	[ContentSerializer(Optional = true)]
	public VerbDef Verb = null;

	[ContentSerializer(Optional = true)]
	public AdjectiveDef Adjective = null;

	[ContentSerializer(Optional = true)]
	public ActionNounDef ActionNoun = null;

	public static WordDef ParseXML(XmlNode xmlNode)
	{
		WordDef wordDef = new WordDef();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "Word":
				wordDef.Word = childNode.InnerText;
				break;
			case "Noun":
				wordDef.Noun = NounDef.ParseXML(childNode);
				break;
			case "Verb":
				wordDef.Verb = VerbDef.ParseXML(childNode);
				break;
			case "Adjective":
				wordDef.Adjective = AdjectiveDef.ParseXML(childNode);
				break;
			case "ActionNoun":
				wordDef.ActionNoun = ActionNounDef.ParseXML(childNode);
				break;
			}
		}
		return wordDef;
	}
}
