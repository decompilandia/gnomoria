using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class SquadDef
{
	[ContentSerializer(Optional = true)]
	public float BaseCombatValue = 1f;

	[ContentSerializer(Optional = true)]
	public SquadType Type = SquadType.Attack;

	[ContentSerializer(Optional = true)]
	public bool AllClasses = true;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "Class")]
	public List<RaceClassDef> Classes;

	public static SquadDef ParseXML(XmlNode xmlNode)
	{
		SquadDef squadDef = new SquadDef();
		squadDef.Classes = new List<RaceClassDef>();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "BaseCombatValue":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
				{
					squadDef.BaseCombatValue = result2;
				}
				break;
			}
			case "Type":
			{
				if (Enum.TryParse<SquadType>(childNode.InnerText, out var result3))
				{
					squadDef.Type = result3;
				}
				break;
			}
			case "AllClasses":
			{
				if (bool.TryParse(childNode.InnerText, out var result))
				{
					squadDef.AllClasses = result;
				}
				break;
			}
			case "Class":
				squadDef.Classes.Add(RaceClassDef.ParseXML(childNode));
				break;
			}
		}
		return squadDef;
	}
}
