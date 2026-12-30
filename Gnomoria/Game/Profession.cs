using System.Collections.Generic;
using System.IO;
using System.Text;
using GameLibrary;

namespace Game;

public class Profession
{
	private string mTitle;

	private SkillGroup mAllowedSkills;

	private Uniform mUniform;

	private int mUniformIndex;

	private bool mUseDefaultUniform;

	private List<JobGroup> mJobOrder;

	public string Title
	{
		get
		{
			return mTitle;
		}
		set
		{
			mTitle = value;
		}
	}

	public SkillGroup AllowedSkills
	{
		get
		{
			return mAllowedSkills;
		}
		set
		{
			mAllowedSkills = value;
		}
	}

	public Uniform Uniform
	{
		get
		{
			if (mUseDefaultUniform)
			{
				return GnomanEmpire.Instance.Fortress.Military.DefaultUniform;
			}
			return mUniform;
		}
	}

	public bool IsUsingDefaultUniform => mUseDefaultUniform;

	public List<JobGroup> JobGroupOrder => mJobOrder;

	public Profession(string title)
	{
		mTitle = title;
		mAllowedSkills = new SkillGroup();
		foreach (string defaultAllowedSkill in GnomanEmpire.Instance.GameDefs.CharacterSettings.DefaultAllowedSkills)
		{
			mAllowedSkills.AddSkill(defaultAllowedSkill);
		}
		mUniform = null;
		mUseDefaultUniform = true;
		mJobOrder = new List<JobGroup>();
		mJobOrder.Add(JobGroup.Mining);
		mJobOrder.Add(JobGroup.Agriculture);
		mJobOrder.Add(JobGroup.Build);
		mJobOrder.Add(JobGroup.Mechanic);
		mJobOrder.Add(JobGroup.Hospital);
		mJobOrder.Add(JobGroup.Workshop);
		mJobOrder.Add(JobGroup.Farm);
		mJobOrder.Add(JobGroup.Grove);
		mJobOrder.Add(JobGroup.Pasture);
		mJobOrder.Add(JobGroup.Tinker);
		mJobOrder.Add(JobGroup.Hauling);
	}

	public Profession(BinaryReader reader)
	{
		mTitle = reader.ReadString();
		if (GnomanEmpire.Instance.LoadingSaveVersion < 81)
		{
			int num = reader.ReadInt32();
			uint[] array = new uint[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = reader.ReadUInt32();
			}
			mAllowedSkills = new SkillGroup(array);
			foreach (string defaultAllowedSkill in GnomanEmpire.Instance.GameDefs.CharacterSettings.DefaultAllowedSkills)
			{
				mAllowedSkills.AddSkill(defaultAllowedSkill);
			}
		}
		else
		{
			mAllowedSkills = new SkillGroup(reader, GnomanEmpire.Instance.LoadingSaveVersion);
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 9)
		{
			mAllowedSkills.RemoveSkill(CharacterSkillType.Medic.ToString());
			mAllowedSkills.RemoveSkill(CharacterSkillType.Caretaking.ToString());
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 23)
		{
			mAllowedSkills.RemoveSkill(CharacterSkillType.Bonecarving.ToString());
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 42)
		{
			mAllowedSkills.RemoveSkill(CharacterSkillType.Prospecting.ToString());
		}
		mUniformIndex = -1;
		mUseDefaultUniform = true;
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 31)
		{
			mUniformIndex = reader.ReadInt32();
			mUseDefaultUniform = reader.ReadBoolean();
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 32)
		{
			int num = reader.ReadInt32();
			mJobOrder = new List<JobGroup>(num);
			for (int i = 0; i < num; i++)
			{
				mJobOrder.Add((JobGroup)reader.ReadInt32());
			}
			return;
		}
		mJobOrder = new List<JobGroup>();
		mJobOrder.Add(JobGroup.Mining);
		mJobOrder.Add(JobGroup.Agriculture);
		mJobOrder.Add(JobGroup.Build);
		mJobOrder.Add(JobGroup.Mechanic);
		mJobOrder.Add(JobGroup.Hospital);
		mJobOrder.Add(JobGroup.Workshop);
		mJobOrder.Add(JobGroup.Farm);
		mJobOrder.Add(JobGroup.Grove);
		mJobOrder.Add(JobGroup.Pasture);
		mJobOrder.Add(JobGroup.Tinker);
		mJobOrder.Add(JobGroup.Hauling);
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mTitle);
		mAllowedSkills.Serialize(writer);
		writer.Write(GnomanEmpire.Instance.Fortress.Military.Uniforms.IndexOf(mUniform));
		writer.Write(mUseDefaultUniform);
		writer.Write(mJobOrder.Count);
		foreach (JobGroup item in mJobOrder)
		{
			writer.Write((int)item);
		}
	}

	public void OnSerializationComplete()
	{
		Military military = GnomanEmpire.Instance.Fortress.Military;
		if (mUniformIndex >= 0 && mUniformIndex < military.Uniforms.Count)
		{
			mUniform = military.Uniforms[mUniformIndex];
		}
		else
		{
			mUniform = null;
		}
	}

	public void Export(StreamWriter writer)
	{
		writer.WriteLine($"[{mTitle}]");
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		List<string> laborSkills = gameDefs.CharacterSettings.LaborSkills;
		foreach (string item in laborSkills)
		{
			if (mAllowedSkills.IsSkillAllowed(item))
			{
				writer.WriteLine($"{gameDefs.SkillDef(item).Title} = 1");
			}
		}
		StringBuilder stringBuilder = new StringBuilder("JobPriority = ");
		foreach (JobGroup item2 in mJobOrder)
		{
			if (stringBuilder.ToString() != "JobPriority = ")
			{
				stringBuilder.Append(';');
			}
			stringBuilder.Append(item2.ToString());
		}
		writer.WriteLine(stringBuilder.ToString());
		writer.WriteLine("");
	}

	public void UseDefaultUniform()
	{
		mUniform = null;
		mUseDefaultUniform = true;
	}

	public void SetUniform(Uniform uniform)
	{
		mUniform = uniform;
		mUseDefaultUniform = false;
	}

	public void RemoveUniform()
	{
		mUniform = null;
		mUseDefaultUniform = false;
	}
}
