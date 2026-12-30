using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class FactionDef
{
	public string ID;

	public FactionType Type;

	[ContentSerializer(Optional = true)]
	public string SubType = "";

	[ContentSerializer(Optional = true)]
	public string Description = "";

	public string LanguageID;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "Squad")]
	public List<SquadDef> Squads;

	public static FactionDef ParseXML(XmlNode xmlNode)
	{
		FactionDef factionDef = new FactionDef();
		factionDef.Squads = new List<SquadDef>();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "ID":
				factionDef.ID = childNode.InnerText;
				break;
			case "Type":
			{
				if (Enum.TryParse<FactionType>(childNode.InnerText, out var result))
				{
					factionDef.Type = result;
				}
				break;
			}
			case "SubType":
				factionDef.SubType = childNode.InnerText;
				break;
			case "Description":
				factionDef.Description = childNode.InnerText;
				break;
			case "LanguageID":
				factionDef.LanguageID = childNode.InnerText;
				break;
			case "Squad":
				factionDef.Squads.Add(SquadDef.ParseXML(childNode));
				break;
			}
		}
		return factionDef;
	}
}
