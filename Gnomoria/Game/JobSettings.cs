using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class JobSettings
{
	private SpriteDesc[] mDefaultSprite;

	private string mDefaultSkillID;

	private string mHeightIndicatorSpriteID;

	private Color mHeightIndicatorColor;

	private Dictionary<JobType, JobSetting> mJobSettings;

	public SpriteDesc[] DefaultJobSprite => mDefaultSprite;

	public string DefaultJobSkillID => mDefaultSkillID;

	public string HeightIndicatorSpriteID => mHeightIndicatorSpriteID;

	public Color HeightIndicatorColor => mHeightIndicatorColor;

	public void ReadDefsVanilla(string path)
	{
		ReadDefs(GnomanEmpire.Instance.Content.Load<GameLibrary.JobSettings>(path));
	}

	public void ReadDefsMod(string path)
	{
		ReadDefs(GameLibrary.JobSettings.ParseXML(path));
	}

	public void AddDefsMod(string path)
	{
		if (File.Exists(path))
		{
			AddDefs(GameLibrary.JobSettings.ParseXML(path));
		}
	}

	private void ReadDefs(GameLibrary.JobSettings jobSettings)
	{
		mDefaultSprite = jobSettings.DefaultSprite;
		mDefaultSkillID = jobSettings.DefaultJobSkillID;
		mHeightIndicatorSpriteID = jobSettings.HeightIndicatorSpriteID;
		mHeightIndicatorColor = new Color((int)jobSettings.HeightIndicatorColor.X, (int)jobSettings.HeightIndicatorColor.Y, (int)jobSettings.HeightIndicatorColor.Z, (int)jobSettings.HeightIndicatorColor.W);
		mJobSettings = new Dictionary<JobType, JobSetting>();
		foreach (JobSetting job in jobSettings.Jobs)
		{
			if (job.Sprites == null)
			{
				job.Sprites = mDefaultSprite;
			}
			JobSetting jobSetting = new JobSetting();
			jobSetting.Copy(job);
			mJobSettings.Add(job.Type, jobSetting);
		}
	}

	private void AddDefs(GameLibrary.JobSettings settings)
	{
		foreach (JobSetting job in settings.Jobs)
		{
			if (mJobSettings.TryGetValue(job.Type, out var value))
			{
				value.ConstructionIDs.AddRange(job.ConstructionIDs);
			}
		}
	}

	public JobSetting GetJobSetting(JobType jobType)
	{
		if (mJobSettings.TryGetValue(jobType, out var value))
		{
			return value;
		}
		return null;
	}

	public string GetJobSkillID(JobType jobType)
	{
		if (mJobSettings.TryGetValue(jobType, out var value))
		{
			return value.SkillID;
		}
		return mDefaultSkillID;
	}
}
