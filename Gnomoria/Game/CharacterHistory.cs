using System;
using System.Collections.Generic;
using System.IO;
using GameLibrary;

namespace Game;

public class CharacterHistory
{
	private uint mID;

	private string mRaceID;

	private RaceDef mRaceDef;

	private RaceClassDef mRaceClassDef;

	private uint mFactionID;

	private string mName;

	private GenderType mGender;

	private uint mJoinDate;

	private uint mDiedDate;

	private Dictionary<string, CharacterSkill> mSkills;

	private CharacterAttribute[] mAttributes;

	private Dictionary<uint, CharacterHistory> mKills;

	private List<uint> mKillIDs;

	protected string[] mTemplateMaterialIDs;

	public uint CharacterID
	{
		get
		{
			return mID;
		}
		set
		{
			mID = value;
		}
	}

	public string RaceID => mRaceID;

	public RaceDef RaceDef => mRaceDef;

	public RaceClassDef RaceClassDef => mRaceClassDef;

	public uint FactionID => mFactionID;

	public GenderType Gender => mGender;

	public uint JoinDate => mJoinDate;

	public uint DiedDate => mDiedDate;

	public Dictionary<uint, CharacterHistory> Kills => mKills;

	public string[] TemplateMaterialIDs => (mTemplateMaterialIDs != null) ? mTemplateMaterialIDs : RaceClassDef.TemplateMaterialIDs;

	public CharacterHistory(string raceID, uint factionID, string name = "")
	{
		mName = name;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		mRaceID = raceID;
		mRaceDef = gameDefs.RaceDef(mRaceID);
		mRaceClassDef = null;
		mFactionID = factionID;
		GenerateGender(mRaceDef);
		mJoinDate = GnomanEmpire.Instance.Region.Day;
		mDiedDate = uint.MaxValue;
		mSkills = new Dictionary<string, CharacterSkill>();
		foreach (KeyValuePair<string, SkillDef> skillDef in gameDefs.SkillDefs)
		{
			mSkills.Add(skillDef.Key, new CharacterSkill());
		}
		mAttributes = new CharacterAttribute[5];
		for (int i = 0; i < mAttributes.Length; i++)
		{
			mAttributes[i] = new CharacterAttribute();
		}
		for (int i = 0; i < mRaceDef.Attributes.Count; i++)
		{
			AttributeDef attributeDef = mRaceDef.Attributes[i];
			double a = GnomanEmpire.MappedNormalDistribution(attributeDef.Min, attributeDef.Max, attributeDef.Mean, (float)Math.Max(attributeDef.Mean - attributeDef.Min, attributeDef.Max - attributeDef.Mean) * 0.25f);
			SetAttributeLevel(attributeDef.Attribute, (int)Math.Round(a));
		}
		mKills = new Dictionary<uint, CharacterHistory>();
		mTemplateMaterialIDs = null;
	}

	public CharacterHistory(string raceID, uint factionID, RaceClassDef raceClassDef, string name = "")
	{
		mName = name;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		mRaceID = raceID;
		mRaceDef = gameDefs.RaceDef(mRaceID);
		mRaceClassDef = raceClassDef;
		mFactionID = factionID;
		GenerateGender(mRaceDef);
		mJoinDate = GnomanEmpire.Instance.Region.Day;
		mDiedDate = uint.MaxValue;
		mSkills = new Dictionary<string, CharacterSkill>();
		foreach (KeyValuePair<string, SkillDef> skillDef in gameDefs.SkillDefs)
		{
			mSkills.Add(skillDef.Key, new CharacterSkill());
		}
		mAttributes = new CharacterAttribute[5];
		for (int i = 0; i < mAttributes.Length; i++)
		{
			mAttributes[i] = new CharacterAttribute();
		}
		for (int i = 0; i < mRaceDef.Attributes.Count; i++)
		{
			AttributeDef attributeDef = mRaceDef.Attributes[i];
			double a = GnomanEmpire.MappedNormalDistribution(attributeDef.Min, attributeDef.Max, attributeDef.Mean, (float)Math.Max(attributeDef.Mean - attributeDef.Min, attributeDef.Max - attributeDef.Mean) * 0.25f);
			SetAttributeLevel(attributeDef.Attribute, (int)Math.Round(a));
		}
		foreach (AttributeDef attribute in mRaceClassDef.Attributes)
		{
			double a = GnomanEmpire.MappedNormalDistribution(attribute.Min, attribute.Max, attribute.Mean, (float)Math.Max(attribute.Mean - attribute.Min, attribute.Max - attribute.Mean) * 0.25f);
			SetAttributeLevel(attribute.Attribute, (int)Math.Round(a));
		}
		foreach (StartingSkillDef skill in mRaceClassDef.Skills)
		{
			double a = GnomanEmpire.MappedNormalDistribution(skill.Min, skill.Max, skill.Mean, (float)Math.Max(skill.Mean - skill.Min, skill.Max - skill.Mean) * 0.25f);
			SetSkillLevel(skill.Skill, (int)Math.Round(a));
		}
		mKills = new Dictionary<uint, CharacterHistory>();
		mTemplateMaterialIDs = mRaceClassDef.TemplateMaterialIDs;
	}

	public CharacterHistory(BinaryReader reader)
	{
		mID = reader.ReadUInt32();
		mName = reader.ReadString();
		if (GnomanEmpire.Instance.LoadingSaveVersion < 82)
		{
			mRaceID = AIDirector.ConvertRaceID(reader.ReadInt32());
		}
		else
		{
			mRaceID = reader.ReadString();
		}
		mRaceDef = GnomanEmpire.Instance.GameDefs.RaceDef(mRaceID);
		mFactionID = reader.ReadUInt32();
		int squadIndex = reader.ReadInt32();
		if (squadIndex > -1)
		{
			int raceClassIndex = reader.ReadInt32();
			Faction faction = GnomanEmpire.Instance.World.AIDirector.Faction(FactionID);
			if (faction != null)
			{
				if (GnomanEmpire.Instance.LoadingSaveVersion < 14 && faction.FactionDef.Type == FactionType.EnemyCiv)
				{
					Faction.ConvertGoblinIndices(ref squadIndex, ref raceClassIndex);
				}
				else if (GnomanEmpire.Instance.LoadingSaveVersion < 82)
				{
					if (faction.FactionDef.Type == FactionType.Beetle)
					{
						Faction.ConvertBeetleIndices(ref squadIndex, ref raceClassIndex);
					}
					else if (faction.FactionDef.Type == FactionType.Subteranean)
					{
						Faction.ConvertSubteraneanIndices(ref squadIndex, ref raceClassIndex);
					}
				}
				mRaceClassDef = faction.FactionDef.Squads[squadIndex].Classes[raceClassIndex];
			}
		}
		mGender = (GenderType)reader.ReadInt32();
		mJoinDate = reader.ReadUInt32();
		mDiedDate = reader.ReadUInt32();
		if (GnomanEmpire.Instance.LoadingSaveVersion < 81)
		{
			ReadSkill_Pre81(reader);
		}
		else
		{
			int num = reader.ReadInt32();
			mSkills = new Dictionary<string, CharacterSkill>(num);
			for (int i = 0; i < num; i++)
			{
				string key = reader.ReadString();
				mSkills.Add(key, new CharacterSkill(reader));
			}
		}
		mAttributes = new CharacterAttribute[5];
		for (int i = 0; i < mAttributes.Length; i++)
		{
			mAttributes[i] = new CharacterAttribute(reader);
		}
		int num2 = reader.ReadInt32();
		mKillIDs = new List<uint>(num2);
		mKills = new Dictionary<uint, CharacterHistory>(num2);
		for (int i = 0; i < num2; i++)
		{
			mKillIDs.Add(reader.ReadUInt32());
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 59 && mRaceClassDef != null)
		{
			mTemplateMaterialIDs = mRaceClassDef.TemplateMaterialIDs;
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 75)
		{
			if (reader.ReadBoolean())
			{
				num2 = reader.ReadInt32();
				mTemplateMaterialIDs = new string[num2];
				for (int i = 0; i < num2; i++)
				{
					mTemplateMaterialIDs[i] = ((Material)reader.ReadInt32()).ToString();
				}
			}
		}
		else if (reader.ReadBoolean())
		{
			num2 = reader.ReadInt32();
			mTemplateMaterialIDs = new string[num2];
			for (int i = 0; i < num2; i++)
			{
				mTemplateMaterialIDs[i] = reader.ReadString();
			}
		}
	}

	private void ReadSkill_Pre81(BinaryReader reader)
	{
		CharacterSkill[] array = new CharacterSkill[44];
		if (GnomanEmpire.Instance.LoadingSaveVersion < 9)
		{
			if (GnomanEmpire.Instance.LoadingSaveVersion < 5)
			{
				for (int i = 0; i < array.Length - 5; i++)
				{
					array[i] = new CharacterSkill(reader);
				}
				GenerateRangedCombatSkills(array);
			}
			else
			{
				for (int i = 0; i < array.Length - 2; i++)
				{
					array[i] = new CharacterSkill(reader);
				}
			}
			GenerateDoctorSkills(array);
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 23)
		{
			for (int i = 0; i < array.Length - 2; i++)
			{
				array[i] = new CharacterSkill(reader);
			}
			GenerateBonecarverSkills(array);
			GenerateProspectingSkills(array);
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 42)
		{
			for (int i = 0; i < array.Length - 1; i++)
			{
				array[i] = new CharacterSkill(reader);
			}
			GenerateProspectingSkills(array);
		}
		else
		{
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new CharacterSkill(reader);
			}
		}
		mSkills = new Dictionary<string, CharacterSkill>();
		for (int i = 0; i < array.Length; i++)
		{
			mSkills.Add(((CharacterSkillType)i).ToString(), array[i]);
		}
	}

	private void GenerateRangedCombatSkills(CharacterSkill[] Skills)
	{
		double a = GnomanEmpire.MappedNormalDistribution(1, 20, 10f, 2.5f);
		Skills[37] = new CharacterSkill();
		Skills[37].SetSkillLevel((int)Math.Round(a));
		a = GnomanEmpire.MappedNormalDistribution(1, 20, 10f, 2.5f);
		Skills[38] = new CharacterSkill();
		Skills[38].SetSkillLevel((int)Math.Round(a));
		a = GnomanEmpire.MappedNormalDistribution(1, 20, 10f, 2.5f);
		Skills[39] = new CharacterSkill();
		Skills[39].SetSkillLevel((int)Math.Round(a));
	}

	private void GenerateDoctorSkills(CharacterSkill[] Skills)
	{
		double a = GnomanEmpire.MappedNormalDistribution(1, 20, 10f, 2.5f);
		Skills[40] = new CharacterSkill();
		Skills[40].SetSkillLevel((int)Math.Round(a));
		a = GnomanEmpire.MappedNormalDistribution(1, 20, 10f, 2.5f);
		Skills[41] = new CharacterSkill();
		Skills[41].SetSkillLevel((int)Math.Round(a));
	}

	private void GenerateBonecarverSkills(CharacterSkill[] Skills)
	{
		double a = GnomanEmpire.MappedNormalDistribution(1, 20, 10f, 2.5f);
		Skills[42] = new CharacterSkill();
		Skills[42].SetSkillLevel((int)Math.Round(a));
	}

	private void GenerateProspectingSkills(CharacterSkill[] Skills)
	{
		double a = GnomanEmpire.MappedNormalDistribution(1, 20, 10f, 2.5f);
		Skills[43] = new CharacterSkill();
		Skills[43].SetSkillLevel((int)Math.Round(a));
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mID);
		writer.Write(mName);
		writer.Write(mRaceID);
		writer.Write(mFactionID);
		if (mRaceClassDef == null)
		{
			writer.Write(-1);
		}
		else
		{
			Faction faction = GnomanEmpire.Instance.World.AIDirector.Faction(FactionID);
			for (int i = 0; i < faction.FactionDef.Squads.Count; i++)
			{
				int num = faction.FactionDef.Squads[i].Classes.IndexOf(mRaceClassDef);
				if (num != -1)
				{
					writer.Write(i);
					writer.Write(num);
					break;
				}
			}
		}
		writer.Write((int)mGender);
		writer.Write(mJoinDate);
		writer.Write(mDiedDate);
		writer.Write(mSkills.Count);
		foreach (KeyValuePair<string, CharacterSkill> mSkill in mSkills)
		{
			writer.Write(mSkill.Key);
			mSkill.Value.Serialize(writer);
		}
		for (int i = 0; i < mAttributes.Length; i++)
		{
			mAttributes[i].Serialize(writer);
		}
		writer.Write(mKills.Count);
		foreach (KeyValuePair<uint, CharacterHistory> mKill in mKills)
		{
			writer.Write(mKill.Key);
		}
		if (mTemplateMaterialIDs != null)
		{
			writer.Write(value: true);
			writer.Write(mTemplateMaterialIDs.Length);
			string[] array = mTemplateMaterialIDs;
			foreach (string value in array)
			{
				writer.Write(value);
			}
		}
		else
		{
			writer.Write(value: false);
		}
	}

	public void OnSerializationComplete()
	{
		HistoryManager historyManager = GnomanEmpire.Instance.Region.Fortress.HistoryManager;
		if (mKillIDs == null)
		{
			return;
		}
		foreach (uint mKillID in mKillIDs)
		{
			mKills.Add(mKillID, historyManager.History(mKillID));
		}
	}

	private void GenerateGender(RaceDef raceDef)
	{
		float num = 0f;
		GenderDef[] genders = raceDef.Genders;
		foreach (GenderDef genderDef in genders)
		{
			num += genderDef.RandomWeight;
		}
		float num2 = (float)GnomanEmpire.Instance.Rand.NextDouble() * num;
		float num3 = 0f;
		genders = raceDef.Genders;
		foreach (GenderDef genderDef in genders)
		{
			num3 += genderDef.RandomWeight;
			if (num2 < num3)
			{
				mGender = genderDef.Gender;
				break;
			}
		}
	}

	public void SetGender(GenderType gender)
	{
		mGender = gender;
	}

	public string Name()
	{
		return HasUniqueName() ? mName : GenerateName();
	}

	private string GenerateName()
	{
		string text = GenderName();
		if (mRaceClassDef != null && TemplateMaterialIDs != null && TemplateMaterialIDs.Length > 0)
		{
			MaterialProperty materialProperty = GnomanEmpire.Instance.GameDefs.MaterialDef(TemplateMaterialIDs[0]);
			return $"{materialProperty.GroupNameOrName()} {text}";
		}
		return text;
	}

	private string GenderName()
	{
		if (HasUniqueName())
		{
			return mName;
		}
		GenderDef[] genders = mRaceDef.Genders;
		foreach (GenderDef genderDef in genders)
		{
			if (genderDef.Gender == mGender)
			{
				return genderDef.Name;
			}
		}
		return mRaceDef.Name;
	}

	public static string GenderPlusName(string raceID, GenderType gender)
	{
		RaceDef raceDef = GnomanEmpire.Instance.GameDefs.RaceDef(raceID);
		string text = "";
		switch (gender)
		{
		case GenderType.Male:
			text = "male ";
			break;
		case GenderType.Female:
			text = "female ";
			break;
		}
		return text + raceDef.Name;
	}

	public void SetName(string name)
	{
		mName = name;
	}

	public bool HasUniqueName()
	{
		return mName != "";
	}

	public string Pronoun()
	{
		return mGender switch
		{
			GenderType.Neuter => "it", 
			GenderType.Male => "he", 
			GenderType.Female => "she", 
			_ => null, 
		};
	}

	public string PossessivePronoun()
	{
		return mGender switch
		{
			GenderType.Neuter => "its", 
			GenderType.Male => "his", 
			GenderType.Female => "her", 
			_ => null, 
		};
	}

	public int SkillLevel(string id)
	{
		if (mSkills.TryGetValue(id, out var value))
		{
			return value.SkillLevel;
		}
		return 1;
	}

	public float SkillModifier(string id)
	{
		return (float)SkillLevel(id) / 100f;
	}

	public bool IncreaseSkill(string id, float xp)
	{
		if (mSkills.TryGetValue(id, out var value))
		{
			return value.Increase(xp);
		}
		return false;
	}

	public void SetSkillLevel(string id, int level)
	{
		if (mSkills.TryGetValue(id, out var value))
		{
			value.SetSkillLevel(level);
		}
	}

	public float AttributeLevel(CharacterAttributeType type)
	{
		return (float)RawAttributeLevel(type) / 100f;
	}

	public int RawAttributeLevel(CharacterAttributeType type)
	{
		if (type >= CharacterAttributeType.Count)
		{
			return 100;
		}
		return mAttributes[(int)type].AttributeLevel;
	}

	public int AttributeDeltaLevel(CharacterAttributeType type)
	{
		if (type >= CharacterAttributeType.Count)
		{
			return 0;
		}
		return mAttributes[(int)type].AttributeLevel - mAttributes[(int)type].StartingAttributeLevel;
	}

	public bool IncreaseAttribute(CharacterAttributeType type, float xp)
	{
		if (type >= CharacterAttributeType.Count)
		{
			return false;
		}
		return mAttributes[(int)type].Increase(xp);
	}

	public void SetAttributeLevel(CharacterAttributeType type, int level)
	{
		if (type < CharacterAttributeType.Count)
		{
			mAttributes[(int)type].SetAttributeLevel(level);
		}
	}

	public Character Character()
	{
		return GnomanEmpire.Instance.EntityManager.Entity(mID) as Character;
	}

	public void Killed(Character victim)
	{
		mKills.Add(victim.ID, victim.History);
		if (FactionID != Faction.PlayerFactionID && !HasUniqueName())
		{
			Faction faction = GnomanEmpire.Instance.World.AIDirector.Faction(Faction.PlayerFactionID);
			if ((float)mKills.Count >= (float)faction.Members.Count / 3f || mKills.Count >= 10)
			{
				GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
				RaceDef raceDef = gameDefs.RaceDef(mRaceID);
				string text = gameDefs.LanguageSettings.RandomEnemyName(raceDef.LanguageID, mRaceID, mGender);
				GnomanEmpire.Instance.World.NotificationManager.AddNotification($"a {Name()} is now known as {text}");
				SetName(text);
			}
		}
	}

	public void Died()
	{
		mDiedDate = GnomanEmpire.Instance.Region.Day;
	}

	public void Ressurrect()
	{
		mDiedDate = uint.MaxValue;
		foreach (KeyValuePair<string, CharacterSkill> mSkill in mSkills)
		{
			mSkill.Value.ApplyPenalty(0.5f);
		}
		CharacterAttribute[] array = mAttributes;
		foreach (CharacterAttribute characterAttribute in array)
		{
			characterAttribute.ApplyPenalty(0.5f);
		}
	}

	public void CopyHistory(CharacterHistory source)
	{
		mName = source.mName;
		mGender = source.Gender;
		foreach (KeyValuePair<string, CharacterSkill> mSkill in source.mSkills)
		{
			if (mSkills.TryGetValue(mSkill.Key, out var value))
			{
				value.SetSkillLevel(mSkill.Value.SkillLevel);
			}
		}
		for (int i = 0; i < mAttributes.Length; i++)
		{
			mAttributes[i].SetAttributeLevel(source.mAttributes[i].AttributeLevel);
		}
	}

	public void ConvertHistory(CharacterHistory source)
	{
		CopyHistory(source);
		mJoinDate = source.JoinDate;
		foreach (KeyValuePair<uint, CharacterHistory> mKill in source.mKills)
		{
			mKills.Add(mKill.Key, mKill.Value);
		}
	}

	public void SetRaceClassDef(RaceClassDef raceClass)
	{
		mRaceClassDef = raceClass;
	}
}
