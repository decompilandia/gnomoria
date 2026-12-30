using System.Collections.Generic;
using System.IO;

namespace GameLibrary;

public class SkillGroup
{
	private class Pre81SkillGroup
	{
		private uint[] mAllowedSkills;

		public uint[] AllowedSkills => mAllowedSkills;

		public Pre81SkillGroup()
		{
			float num = 2.375f;
			mAllowedSkills = new uint[(int)num];
			for (uint num2 = 0u; num2 < mAllowedSkills.Length; num2++)
			{
				mAllowedSkills[num2] = uint.MaxValue;
			}
		}

		public Pre81SkillGroup(uint[] items)
		{
			float num = 2.375f;
			mAllowedSkills = new uint[(int)num];
			for (uint num2 = 0u; num2 < mAllowedSkills.Length; num2++)
			{
				mAllowedSkills[num2] = 0u;
			}
			if (items.Length <= mAllowedSkills.Length)
			{
				for (uint num3 = 0u; num3 < items.Length; num3++)
				{
					mAllowedSkills[num3] = items[num3];
				}
			}
		}

		public static Pre81SkillGroup Construct(BinaryReader reader)
		{
			int num = reader.ReadInt32();
			uint[] array = new uint[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = reader.ReadUInt32();
			}
			return new Pre81SkillGroup(array);
		}

		public void Serialize(BinaryWriter writer)
		{
			writer.Write(mAllowedSkills.Length);
			uint[] array = mAllowedSkills;
			foreach (uint value in array)
			{
				writer.Write(value);
			}
		}

		public bool IsSkillAllowed(CharacterSkillType id)
		{
			uint num = Value(id);
			return (mAllowedSkills[Index(id)] & num) == num;
		}

		public void AddSkill(CharacterSkillType id)
		{
			mAllowedSkills[Index(id)] |= Value(id);
		}

		public void RemoveSkill(CharacterSkillType id)
		{
			mAllowedSkills[Index(id)] &= ~Value(id);
		}

		public void ClearAll()
		{
			for (uint num = 0u; num < mAllowedSkills.Length; num++)
			{
				mAllowedSkills[num] = 0u;
			}
		}

		private int Index(CharacterSkillType id)
		{
			return (int)id / 32;
		}

		private uint Value(CharacterSkillType id)
		{
			return (uint)(1 << (int)id % 32);
		}

		public void ConvertToHashSet(out HashSet<string> allowedSkills)
		{
			allowedSkills = new HashSet<string>();
			for (CharacterSkillType characterSkillType = CharacterSkillType.Mining; characterSkillType < CharacterSkillType.Count; characterSkillType++)
			{
				if (IsSkillAllowed(characterSkillType))
				{
					allowedSkills.Add(characterSkillType.ToString());
				}
			}
		}
	}

	private HashSet<string> mAllowedSkills;

	public HashSet<string> AllowedSkills => mAllowedSkills;

	public SkillGroup()
	{
		mAllowedSkills = new HashSet<string>();
	}

	public SkillGroup(HashSet<string> skills)
	{
		mAllowedSkills = new HashSet<string>(skills);
	}

	public SkillGroup(uint[] items)
	{
		Pre81SkillGroup pre81SkillGroup = new Pre81SkillGroup(items);
		pre81SkillGroup.ConvertToHashSet(out mAllowedSkills);
	}

	public SkillGroup(BinaryReader reader, uint saveVersion)
	{
		int num = reader.ReadInt32();
		mAllowedSkills = new HashSet<string>();
		for (int i = 0; i < num; i++)
		{
			mAllowedSkills.Add(reader.ReadString());
		}
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mAllowedSkills.Count);
		foreach (string mAllowedSkill in mAllowedSkills)
		{
			writer.Write(mAllowedSkill);
		}
	}

	public bool IsSkillAllowed(string id)
	{
		return mAllowedSkills.Contains(id);
	}

	public void AddSkill(string id)
	{
		mAllowedSkills.Add(id);
	}

	public void RemoveSkill(string id)
	{
		mAllowedSkills.Remove(id);
	}

	public void ClearAll()
	{
		mAllowedSkills.Clear();
	}
}
