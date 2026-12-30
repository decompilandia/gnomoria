using System.Collections.Generic;
using System.IO;
using System.Linq;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class FarmManager
{
	private List<Farm> mFarms;

	public List<Farm> Farms => mFarms;

	public FarmManager()
	{
		mFarms = new List<Farm>();
	}

	public FarmManager(BinaryReader reader)
	{
		int num = reader.ReadInt32();
		mFarms = new List<Farm>(num);
		for (int i = 0; i < num; i++)
		{
			mFarms.Add(new Farm(reader));
		}
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mFarms.Count);
		foreach (Farm mFarm in mFarms)
		{
			mFarm.Serialize(writer);
		}
	}

	public void CreateFarm(Rectangle area, int level)
	{
		if (!TryToMerge(area, level))
		{
			Farm farm = new Farm(level);
			farm.DivideIntoAllowedAreas(area);
			if (farm.Areas.Count > 0)
			{
				mFarms.Add(farm);
				farm.ShowUI();
			}
		}
	}

	public void CreateUndergroundFarm(Rectangle area, int level)
	{
		if (!TryToMerge(area, level, underground: true))
		{
			Farm farm = new Farm(level, underground: true);
			farm.DivideIntoAllowedAreas(area);
			if (farm.Areas.Count > 0)
			{
				mFarms.Add(farm);
				farm.ShowUI();
			}
		}
	}

	public List<Farm> ConnectedFarms(Rectangle area, int level)
	{
		List<Farm> list = new List<Farm>();
		Map map = GnomanEmpire.Instance.Map;
		for (int i = area.Top; i <= area.Bottom; i++)
		{
			for (int j = area.Left; j <= area.Right; j++)
			{
				Vector3 pos = new Vector3(j, i, level);
				MapCell cell = map.GetCell(pos);
				if (cell != null && cell.Designation is Farm)
				{
					Farm item = cell.Designation as Farm;
					if (!list.Contains(item))
					{
						list.Add(item);
					}
				}
			}
		}
		return list;
	}

	private bool TryToMerge(Rectangle area, int level, bool underground = false)
	{
		List<Farm> list = ConnectedFarms(area, level);
		if (list.Count == 1 && list[0].Underground == underground)
		{
			list[0].DivideIntoAllowedAreas(area);
			return true;
		}
		return false;
	}

	public void RemoveFarm(Farm farm)
	{
		if (mFarms.Remove(farm))
		{
			farm.Remove();
		}
	}

	public Job FindJob(Character character)
	{
		if (!character.Mind.AllowedToPerformJobType(JobType.TillSoil) && !character.Mind.AllowedToPerformJobType(JobType.PlantSeed) && !character.Mind.AllowedToPerformJobType(JobType.Forage))
		{
			return null;
		}
		IOrderedEnumerable<Farm> orderedEnumerable = from farm in mFarms
			orderby farm.Priority, Map.DistanceSquaredWithBias(farm.CenterPosition(), character.Position)
			select farm;
		foreach (Farm item in orderedEnumerable)
		{
			Job job;
			if (!item.Underground)
			{
				job = TillSoilJob(item, character);
				if (job != null)
				{
					return job;
				}
			}
			job = PlantSeedJob(item, character);
			if (job != null)
			{
				return job;
			}
			job = HarvestJob(item, character);
			if (job != null)
			{
				return job;
			}
		}
		return null;
	}

	public TillSoilJob TillSoilJob(Farm farm, Character character)
	{
		Vector3 vector = farm.UntilledSpot();
		JobSetting jobSetting = GnomanEmpire.Instance.GameDefs.JobSettings.GetJobSetting(JobType.TillSoil);
		if (vector != -Vector3.One && character.Mind.AllowedToPerformJobType(JobType.TillSoil) && jobSetting.RequiredSkillLevel <= character.SkillLevel(jobSetting.SkillID))
		{
			TillSoilJob tillSoilJob = new TillSoilJob(vector);
			if (tillSoilJob.PathTo(character))
			{
				return tillSoilJob;
			}
			tillSoilJob.Clear();
		}
		return null;
	}

	private PlantSeedJob PlantSeedJob(Farm farm, Character character)
	{
		Vector3 vector = farm.UnplantedSpot();
		JobSetting jobSetting = GnomanEmpire.Instance.GameDefs.JobSettings.GetJobSetting(JobType.PlantSeed);
		if (vector != -Vector3.One && farm.SeedMaterialID != "MATERIALID_NONE" && character.Mind.AllowedToPerformJobType(JobType.PlantSeed) && jobSetting.RequiredSkillLevel <= character.SkillLevel(jobSetting.SkillID))
		{
			StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
			PlantDef plantDef = GnomanEmpire.Instance.GameDefs.PlantDefFromMaterial(farm.SeedMaterialID);
			Item item = stockManager.FindClosestItem(character.Position, plantDef.SeedItemID, farm.SeedMaterialID);
			if (item != null)
			{
				PlantSeedJob plantSeedJob = new PlantSeedJob(vector);
				if (plantSeedJob.PathTo(character))
				{
					plantSeedJob.RequiredComponents.Add(new JobComponent(item.ItemID, item.MaterialID));
					return plantSeedJob;
				}
				plantSeedJob.Clear();
			}
		}
		return null;
	}

	private ForageJob HarvestJob(Farm farm, Character character)
	{
		Vector3 vector = farm.HarvestSpot();
		JobSetting jobSetting = GnomanEmpire.Instance.GameDefs.JobSettings.GetJobSetting(JobType.Forage);
		if (vector != -Vector3.One && character.Mind.AllowedToPerformJobType(JobType.Forage) && jobSetting.RequiredSkillLevel <= character.SkillLevel(jobSetting.SkillID))
		{
			ForageJob forageJob = new ForageJob(vector);
			if (forageJob.PathTo(character))
			{
				return forageJob;
			}
			forageJob.Clear();
		}
		return null;
	}
}
