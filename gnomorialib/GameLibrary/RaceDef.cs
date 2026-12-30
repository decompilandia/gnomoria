using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class RaceDef
{
	public const string RACEID_NONE = "RACEID_NONE";

	public const string RACEID_TOTAL = "RACEID_TOTAL";

	public string ID;

	public string Name;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "Gender")]
	public GenderDef[] Genders;

	public string LanguageID;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "Attribute")]
	public List<AttributeDef> Attributes;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "RaceVisual")]
	public RaceVisual[] RaceVisuals;

	public float MoveSpeed;

	public float Size;

	[ContentSerializer(Optional = true)]
	public int CastLightRadius = 0;

	public int SightRadius;

	public int CombatSightRadius;

	[ContentSerializer(Optional = true)]
	public float DodgeTime = 1.5f;

	[ContentSerializer(Optional = true)]
	public float BaseAttackDelay = 0.75f;

	public float ExhaustionTime;

	public float RestTime;

	public float TiredLevel;

	public float PassOutLevel;

	public float HungerRate;

	public float FoodRatio;

	public float HungerLevel;

	public float StarvationLevel;

	public float ThirstRate;

	public float DrinkRatio;

	public float ThirstLevel;

	public float DyingOfThirstLevel;

	[ContentSerializer(Optional = true)]
	public float BloodLossRate = 1f;

	[ContentSerializer(Optional = true)]
	public string HealingItemID = "Bandage";

	[ContentSerializer(Optional = true)]
	public bool ZombieVirusCarrier = false;

	public string BodyID;

	[ContentSerializer(Optional = true)]
	public bool Livestock = false;

	[ContentSerializer(Optional = true)]
	public int PastureSpace = 4;

	[ContentSerializer(Optional = true)]
	public float GestationTimeMin = 0f;

	[ContentSerializer(Optional = true)]
	public float GestationTimeMax = 0f;

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "AdditionalDiet")]
	public Dictionary<string, float> AdditionalDiet = new Dictionary<string, float>();

	public int RandomRaceVisualIndex(Random rand)
	{
		float num = 0f;
		RaceVisual[] raceVisuals = RaceVisuals;
		foreach (RaceVisual raceVisual in raceVisuals)
		{
			num += raceVisual.Weight;
		}
		float num2 = (float)rand.NextDouble() * num;
		float num3 = 0f;
		for (int j = 0; j < RaceVisuals.Length; j++)
		{
			num3 += RaceVisuals[j].Weight;
			if (num2 < num3)
			{
				return j;
			}
		}
		return -1;
	}

	public static RaceDef ParseXML(XmlNode xmlNode)
	{
		RaceDef raceDef = new RaceDef();
		raceDef.Attributes = new List<AttributeDef>();
		raceDef.AdditionalDiet = new Dictionary<string, float>();
		List<GenderDef> list = new List<GenderDef>();
		List<RaceVisual> list2 = new List<RaceVisual>();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "ID":
				raceDef.ID = childNode.InnerText;
				break;
			case "Name":
				raceDef.Name = childNode.InnerText;
				break;
			case "Gender":
				list.Add(GenderDef.ParseXML(childNode));
				break;
			case "LanguageID":
				raceDef.LanguageID = childNode.InnerText;
				break;
			case "Attribute":
				raceDef.Attributes.Add(AttributeDef.ParseXML(childNode));
				break;
			case "RaceVisual":
				list2.Add(RaceVisual.ParseXML(childNode));
				break;
			case "MoveSpeed":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result9))
				{
					raceDef.MoveSpeed = result9;
				}
				break;
			}
			case "Size":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
				{
					raceDef.Size = result2;
				}
				break;
			}
			case "CastLightRadius":
			{
				if (int.TryParse(childNode.InnerText, out var result23))
				{
					raceDef.CastLightRadius = result23;
				}
				break;
			}
			case "SightRadius":
			{
				if (int.TryParse(childNode.InnerText, out var result20))
				{
					raceDef.SightRadius = result20;
				}
				break;
			}
			case "CombatSightRadius":
			{
				if (int.TryParse(childNode.InnerText, out var result17))
				{
					raceDef.CombatSightRadius = result17;
				}
				break;
			}
			case "DodgeTime":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result14))
				{
					raceDef.DodgeTime = result14;
				}
				break;
			}
			case "BaseAttackDelay":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result11))
				{
					raceDef.BaseAttackDelay = result11;
				}
				break;
			}
			case "ExhaustionTime":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result7))
				{
					raceDef.ExhaustionTime = result7;
				}
				break;
			}
			case "RestTime":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result4))
				{
					raceDef.RestTime = result4;
				}
				break;
			}
			case "TiredLevel":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result25))
				{
					raceDef.TiredLevel = result25;
				}
				break;
			}
			case "PassOutLevel":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result24))
				{
					raceDef.PassOutLevel = result24;
				}
				break;
			}
			case "HungerRate":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result22))
				{
					raceDef.HungerRate = result22;
				}
				break;
			}
			case "FoodRatio":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result21))
				{
					raceDef.FoodRatio = result21;
				}
				break;
			}
			case "HungerLevel":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result19))
				{
					raceDef.HungerLevel = result19;
				}
				break;
			}
			case "StarvationLevel":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result18))
				{
					raceDef.StarvationLevel = result18;
				}
				break;
			}
			case "ThirstRate":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result16))
				{
					raceDef.ThirstRate = result16;
				}
				break;
			}
			case "DrinkRatio":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result15))
				{
					raceDef.DrinkRatio = result15;
				}
				break;
			}
			case "ThirstLevel":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result13))
				{
					raceDef.ThirstLevel = result13;
				}
				break;
			}
			case "DyingOfThirstLevel":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result12))
				{
					raceDef.DyingOfThirstLevel = result12;
				}
				break;
			}
			case "BloodLossRate":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result10))
				{
					raceDef.BloodLossRate = result10;
				}
				break;
			}
			case "HealingItemID":
				raceDef.HealingItemID = childNode.InnerText;
				break;
			case "ZombieVirusCarrier":
			{
				if (bool.TryParse(childNode.InnerText, out var result8))
				{
					raceDef.ZombieVirusCarrier = result8;
				}
				break;
			}
			case "BodyID":
				raceDef.BodyID = childNode.InnerText;
				break;
			case "Livestock":
			{
				if (bool.TryParse(childNode.InnerText, out var result6))
				{
					raceDef.Livestock = result6;
				}
				break;
			}
			case "PastureSpace":
			{
				if (int.TryParse(childNode.InnerText, out var result5))
				{
					raceDef.PastureSpace = result5;
				}
				break;
			}
			case "GestationTimeMin":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result3))
				{
					raceDef.GestationTimeMin = result3;
				}
				break;
			}
			case "GestationTimeMax":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					raceDef.GestationTimeMax = result;
				}
				break;
			}
			case "AdditionalDiet":
				ParseXMLHelper.StringFloatDictionary(childNode, raceDef.AdditionalDiet);
				break;
			}
		}
		raceDef.Genders = list.ToArray();
		raceDef.RaceVisuals = list2.ToArray();
		return raceDef;
	}
}
