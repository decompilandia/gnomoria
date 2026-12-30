using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class CharacterSettings
{
	[ContentSerializer(Optional = true)]
	public string ThoughtBubbleSprite = "ThoughtBubble";

	[ContentSerializer(Optional = true)]
	public string CombatSprite = "StatusCombat";

	[ContentSerializer(Optional = true)]
	public string DyingOfThirstSprite = "StatusThirsty";

	[ContentSerializer(Optional = true)]
	public string ThirstySprite = "StatusThirsty";

	[ContentSerializer(Optional = true)]
	public string StarvingSprite = "StatusHungry";

	[ContentSerializer(Optional = true)]
	public string HungrySprite = "StatusHungry";

	[ContentSerializer(Optional = true)]
	public string TiredSprite = "StatusTired";

	[ContentSerializer(Optional = true)]
	public string SleepingSprite = "StatusSleeping";

	[ContentSerializer(CollectionItemName = "Skill")]
	public List<string> LaborSkills;

	[ContentSerializer(CollectionItemName = "Skill")]
	public List<string> CombatSkills;

	[ContentSerializer(CollectionItemName = "Skill")]
	public List<string> DefaultAllowedSkills;

	public string DodgeSkill;

	public string ZombieRaceID;

	[ContentSerializer(Optional = true, CollectionItemName = "TradeGood")]
	public TradeModifier[] DefaultTradeModifiers;

	public void AddCharacterSettings(CharacterSettings newCharacterSettings)
	{
		foreach (string laborSkill in newCharacterSettings.LaborSkills)
		{
			if (!LaborSkills.Contains(laborSkill))
			{
				LaborSkills.Add(laborSkill);
			}
		}
		foreach (string combatSkill in newCharacterSettings.CombatSkills)
		{
			if (!CombatSkills.Contains(combatSkill))
			{
				CombatSkills.Add(combatSkill);
			}
		}
		foreach (string defaultAllowedSkill in newCharacterSettings.DefaultAllowedSkills)
		{
			if (!DefaultAllowedSkills.Contains(defaultAllowedSkill))
			{
				DefaultAllowedSkills.Add(defaultAllowedSkill);
			}
		}
		List<TradeModifier> list = DefaultTradeModifiers.ToList();
		TradeModifier[] defaultTradeModifiers = newCharacterSettings.DefaultTradeModifiers;
		foreach (TradeModifier tradeModifier in defaultTradeModifiers)
		{
			bool flag = true;
			foreach (TradeModifier item in list)
			{
				if (item.ItemID == tradeModifier.ItemID)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				list.Add(tradeModifier);
			}
		}
		DefaultTradeModifiers = list.ToArray();
	}

	public static CharacterSettings ParseXML(string path)
	{
		CharacterSettings characterSettings = new CharacterSettings();
		characterSettings.LaborSkills = new List<string>();
		characterSettings.CombatSkills = new List<string>();
		characterSettings.DefaultAllowedSkills = new List<string>();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		List<TradeModifier> list = new List<TradeModifier>();
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "ThoughtBubbleSprite":
				characterSettings.ThoughtBubbleSprite = childNode.InnerText;
				break;
			case "CombatSprite":
				characterSettings.CombatSprite = childNode.InnerText;
				break;
			case "DyingOfThirstSprite":
				characterSettings.DyingOfThirstSprite = childNode.InnerText;
				break;
			case "ThirstySprite":
				characterSettings.ThirstySprite = childNode.InnerText;
				break;
			case "StarvingSprite":
				characterSettings.StarvingSprite = childNode.InnerText;
				break;
			case "HungrySprite":
				characterSettings.HungrySprite = childNode.InnerText;
				break;
			case "TiredSprite":
				characterSettings.TiredSprite = childNode.InnerText;
				break;
			case "SleepingSprite":
				characterSettings.SleepingSprite = childNode.InnerText;
				break;
			case "LaborSkills":
				foreach (XmlNode childNode2 in childNode.ChildNodes)
				{
					if (childNode2.Name == "Skill")
					{
						characterSettings.LaborSkills.Add(childNode2.InnerText);
					}
				}
				break;
			case "CombatSkills":
				foreach (XmlNode childNode3 in childNode.ChildNodes)
				{
					if (childNode3.Name == "Skill")
					{
						characterSettings.CombatSkills.Add(childNode3.InnerText);
					}
				}
				break;
			case "DefaultAllowedSkills":
				foreach (XmlNode childNode4 in childNode.ChildNodes)
				{
					if (childNode4.Name == "Skill")
					{
						characterSettings.DefaultAllowedSkills.Add(childNode4.InnerText);
					}
				}
				break;
			case "DodgeSkill":
				characterSettings.DodgeSkill = childNode.InnerText;
				break;
			case "ZombieRaceID":
				characterSettings.ZombieRaceID = childNode.InnerText;
				break;
			case "DefaultTradeModifiers":
				foreach (XmlNode childNode5 in childNode.ChildNodes)
				{
					string name = childNode5.Name;
					if (name != null && name == "TradeGood")
					{
						list.Add(TradeModifier.ParseXML(childNode5));
					}
				}
				break;
			}
		}
		characterSettings.DefaultTradeModifiers = list.ToArray();
		return characterSettings;
	}
}
