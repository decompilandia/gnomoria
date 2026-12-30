using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class RaceClassDef
{
	public string RaceID;

	public string Name;

	[ContentSerializer(Optional = true)]
	public float BaseCombatValue = 1f;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "Attribute")]
	public List<AttributeDef> Attributes;

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "Skill")]
	public List<StartingSkillDef> Skills;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "Equipment")]
	public List<StartingItemDef> StartingItems;

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "TemplateMaterialID")]
	public string[] TemplateMaterialIDs;

	[ContentSerializer(Optional = true, CollectionItemName = "TradeGood")]
	public TradeGood[] TradeGoods;

	[ContentSerializer(Optional = true, CollectionItemName = "TradeGood")]
	public TradeModifier[] TradeModifiers;

	public static RaceClassDef ParseXML(XmlNode xmlNode)
	{
		RaceClassDef raceClassDef = new RaceClassDef();
		raceClassDef.Attributes = new List<AttributeDef>();
		raceClassDef.Skills = new List<StartingSkillDef>();
		raceClassDef.StartingItems = new List<StartingItemDef>();
		List<string> list = new List<string>();
		List<TradeGood> list2 = new List<TradeGood>();
		List<TradeModifier> list3 = new List<TradeModifier>();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "RaceID":
				raceClassDef.RaceID = childNode.InnerText;
				break;
			case "Name":
				raceClassDef.Name = childNode.InnerText;
				break;
			case "BaseCombatValue":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					raceClassDef.BaseCombatValue = result;
				}
				break;
			}
			case "Attribute":
				raceClassDef.Attributes.Add(AttributeDef.ParseXML(childNode));
				break;
			case "Skill":
				raceClassDef.Skills.Add(StartingSkillDef.ParseXML(childNode));
				break;
			case "Equipment":
				raceClassDef.StartingItems.Add(StartingItemDef.ParseXML(childNode));
				break;
			case "TemplateMaterialID":
				list.Add(childNode.InnerText);
				break;
			case "TradeGoods":
				foreach (XmlNode childNode2 in childNode.ChildNodes)
				{
					string name = childNode2.Name;
					if (name != null && name == "TradeGood")
					{
						list2.Add(TradeGood.ParseXML(childNode2));
					}
				}
				break;
			case "TradeModifiers":
				foreach (XmlNode childNode3 in childNode.ChildNodes)
				{
					string name = childNode3.Name;
					if (name != null && name == "TradeGood")
					{
						list3.Add(TradeModifier.ParseXML(childNode3));
					}
				}
				break;
			}
		}
		raceClassDef.TemplateMaterialIDs = list.ToArray();
		raceClassDef.TradeGoods = list2.ToArray();
		raceClassDef.TradeModifiers = list3.ToArray();
		return raceClassDef;
	}
}
