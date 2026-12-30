using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using GameLibrary;

namespace Game;

public class LanguageSettings
{
	private Dictionary<string, LanguageDef> mLanguageDefs;

	private NameRules mNameRules;

	private Dictionary<string, MarkovNameGenerator> mNameGenerators;

	private List<NounDef> mNouns;

	private List<VerbDef> mVerbs;

	private List<AdjectiveDef> mAdjectives;

	private List<ActionNounDef> mActionNouns;

	private Random mRand;

	public Dictionary<string, MarkovNameGenerator> NameGenerators => mNameGenerators;

	public LanguageSettings()
	{
		mLanguageDefs = new Dictionary<string, LanguageDef>();
		mNameGenerators = new Dictionary<string, MarkovNameGenerator>();
		mNouns = new List<NounDef>();
		mVerbs = new List<VerbDef>();
		mAdjectives = new List<AdjectiveDef>();
		mActionNouns = new List<ActionNounDef>();
		mRand = new Random(GnomanEmpire.Instance.Rand.Next());
	}

	public void ReadLanguageDefsVanilla(string path)
	{
		LanguageDef[] array = GnomanEmpire.Instance.Content.Load<LanguageDef[]>(path);
		LanguageDef[] array2 = array;
		foreach (LanguageDef languageDef in array2)
		{
			AddLanguageDef(languageDef);
		}
	}

	public void ReadLanguageDefsMod(string path, StringBuilder log)
	{
		if (!File.Exists(path))
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		log.AppendLine($"Reading {path}");
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			if (childNode.Name == "Item")
			{
				AddLanguageDef(LanguageDef.ParseXML(childNode));
			}
		}
	}

	public void ReadNameDefsVanilla(string path)
	{
		NameDef[] array = GnomanEmpire.Instance.Content.Load<NameDef[]>(path);
		NameDef[] array2 = array;
		foreach (NameDef nameDef in array2)
		{
			AddNameDef(nameDef);
		}
	}

	public void ReadNameDefsMod(string path, StringBuilder log)
	{
		if (!File.Exists(path))
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		log.AppendLine($"Reading {path}");
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			if (childNode.Name == "Item")
			{
				AddNameDef(NameDef.ParseXML(childNode));
			}
		}
	}

	public void ReadWordDefsVanilla(string path)
	{
		WordDef[] array = GnomanEmpire.Instance.Content.Load<WordDef[]>(path);
		WordDef[] array2 = array;
		foreach (WordDef wordDef in array2)
		{
			AddWordDef(wordDef);
		}
	}

	public void ReadWordDefsMod(string path, StringBuilder log)
	{
		if (!File.Exists(path))
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		log.AppendLine($"Reading {path}");
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			if (childNode.Name == "Item")
			{
				AddWordDef(WordDef.ParseXML(childNode));
			}
		}
	}

	public void ReadNameRulesVanilla(string path)
	{
		mNameRules = GnomanEmpire.Instance.Content.Load<NameRules>(path);
	}

	public void ReadNameRulesMod(string path, StringBuilder log)
	{
		if (File.Exists(path))
		{
			log.AppendLine($"Reading {path}");
			mNameRules = NameRules.ParseXML(path);
		}
	}

	public void AddNameRulesMod(string path, StringBuilder log)
	{
		if (File.Exists(path))
		{
			log.AppendLine($"Reading {path}");
			NameRules nameRules = NameRules.ParseXML(path);
			mNameRules.Faction.Rules.AddRange(nameRules.Faction.Rules);
			mNameRules.Squad.Rules.AddRange(nameRules.Squad.Rules);
			mNameRules.Item.Rules.AddRange(nameRules.Item.Rules);
			mNameRules.EnemyName.Rules.AddRange(nameRules.EnemyName.Rules);
		}
	}

	private void AddLanguageDef(LanguageDef languageDef)
	{
		if (!mLanguageDefs.ContainsKey(languageDef.LanguageID))
		{
			mLanguageDefs.Add(languageDef.LanguageID, languageDef);
		}
	}

	private void AddNameDef(NameDef nameDef)
	{
		if (mNameGenerators.TryGetValue(nameDef.NameID, out var value))
		{
			value.AddNames(nameDef.Names);
		}
		else
		{
			mNameGenerators.Add(nameDef.NameID, new MarkovNameGenerator(nameDef.Names, nameDef.Order, nameDef.MinLength, nameDef.MaxLength));
		}
	}

	private void AddWordDef(WordDef wordDef)
	{
		if (wordDef.Noun != null)
		{
			mNouns.Add(wordDef.Noun);
		}
		if (wordDef.Verb != null)
		{
			mVerbs.Add(wordDef.Verb);
		}
		if (wordDef.Adjective != null)
		{
			mAdjectives.Add(wordDef.Adjective);
		}
		if (wordDef.ActionNoun != null)
		{
			mActionNouns.Add(wordDef.ActionNoun);
		}
	}

	public string RandomPersonName(string languageID, GenderType gender = GenderType.Neuter)
	{
		if (!mLanguageDefs.TryGetValue(languageID, out var value))
		{
			return "";
		}
		string key = gender switch
		{
			GenderType.Male => value.MaleNameID, 
			GenderType.Female => value.FemaleNameID, 
			_ => (!(mRand.NextDouble() > 0.5)) ? value.FemaleNameID : value.MaleNameID, 
		};
		if (mNameGenerators.TryGetValue(key, out var value2))
		{
			return value2.Name();
		}
		return "";
	}

	public string RandomEnemyName(string languageID, string race, GenderType gender = GenderType.Neuter)
	{
		NameRule enemyName = mNameRules.EnemyName;
		SpeechRule rule = enemyName.Rules[mRand.Next(enemyName.Rules.Count)];
		RaceDef raceDef = GnomanEmpire.Instance.GameDefs.RaceDef(race);
		return BuildString(rule, languageID, gender, raceDef.Name);
	}

	public string RandomItemName(string languageID, string item)
	{
		NameRule item2 = mNameRules.Item;
		SpeechRule rule = item2.Rules[mRand.Next(item2.Rules.Count)];
		return BuildString(rule, languageID, GenderType.Neuter, Item.GroupName(item));
	}

	public string RandomSquadName(string languageID)
	{
		NameRule squad = mNameRules.Squad;
		SpeechRule rule = squad.Rules[mRand.Next(squad.Rules.Count)];
		return BuildString(rule, languageID);
	}

	public string RandomFactionName(string languageID)
	{
		NameRule faction = mNameRules.Faction;
		SpeechRule rule = faction.Rules[mRand.Next(faction.Rules.Count)];
		return BuildString(rule, languageID);
	}

	private string BuildString(SpeechRule rule, string languageID, GenderType gender = GenderType.Neuter, string genericName = null)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(UppercaseFirst(SpeechPartString(rule.SpeechParts[0], languageID, gender, genericName)));
		for (int i = 1; i < rule.SpeechParts.Count; i++)
		{
			string text = SpeechPartString(rule.SpeechParts[i], languageID, gender, genericName);
			if (rule.SpeechParts[i] != 0 && rule.SpeechParts[i] != PartOfSpeech.Of && rule.SpeechParts[i] != PartOfSpeech.The_Noun)
			{
				text = UppercaseFirst(text);
			}
			stringBuilder.AppendFormat(" {0}", text);
		}
		return stringBuilder.ToString();
	}

	private string SpeechPartString(PartOfSpeech speechPart, string languageID, GenderType gender, string genericName)
	{
		switch (speechPart)
		{
		case PartOfSpeech.The:
			return "the";
		case PartOfSpeech.Of:
			return "of";
		case PartOfSpeech.Land:
			return "land";
		case PartOfSpeech.Kingdom:
			return "kingdom";
		case PartOfSpeech.ProperNoun:
			return RandomPersonName(languageID, gender);
		case PartOfSpeech.GenericNoun:
			return genericName;
		case PartOfSpeech.Noun_Singular:
			return RandomNounSingular();
		case PartOfSpeech.Noun_Plural:
			return RandomNounPlural();
		case PartOfSpeech.Noun:
			return RandomNoun();
		case PartOfSpeech.The_Noun:
			if (mRand.NextDouble() >= 0.5)
			{
				return "the " + UppercaseFirst(RandomNoun());
			}
			return UppercaseFirst(RandomNoun());
		case PartOfSpeech.ActionNoun_Singular:
			return RandomActionNounSingular();
		case PartOfSpeech.ActionNoun_Plural:
			return RandomActionNounPlural();
		case PartOfSpeech.ActionNoun:
			return RandomActionNoun();
		case PartOfSpeech.Compound_Noun_Singular:
			return RandomNounSingular() + RandomNounSingular();
		case PartOfSpeech.Compound_Noun_Plural:
			return RandomNounSingular() + RandomNounPlural();
		case PartOfSpeech.Compound_ActionNoun_Singular:
			return RandomNounSingular() + RandomActionNounSingular();
		case PartOfSpeech.Compound_ActionNoun_Plural:
			return RandomNounSingular() + RandomActionNounPlural();
		case PartOfSpeech.Adjective:
			return RandomAdjective();
		case PartOfSpeech.Verb:
			return RandomVerbDef().Verb;
		case PartOfSpeech.Verb_SimplePresent:
			return RandomVerbDef().SimplePresent;
		case PartOfSpeech.Verb_SimplePast:
			return RandomVerbDef().SimplePast;
		case PartOfSpeech.Verb_PastParticiple:
			return RandomVerbDef().PastParticiple;
		case PartOfSpeech.Verb_PresentParticiple:
			return RandomVerbDef().PresentParticiple;
		case PartOfSpeech.Compound_Verb_PresentParticiple:
			return RandomVerbDef().PresentParticiple + RandomNounSingular();
		default:
			return "";
		}
	}

	private NounDef RandomNounDef()
	{
		return mNouns[mRand.Next(mNouns.Count)];
	}

	private string RandomNounSingular()
	{
		return RandomNounDef().Singular;
	}

	private string RandomNounPlural()
	{
		return RandomNounDef().Plural;
	}

	private string RandomNoun()
	{
		if (mRand.NextDouble() >= 0.5)
		{
			return RandomNounSingular();
		}
		return RandomNounPlural();
	}

	private ActionNounDef RandomActionNounDef()
	{
		return mActionNouns[mRand.Next(mActionNouns.Count)];
	}

	private string RandomActionNounSingular()
	{
		return RandomActionNounDef().Singular;
	}

	private string RandomActionNounPlural()
	{
		return RandomActionNounDef().Plural;
	}

	private string RandomActionNoun()
	{
		if (mRand.NextDouble() >= 0.5)
		{
			return RandomActionNounSingular();
		}
		return RandomActionNounPlural();
	}

	private string RandomAdjective()
	{
		return mAdjectives[mRand.Next(mAdjectives.Count)].Adjective;
	}

	private VerbDef RandomVerbDef()
	{
		return mVerbs[mRand.Next(mVerbs.Count)];
	}

	public static string UppercaseFirst(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return string.Empty;
		}
		char[] array = s.ToCharArray();
		array[0] = char.ToUpper(array[0]);
		return new string(array);
	}

	public static bool IsLowerCaseVowel(char c)
	{
		return c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u';
	}
}
