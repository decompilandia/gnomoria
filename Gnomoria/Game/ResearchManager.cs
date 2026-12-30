using System.Collections.Generic;
using System.IO;
using GameLibrary;

namespace Game;

public class ResearchManager
{
	private string mResearchID;

	private int mResearchLevel;

	private float mResearchProgress;

	private int mTotal;

	private List<TinkerBench> mTinkerBenches;

	public int ResearchLevel => mResearchLevel;

	public List<TinkerBench> TinkerBenches
	{
		get
		{
			return mTinkerBenches;
		}
		set
		{
			mTinkerBenches = value;
		}
	}

	public ResearchManager(string researchID, int total)
	{
		mResearchID = researchID;
		mResearchLevel = 0;
		mResearchProgress = 0f;
		mTinkerBenches = new List<TinkerBench>();
		mTotal = total;
	}

	public ResearchManager(BinaryReader reader, string researchID)
	{
		mResearchID = researchID;
		mResearchLevel = reader.ReadInt32();
		mResearchProgress = reader.ReadSingle();
		mTinkerBenches = new List<TinkerBench>();
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mResearchLevel);
		writer.Write(mResearchProgress);
	}

	public bool Progress(float progress)
	{
		mResearchProgress += progress;
		ResearchDef researchDef = GnomanEmpire.Instance.GameDefs.ResearchDef(mResearchID);
		float num = researchDef.BaseDifficulty + (float)mResearchLevel * researchDef.PerLevelDifficulty;
		if (mResearchProgress > num)
		{
			mResearchLevel++;
			mResearchProgress -= num;
			return true;
		}
		return false;
	}

	public void SetTotal(int total)
	{
		mTotal = total;
	}

	public bool FinishedResearching()
	{
		return mResearchLevel >= mTotal;
	}

	public float ProgressToNextLevel()
	{
		if (FinishedResearching())
		{
			return 1f;
		}
		ResearchDef researchDef = GnomanEmpire.Instance.GameDefs.ResearchDef(mResearchID);
		float num = researchDef.BaseDifficulty + (float)mResearchLevel * researchDef.PerLevelDifficulty;
		return mResearchProgress / num;
	}

	public bool HasProgressed(int progressLevel)
	{
		return progressLevel <= mResearchLevel;
	}

	public void DebugSetResearchLevel(int level)
	{
		mResearchLevel = level;
	}
}
