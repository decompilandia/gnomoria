using System.IO;

namespace Game;

public class CharacterAttribute
{
	private int mAttributeLevel;

	private int mStartingAttributeLevel;

	private float mExperience;

	public int AttributeLevel => mAttributeLevel;

	public int StartingAttributeLevel => mStartingAttributeLevel;

	public float Experience => mExperience;

	public CharacterAttribute()
	{
		mStartingAttributeLevel = 100;
		mAttributeLevel = 100;
		mExperience = 0f;
	}

	public CharacterAttribute(BinaryReader reader)
	{
		mStartingAttributeLevel = reader.ReadInt32();
		mAttributeLevel = reader.ReadInt32();
		mExperience = reader.ReadSingle();
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mStartingAttributeLevel);
		writer.Write(mAttributeLevel);
		writer.Write(mExperience);
	}

	public bool Increase(float xp)
	{
		mExperience += xp;
		float num = 10f + (float)(mAttributeLevel - mStartingAttributeLevel) * 5f;
		if (mExperience > num)
		{
			mAttributeLevel++;
			mExperience -= num;
			return true;
		}
		return false;
	}

	public void SetAttributeLevel(int level)
	{
		mStartingAttributeLevel = level;
		mAttributeLevel = level;
		mExperience = 0f;
	}

	public void ApplyPenalty(float percent)
	{
		mAttributeLevel = (int)((float)(mAttributeLevel - mStartingAttributeLevel) * percent) + mStartingAttributeLevel;
		mExperience = 0f;
	}
}
