using System;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class Mind
{
	private Character mCharacter;

	private uint mCharacterID;

	private float mHappinessLevel;

	private Profession mProfession;

	private int mProfessionID;

	public float HappinessLevel => mHappinessLevel;

	public bool IsUpset => mHappinessLevel < 25f;

	public bool IsUnhappy => mHappinessLevel < 50f;

	public Profession Profession
	{
		get
		{
			return mProfession;
		}
		set
		{
			mProfession = value;
		}
	}

	public Mind(Character character)
	{
		mCharacter = character;
		mHappinessLevel = 50f;
		mProfession = new Profession("Custom");
	}

	public Mind(BinaryReader reader)
	{
		mCharacterID = reader.ReadUInt32();
		mHappinessLevel = reader.ReadSingle();
		mProfessionID = reader.ReadInt32();
		if (mProfessionID == -1)
		{
			mProfession = new Profession(reader);
		}
	}

	public void OnSerializationComplete()
	{
		mCharacter = GnomanEmpire.Instance.EntityManager.Entity(mCharacterID) as Character;
		if (mProfessionID != -1)
		{
			mProfession = GnomanEmpire.Instance.Fortress.Professions[mProfessionID];
		}
	}

	public void Serialize(BinaryWriter writer)
	{
		if (mCharacter == null)
		{
			writer.Write(uint.MaxValue);
		}
		else
		{
			writer.Write(mCharacter.ID);
		}
		writer.Write(mHappinessLevel);
		int num = GnomanEmpire.Instance.Fortress.Professions.IndexOf(mProfession);
		writer.Write(num);
		if (num == -1)
		{
			mProfession.Serialize(writer);
		}
	}

	public void OnDelete()
	{
		mCharacter = null;
	}

	public void Update(float dt)
	{
		float num = 1f;
		if (mHappinessLevel > 50f)
		{
			num = -1f;
		}
		float num2 = 1f / 12f * dt * num;
		if (Math.Abs(mHappinessLevel - 50f) < num2)
		{
			mHappinessLevel = 50f;
		}
		else
		{
			mHappinessLevel += num2;
		}
	}

	public float CombatValue()
	{
		if (mCharacter.Squad != null)
		{
			float num = 0f;
			Character[] members = mCharacter.Squad.Members;
			foreach (Character character in members)
			{
				if (character != null && character != mCharacter)
				{
					num += character.CombatValue();
				}
			}
			return num;
		}
		FactionType type = GnomanEmpire.Instance.World.AIDirector.Faction(mCharacter.FactionID).FactionDef.Type;
		if (type == FactionType.Wild || type == FactionType.EnemyCiv || type == FactionType.EnemySmall || type == FactionType.Subteranean || type == FactionType.Mant || type == FactionType.Beetle || type == FactionType.Undead)
		{
			return 1000f;
		}
		return 0f;
	}

	public float HappinessModifier()
	{
		if (mHappinessLevel >= 50f)
		{
			return mHappinessLevel / 50f;
		}
		return (mHappinessLevel + 50f) / 100f;
	}

	public void AdjustHappiness(float delta)
	{
		mHappinessLevel = Math.Max(MathHelper.Clamp(mHappinessLevel + delta, 0f, 100f), -25f);
	}

	public string Title()
	{
		return mProfession.Title;
	}

	public bool IsSkillAllowed(string skill)
	{
		return mProfession.AllowedSkills.IsSkillAllowed(skill);
	}

	public bool AllowedToPerformJob(Job job)
	{
		return IsSkillAllowed(job.SkillUsed);
	}

	public bool AllowedToPerformJobType(JobType jobType)
	{
		return IsSkillAllowed(GnomanEmpire.Instance.GameDefs.JobSettings.GetJobSkillID(jobType));
	}

	public void SetCharacter(Character character)
	{
		if (character.Mind == this)
		{
			mCharacter = character;
		}
	}
}
