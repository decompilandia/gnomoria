using System.Collections.Generic;
using System.IO;
using System.Linq;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class GroveManager
{
	private List<Grove> mGroves;

	public List<Grove> Groves => mGroves;

	public GroveManager()
	{
		mGroves = new List<Grove>();
	}

	public GroveManager(BinaryReader reader)
	{
		int num = reader.ReadInt32();
		mGroves = new List<Grove>(num);
		for (int i = 0; i < num; i++)
		{
			mGroves.Add(new Grove(reader));
		}
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mGroves.Count);
		foreach (Grove mGrofe in mGroves)
		{
			mGrofe.Serialize(writer);
		}
	}

	public void CreateGrove(Rectangle area, int level)
	{
		if (!TryToMerge(area, level))
		{
			Grove grove = new Grove(level);
			grove.DivideIntoAllowedAreas(area);
			if (grove.Areas.Count > 0)
			{
				mGroves.Add(grove);
				grove.ShowUI();
			}
		}
	}

	public List<Grove> ConnectedGroves(Rectangle area, int level)
	{
		List<Grove> list = new List<Grove>();
		Map map = GnomanEmpire.Instance.Map;
		for (int i = area.Top; i <= area.Bottom; i++)
		{
			for (int j = area.Left; j <= area.Right; j++)
			{
				Vector3 pos = new Vector3(j, i, level);
				MapCell cell = map.GetCell(pos);
				if (cell != null && cell.Designation is Grove)
				{
					Grove item = cell.Designation as Grove;
					if (!list.Contains(item))
					{
						list.Add(item);
					}
				}
			}
		}
		return list;
	}

	private bool TryToMerge(Rectangle area, int level)
	{
		List<Grove> list = ConnectedGroves(area, level);
		if (list.Count == 1)
		{
			list[0].DivideIntoAllowedAreas(area);
			return true;
		}
		return false;
	}

	public void RemoveGrove(Grove grove)
	{
		if (mGroves.Remove(grove))
		{
			grove.Remove();
		}
	}

	public Job FindGroveJob(Character character)
	{
		if (!character.Mind.AllowedToPerformJobType(JobType.PlantTree) && !character.Mind.AllowedToPerformJobType(JobType.CutClipping) && !character.Mind.AllowedToPerformJobType(JobType.Forage) && !character.Mind.AllowedToPerformJobType(JobType.FellTree))
		{
			return null;
		}
		Job job = null;
		IOrderedEnumerable<Grove> orderedEnumerable = from grove in mGroves
			orderby grove.Priority, Map.DistanceSquaredWithBias(grove.CenterPosition(), character.Position)
			select grove;
		foreach (Grove item in orderedEnumerable)
		{
			JobSetting jobSetting = GnomanEmpire.Instance.GameDefs.JobSettings.GetJobSetting(JobType.PlantTree);
			if (character.Mind.AllowedToPerformJobType(JobType.PlantTree) && jobSetting.RequiredSkillLevel <= character.SkillLevel(jobSetting.SkillID))
			{
				job = PlantJob(item, character);
				if (job != null)
				{
					return job;
				}
			}
			jobSetting = GnomanEmpire.Instance.GameDefs.JobSettings.GetJobSetting(JobType.CutClipping);
			if (character.Mind.AllowedToPerformJobType(JobType.CutClipping) && jobSetting.RequiredSkillLevel <= character.SkillLevel(jobSetting.SkillID))
			{
				job = ClipJob(item, character);
				if (job != null)
				{
					return job;
				}
			}
			jobSetting = GnomanEmpire.Instance.GameDefs.JobSettings.GetJobSetting(JobType.Forage);
			if (character.Mind.AllowedToPerformJobType(JobType.Forage) && jobSetting.RequiredSkillLevel <= character.SkillLevel(jobSetting.SkillID))
			{
				job = HarvestJob(item, character);
				if (job != null)
				{
					return job;
				}
			}
			jobSetting = GnomanEmpire.Instance.GameDefs.JobSettings.GetJobSetting(JobType.FellTree);
			if (character.Mind.AllowedToPerformJobType(JobType.FellTree) && jobSetting.RequiredSkillLevel <= character.SkillLevel(jobSetting.SkillID))
			{
				job = FellJob(item, character);
				if (job != null)
				{
					return job;
				}
			}
		}
		return null;
	}

	private PlantTreeJob FindPlantJob(Character character)
	{
		IOrderedEnumerable<Grove> orderedEnumerable = from grove in mGroves
			orderby grove.Priority, Map.DistanceSquaredWithBias(grove.CenterPosition(), character.Position)
			select grove;
		foreach (Grove item in orderedEnumerable)
		{
			PlantTreeJob plantTreeJob = PlantJob(item, character);
			if (plantTreeJob != null)
			{
				return plantTreeJob;
			}
		}
		return null;
	}

	private TakeClippingJob FindClipJob(Character character)
	{
		IOrderedEnumerable<Grove> orderedEnumerable = from grove in mGroves
			orderby grove.Priority, Map.DistanceSquaredWithBias(grove.CenterPosition(), character.Position)
			select grove;
		foreach (Grove item in orderedEnumerable)
		{
			TakeClippingJob takeClippingJob = ClipJob(item, character);
			if (takeClippingJob != null)
			{
				return takeClippingJob;
			}
		}
		return null;
	}

	private ForageJob FindHarvestJob(Character character)
	{
		IOrderedEnumerable<Grove> orderedEnumerable = from grove in mGroves
			orderby grove.Priority, Map.DistanceSquaredWithBias(grove.CenterPosition(), character.Position)
			select grove;
		foreach (Grove item in orderedEnumerable)
		{
			ForageJob forageJob = HarvestJob(item, character);
			if (forageJob != null)
			{
				return forageJob;
			}
		}
		return null;
	}

	private FellTreeJob FindFellJob(Character character)
	{
		IOrderedEnumerable<Grove> orderedEnumerable = from grove in mGroves
			orderby grove.Priority, Map.DistanceSquaredWithBias(grove.CenterPosition(), character.Position)
			select grove;
		foreach (Grove item in orderedEnumerable)
		{
			FellTreeJob fellTreeJob = FellJob(item, character);
			if (fellTreeJob != null)
			{
				return fellTreeJob;
			}
		}
		return null;
	}

	private PlantTreeJob PlantJob(Grove grove, Character character)
	{
		Vector3 vector = grove.PlantSpot();
		if (vector != -Vector3.One && grove.ClippingMaterialID != "MATERIALID_NONE")
		{
			PlantDef plantDef = GnomanEmpire.Instance.GameDefs.PlantDefFromMaterial(grove.ClippingMaterialID);
			if (GnomanEmpire.Instance.Fortress.StockManager.IsItemAvailable(character.Position, plantDef.SeedItemID, grove.ClippingMaterialID))
			{
				PlantTreeJob plantTreeJob = new PlantTreeJob(vector);
				if (plantTreeJob.PathTo(character))
				{
					plantTreeJob.RequiredComponents.Add(new JobComponent(plantDef.SeedItemID, grove.ClippingMaterialID));
					return plantTreeJob;
				}
				plantTreeJob.Clear();
			}
		}
		return null;
	}

	private TakeClippingJob ClipJob(Grove grove, Character character)
	{
		Vector3 vector = grove.ClipSpot();
		if (vector != -Vector3.One)
		{
			TakeClippingJob takeClippingJob = new TakeClippingJob(vector);
			if (takeClippingJob.PathTo(character))
			{
				return takeClippingJob;
			}
			takeClippingJob.Clear();
		}
		return null;
	}

	private ForageJob HarvestJob(Grove grove, Character character)
	{
		Vector3 vector = grove.HarvestSpot();
		if (vector != -Vector3.One)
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

	private FellTreeJob FellJob(Grove grove, Character character)
	{
		Vector3 vector = grove.FellSpot();
		if (vector != -Vector3.One)
		{
			FellTreeJob fellTreeJob = new FellTreeJob(vector);
			if (fellTreeJob.ToolRequired() && !character.Body.HasItem(fellTreeJob.ToolID) && !GnomanEmpire.Instance.Fortress.StockManager.IsItemAvailable(character.Position, fellTreeJob.ToolID, "MATERIALID_NONE"))
			{
				fellTreeJob.Clear();
				return null;
			}
			if (fellTreeJob.PathTo(character))
			{
				return fellTreeJob;
			}
			fellTreeJob.Clear();
		}
		return null;
	}
}
