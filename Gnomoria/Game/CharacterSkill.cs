using System;
using System.IO;

namespace Game;

public class CharacterSkill
{
	private int mSkillLevel;

	private int mStartingSkillLevel;

	private float mExperience;

	public int SkillLevel => mSkillLevel;

	public int StartingSkillLevel => mStartingSkillLevel;

	public float Experience => mExperience;

	public CharacterSkill()
	{
		mStartingSkillLevel = SetStartingSkillLevel(1, 20, 10);
		mSkillLevel = mStartingSkillLevel;
		mExperience = 0f;
	}

	public CharacterSkill(BinaryReader reader)
	{
		mStartingSkillLevel = reader.ReadInt32();
		mSkillLevel = reader.ReadInt32();
		mExperience = reader.ReadSingle();
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mStartingSkillLevel);
		writer.Write(mSkillLevel);
		writer.Write(mExperience);
	}

	private int SetStartingSkillLevel(int min, int max, int mean)
	{
		double a = GnomanEmpire.MappedNormalDistribution(min, max, mean, (float)Math.Max(mean - min, max - mean) * 0.25f);
		return (int)Math.Round(a);
	}

	public bool Increase(float xp)
	{
		mExperience += xp;
		float num = 10f + (float)(mSkillLevel - mStartingSkillLevel) * 5f;
		if (mExperience > num)
		{
			mSkillLevel++;
			mExperience -= num;
			return true;
		}
		return false;
	}

	public void SetSkillLevel(int level)
	{
		mStartingSkillLevel = level;
		mSkillLevel = level;
		mExperience = 0f;
	}

	public void ApplyPenalty(float percent)
	{
		mSkillLevel = (int)((float)(mSkillLevel - mStartingSkillLevel) * percent) + mStartingSkillLevel;
		mExperience = 0f;
	}
}
