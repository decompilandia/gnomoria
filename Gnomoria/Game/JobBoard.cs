using System;
using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class JobBoard
{
	private List<Job> mOpenJobList;

	private List<Job> mInProgressJobList;

	private List<Job> mUnlistedJobList;

	private List<OrderedJobGroup> mDigJobGroups;

	private List<OrderedJobGroup> mBuildJobGroups;

	public List<Job> Jobs => mOpenJobList;

	public List<Job> InProgressJobs => mInProgressJobList;

	public JobBoard()
	{
		mOpenJobList = new List<Job>();
		mInProgressJobList = new List<Job>();
		mUnlistedJobList = new List<Job>();
		mDigJobGroups = new List<OrderedJobGroup>();
		mBuildJobGroups = new List<OrderedJobGroup>();
	}

	public JobBoard(BinaryReader reader)
	{
		int num = reader.ReadInt32();
		mOpenJobList = new List<Job>(num);
		for (int i = 0; i < num; i++)
		{
			Job job = CreateJob(reader);
			if (job != null)
			{
				mOpenJobList.Add(job);
			}
		}
		num = reader.ReadInt32();
		mInProgressJobList = new List<Job>(num);
		for (int i = 0; i < num; i++)
		{
			Job job = CreateJob(reader);
			if (job != null)
			{
				mInProgressJobList.Add(job);
			}
		}
		num = reader.ReadInt32();
		mUnlistedJobList = new List<Job>();
		for (int i = 0; i < num; i++)
		{
			Job job = CreateJob(reader);
			if (job != null && job.Claimed)
			{
				job.ClaimedBy.UnlistedJobSerializationComplete(job);
			}
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 44)
		{
			mDigJobGroups = new List<OrderedJobGroup>();
			mBuildJobGroups = new List<OrderedJobGroup>();
			return;
		}
		num = reader.ReadInt32();
		mDigJobGroups = new List<OrderedJobGroup>(num);
		for (int i = 0; i < num; i++)
		{
			mDigJobGroups.Add(new OrderedJobGroup(reader));
		}
		num = reader.ReadInt32();
		mBuildJobGroups = new List<OrderedJobGroup>(num);
		for (int i = 0; i < num; i++)
		{
			mBuildJobGroups.Add(new OrderedJobGroup(reader));
		}
	}

	public void OnSerializationComplete()
	{
		int num = 0;
		while (num < mOpenJobList.Count)
		{
			if (mOpenJobList[num] is ResetTrapJob)
			{
				if (mOpenJobList[num].Data is TrapJobData { Trap: not null })
				{
					num++;
				}
				else
				{
					RemoveJob(mOpenJobList[num]);
				}
			}
			else if (mOpenJobList[num] is RefuelAutomatonJob)
			{
				if (!(mOpenJobList[num] as RefuelAutomatonJob).ValidAutomaton())
				{
					RemoveJob(mOpenJobList[num]);
				}
				else
				{
					num++;
				}
			}
			else
			{
				num++;
			}
		}
		num = 0;
		while (num < mInProgressJobList.Count)
		{
			if (mInProgressJobList[num] is ButcherJob || mInProgressJobList[num] is ButcherLiveAnimalJob)
			{
				mInProgressJobList.RemoveAt(num);
			}
			else if (mInProgressJobList[num] is ResetTrapJob)
			{
				if (mInProgressJobList[num].Data is TrapJobData { Trap: not null })
				{
					num++;
				}
				else
				{
					RemoveJob(mInProgressJobList[num]);
				}
			}
			else if (mInProgressJobList[num] is RefuelAutomatonJob)
			{
				if (!(mInProgressJobList[num] as RefuelAutomatonJob).ValidAutomaton())
				{
					RemoveJob(mInProgressJobList[num]);
				}
				else
				{
					num++;
				}
			}
			else
			{
				num++;
			}
		}
	}

	public static Job CreateJob(BinaryReader reader)
	{
		return (JobType)reader.ReadInt32() switch
		{
			JobType.Mine => new MineJob(reader), 
			JobType.MineStairsUp => new MineStairsUp(reader), 
			JobType.MineRampUp => new MineRampUp(reader), 
			JobType.DigHole => new DigFloorJob(reader), 
			JobType.DigRampDown => new DigRampDownJob(reader), 
			JobType.DigStairsDown => new DigStairsDown(reader), 
			JobType.RemoveFloor => new RemoveFloorJob(reader), 
			JobType.RemoveRamp => new FlattenJob(reader), 
			JobType.BuildWall => new BuildWallJob(reader), 
			JobType.BuildFloor => new BuildFloorJob(reader), 
			JobType.BuildStairsUp => new BuildStairsUpJob(reader), 
			JobType.BuildStairsDown => new BuildStairsDownJob(reader), 
			JobType.BuildRampUp => new BuildRampUpJob(reader), 
			JobType.BuildRampDown => new BuildRampDownJob(reader), 
			JobType.BuildDoor => new BuildDoorJob(reader), 
			JobType.BuildWell => new BuildWellJob(reader), 
			JobType.BuildConstruction => new BuildConstructionJob(reader), 
			JobType.Deconstruct => new DeconstructJob(reader), 
			JobType.StockItem => new StockItemJob(reader), 
			JobType.BuildWorkshop => new BuildWorkshopJob(reader), 
			JobType.BuildMechanism => new BuildMechanismJob(reader), 
			JobType.CraftItem => new CraftItemJob(reader), 
			JobType.Butcher => new ButcherJob(reader), 
			JobType.ButcherLiveAnimal => new ButcherLiveAnimalJob(reader), 
			JobType.Tinker => new TinkerJob(reader), 
			JobType.TurnCrank => new TurnCrankJob(reader), 
			JobType.ToggleEngine => new ToggleEngineJob(reader), 
			JobType.Refuel => new RefuelJob(reader), 
			JobType.FlipLever => new FlipLeverJob(reader), 
			JobType.ReversePressurePlate => new ReversePressurePlateJob(reader), 
			JobType.ResetTrap => new ResetTrapJob(reader), 
			JobType.FellTree => new FellTreeJob(reader), 
			JobType.CutClipping => new TakeClippingJob(reader), 
			JobType.PlantTree => new PlantTreeJob(reader), 
			JobType.TillSoil => new TillSoilJob(reader), 
			JobType.PlantSeed => new PlantSeedJob(reader), 
			JobType.PastureAnimal => new PastureAnimalJob(reader), 
			JobType.FarmAnimal => new FarmAnimalJob(reader), 
			JobType.Forage => new ForageJob(reader), 
			JobType.DefendOrder => new DefendOrder(reader), 
			JobType.AttackOrder => new AttackOrder(reader), 
			JobType.ReplaceWall => new ReplaceWallJob(reader), 
			JobType.ReplaceFloor => new ReplaceFloorJob(reader), 
			JobType.TrainOrder => new TrainOrder(reader), 
			JobType.HealPatientJob => new HealPatientJob(reader), 
			JobType.FeedPatientJob => new FeedPatientJob(reader), 
			JobType.MakeCocoon => new MakeCocoonJob(reader), 
			JobType.LeaveRegion => new LeaveRegionJob(reader), 
			JobType.SmeltItem => new SmeltItemJob(reader), 
			JobType.FillHole => new FillHoleJob(reader), 
			JobType.BuildTrough => new BuildTroughJob(reader), 
			JobType.FillTrough => new FillTroughJob(reader), 
			JobType.StockMultiple => new StockMultiple(reader), 
			JobType.CleanFloor => new ClearTileJob(reader), 
			JobType.Prospect => new ProspectJob(reader), 
			JobType.SoundAlarm => new SoundAlarm(reader), 
			JobType.ForeignTrade => new ForeignTradeJob(reader), 
			JobType.BuildWallFloor => new BuildWallFloorJob(reader), 
			JobType.BuildFloorStairsUp => new BuildFloorStairsUpJob(reader), 
			JobType.BuildScaffolding => new BuildScaffoldingJob(reader), 
			JobType.StealItem => new StealItemJob(reader), 
			JobType.SendTribute => new SendTributeJob(reader), 
			JobType.SendInsult => new SendInsultJob(reader), 
			JobType.StockResourcePile => new StockResourcePileJob(reader), 
			JobType.InstallLimb => new InstallLimbJob(reader), 
			JobType.RemoveLimb => new RemoveLimbJob(reader), 
			JobType.RefuelAutomaton => new RefuelAutomatonJob(reader), 
			JobType.RepairAutomaton => new RepairAutomatonJob(reader), 
			JobType.DisassembleAutomaton => new DisassembleAutomatonJob(reader), 
			JobType.RebuildAutomaton => new RebuildAutomatonJob(reader), 
			_ => null, 
		};
	}

	public static void SerializeJob(BinaryWriter writer, Job job)
	{
		writer.Write((int)job.Type);
		job.Serialize(writer);
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mOpenJobList.Count);
		foreach (Job mOpenJob in mOpenJobList)
		{
			SerializeJob(writer, mOpenJob);
		}
		writer.Write(mInProgressJobList.Count);
		foreach (Job mInProgressJob in mInProgressJobList)
		{
			SerializeJob(writer, mInProgressJob);
		}
		writer.Write(mUnlistedJobList.Count);
		foreach (Job mUnlistedJob in mUnlistedJobList)
		{
			SerializeJob(writer, mUnlistedJob);
		}
		mUnlistedJobList.Clear();
		writer.Write(mDigJobGroups.Count);
		foreach (OrderedJobGroup mDigJobGroup in mDigJobGroups)
		{
			mDigJobGroup.Serialize(writer);
		}
		writer.Write(mBuildJobGroups.Count);
		foreach (OrderedJobGroup mBuildJobGroup in mBuildJobGroups)
		{
			mBuildJobGroup.Serialize(writer);
		}
	}

	public void SerializeUnlistedJob(Job job)
	{
		if (job is OrderedJob)
		{
			OrderedJob job2 = job as OrderedJob;
			foreach (OrderedJobGroup mDigJobGroup in mDigJobGroups)
			{
				if (mDigJobGroup.IsInProgress(job2))
				{
					return;
				}
			}
			{
				foreach (OrderedJobGroup mBuildJobGroup in mBuildJobGroups)
				{
					if (mBuildJobGroup.IsInProgress(job2))
					{
						break;
					}
				}
				return;
			}
		}
		mUnlistedJobList.Add(job);
	}

	public void AddGroupJobs(Rectangle rect, int z, JobType jobType, string constructionID = "CONSTRUCTIONID_NONE", CameraOrientation orientation = CameraOrientation.Count, List<JobComponent> components = null)
	{
		if (jobType == JobType.DigHole || jobType == JobType.RemoveFloor)
		{
			AddDigJob(rect, z, jobType);
		}
		else if (jobType == JobType.BuildWall || jobType == JobType.BuildWallFloor)
		{
			AddBuildJob(rect, z, jobType, constructionID, orientation, components);
		}
	}

	private void AddDigJob(Rectangle rect, int z, JobType jobType)
	{
		mDigJobGroups.Add(new OrderedJobGroup(rect, z, jobType));
	}

	private void AddBuildJob(Rectangle rect, int z, JobType jobType, string constructionID, CameraOrientation orientation, List<JobComponent> components)
	{
		mBuildJobGroups.Add(new OrderedJobGroup(rect, z, jobType, constructionID, orientation, components));
	}

	public List<Job> GetGroupedMiningJobs(Character character)
	{
		List<Job> list = new List<Job>();
		foreach (OrderedJobGroup mDigJobGroup in mDigJobGroups)
		{
			Job job = mDigJobGroup.GetJob(character);
			if (job != null)
			{
				list.Add(job);
			}
		}
		return list;
	}

	public void AppendGroupedMiningJobs(Character character, List<Job> list)
	{
		foreach (OrderedJobGroup mDigJobGroup in mDigJobGroups)
		{
			Job job = mDigJobGroup.GetJob(character);
			if (job != null)
			{
				list.Add(job);
			}
		}
	}

	public void AppendGroupedBuildJobs(Character character, List<Job> list)
	{
		foreach (OrderedJobGroup mBuildJobGroup in mBuildJobGroups)
		{
			Job job = mBuildJobGroup.GetJob(character);
			if (job != null)
			{
				list.Add(job);
			}
		}
	}

	public List<Job> GetGroupedBuildJobs(Character character)
	{
		List<Job> list = new List<Job>();
		AppendGroupedBuildJobs(character, list);
		return list;
	}

	public void AddJob(Job job)
	{
		mOpenJobList.Add(job);
	}

	public bool HasJobs()
	{
		return mOpenJobList.Count > 0;
	}

	public bool ClaimJob(Job job, Character character)
	{
		if (job == null)
		{
			return false;
		}
		if (mOpenJobList.Remove(job))
		{
			mInProgressJobList.Add(job);
			job.Claim(character);
			return true;
		}
		if (job is OrderedJob job2)
		{
			foreach (OrderedJobGroup mDigJobGroup in mDigJobGroups)
			{
				if (mDigJobGroup.ClaimJob(job2, character))
				{
					return true;
				}
			}
			foreach (OrderedJobGroup mBuildJobGroup in mBuildJobGroups)
			{
				if (mBuildJobGroup.ClaimJob(job2, character))
				{
					return true;
				}
			}
		}
		return false;
	}

	public int OpenIndex(Job job)
	{
		return mOpenJobList.IndexOf(job);
	}

	public int InProgressIndex(Job job)
	{
		return mInProgressJobList.IndexOf(job);
	}

	public void CancelJob(Job job)
	{
		if (mInProgressJobList.Remove(job))
		{
			AddJob(job);
		}
		else if (job is OrderedJob job2)
		{
			foreach (OrderedJobGroup mDigJobGroup in mDigJobGroups)
			{
				if (mDigJobGroup.CancelJob(job2))
				{
					break;
				}
			}
			foreach (OrderedJobGroup mBuildJobGroup in mBuildJobGroups)
			{
				if (mBuildJobGroup.CancelJob(job2))
				{
					break;
				}
			}
		}
		job.Cancel();
	}

	public void RemoveJob(Job job)
	{
		if (!mOpenJobList.Remove(job) && !mInProgressJobList.Remove(job) && job is OrderedJob job2)
		{
			foreach (OrderedJobGroup mDigJobGroup in mDigJobGroups)
			{
				if (mDigJobGroup.RemoveJob(job2))
				{
					break;
				}
			}
			foreach (OrderedJobGroup mBuildJobGroup in mBuildJobGroups)
			{
				if (mBuildJobGroup.RemoveJob(job2))
				{
					break;
				}
			}
		}
		job.Clear();
	}

	public void CompleteJob(Job job, Character character)
	{
		if (!mInProgressJobList.Remove(job) && job is OrderedJob job2)
		{
			foreach (OrderedJobGroup mDigJobGroup in mDigJobGroups)
			{
				if (mDigJobGroup.CompleteJob(job2))
				{
					break;
				}
			}
			foreach (OrderedJobGroup mBuildJobGroup in mBuildJobGroups)
			{
				if (mBuildJobGroup.CompleteJob(job2))
				{
					break;
				}
			}
		}
		job.Complete(character);
	}

	public void CompleteJob(int index, Character character)
	{
		Job jobSafe = GetJobSafe(index, mInProgressJobList);
		if (jobSafe != null)
		{
			mInProgressJobList.RemoveAt(index);
			jobSafe.Complete(character);
		}
	}

	private Job GetJobSafe(int index, List<Job> collection)
	{
		if (collection.Count > index)
		{
			return collection[index];
		}
		if (collection.Count > 0)
		{
			Console.WriteLine("Job index out of range. OpenJobList size ({0}) index ({1})", collection.Count, index);
		}
		return null;
	}
}
