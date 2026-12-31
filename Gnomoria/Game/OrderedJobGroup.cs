using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class OrderedJobGroup
{
	private List<OrderedJob> mJobs;

	private List<OrderedJob> mInprogressJobs;

	private JobType mType;

	private struct JobSortEntry
	{
		public OrderedJob Job;

		public uint Priority;

		public float Distance;

		public int Sequence;
	}

	private JobSortEntry[] mSortBuffer = new JobSortEntry[16];

	public OrderedJobGroup(Rectangle rect, int z, JobType jobType, string constructionID = "CONSTRUCTIONID_NONE", CameraOrientation orientation = CameraOrientation.Count, List<JobComponent> components = null)
	{
		mJobs = new List<OrderedJob>();
		mInprogressJobs = new List<OrderedJob>();
		mType = jobType;
		for (int i = rect.Y; i <= rect.Bottom; i++)
		{
			for (int j = rect.X; j <= rect.Right; j++)
			{
				AddJob(new Vector3(j, i, z), constructionID, orientation, components);
			}
		}
		foreach (OrderedJob mJob in mJobs)
		{
			mJob.UpdatePriority();
		}
	}

	public OrderedJobGroup(BinaryReader reader)
	{
		int num = reader.ReadInt32();
		mJobs = new List<OrderedJob>(num);
		for (int i = 0; i < num; i++)
		{
			if (JobBoard.CreateJob(reader) is OrderedJob item)
			{
				mJobs.Add(item);
			}
		}
		num = reader.ReadInt32();
		mInprogressJobs = new List<OrderedJob>(num);
		for (int i = 0; i < num; i++)
		{
			if (JobBoard.CreateJob(reader) is OrderedJob orderedJob)
			{
				mInprogressJobs.Add(orderedJob);
				if (orderedJob.Claimed)
				{
					orderedJob.ClaimedBy.UnlistedJobSerializationComplete(orderedJob);
				}
			}
		}
		mType = (JobType)reader.ReadUInt32();
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mJobs.Count);
		foreach (OrderedJob mJob in mJobs)
		{
			JobBoard.SerializeJob(writer, mJob);
		}
		writer.Write(mInprogressJobs.Count);
		foreach (OrderedJob mInprogressJob in mInprogressJobs)
		{
			JobBoard.SerializeJob(writer, mInprogressJob);
		}
		writer.Write((uint)mType);
	}

	private void AddJob(Vector3 pos, string constructionID, CameraOrientation orientation, List<JobComponent> components)
	{
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(pos);
		if (cell == null)
		{
			return;
		}
		switch (mType)
		{
		case JobType.DigHole:
		{
			MapCell cell2 = map.GetCell((int)pos.Z + 1, (int)pos.Y, (int)pos.X);
			if (!cell.HasWall() && (cell.HasNaturalFloor() || cell.HasRampTop() || (!cell.HasFloor() && cell2 != null && cell2.HasNaturalWall())) && !cell.HasDesignation())
			{
				mJobs.Add(new DigFloorJob(pos));
			}
			break;
		}
		case JobType.RemoveFloor:
			if (!cell.HasWall() && cell.HasNaturalFloor() && !cell.HasDesignation())
			{
				mJobs.Add(new RemoveFloorJob(pos));
			}
			break;
		case JobType.BuildWall:
		{
			if (cell.HasWall() || !cell.HasFloor() || cell.HasRamp() || cell.HasDesignation() || !map.IsWalkable(pos) || components == null || components.Count <= 0)
			{
				break;
			}
			BuildWallJob buildWallJob = new BuildWallJob(pos, new BuildConstructionJobData(constructionID, orientation));
			foreach (JobComponent component in components)
			{
				buildWallJob.RequiredComponents.Add(component);
			}
			mJobs.Add(buildWallJob);
			break;
		}
		case JobType.BuildWallFloor:
			if (cell.IsAir() || (!cell.HasWall() && cell.HasFloor() && !cell.HasRamp() && !cell.HasDesignation() && map.IsWalkable(pos)))
			{
				BuildWallFloorJob buildWallFloorJob = new BuildWallFloorJob(pos, new BuildConstructionJobData(constructionID, orientation));
				buildWallFloorJob.AddComponents(components);
				mJobs.Add(buildWallFloorJob);
			}
			break;
		}
	}

	public Job GetJob(Character character)
	{
		uint num = 0u;
		foreach (OrderedJob mInprogressJob in mInprogressJobs)
		{
			if (mInprogressJob.Priority > num)
			{
				num = mInprogressJob.Priority;
			}
		}
		int count = mJobs.Count;
		if (count == 0)
		{
			return null;
		}
		if (mSortBuffer.Length < count)
		{
			int newSize = mSortBuffer.Length * 2;
			while (newSize < count)
			{
				newSize *= 2;
			}
			mSortBuffer = new JobSortEntry[newSize];
		}
		for (int i = 0; i < count; i++)
		{
			OrderedJob job = mJobs[i];
			mSortBuffer[i] = new JobSortEntry
			{
				Job = job,
				Priority = job.Priority,
				Distance = Map.DistanceSquaredWithBias(character.Position, job.Position),
				Sequence = i
			};
		}
		for (int j = count / 2 - 1; j >= 0; j--)
		{
			SiftDown(j, count);
		}
		while (count > 0)
		{
			OrderedJob item = mSortBuffer[0].Job;
			count--;
			if (count > 0)
			{
				mSortBuffer[0] = mSortBuffer[count];
				SiftDown(0, count);
			}
			if (item.Claimed || item.IsSuspended() || !character.Mind.AllowedToPerformJob(item) || item.Priority < num || (item.ToolRequired() && !character.Body.HasItem(item.ToolID) && !GnomanEmpire.Instance.Fortress.StockManager.IsItemAvailable(character.Position, item.ToolID, "MATERIALID_NONE")) || !item.CanReach(character) || !item.AllComponentsExist(character))
			{
				continue;
			}
			return item;
		}
		return null;
	}

	private static bool EntryLess(in JobSortEntry a, in JobSortEntry b)
	{
		if (a.Priority != b.Priority)
		{
			return a.Priority > b.Priority;
		}
		if (a.Distance < b.Distance)
		{
			return true;
		}
		if (a.Distance > b.Distance)
		{
			return false;
		}
		return a.Sequence < b.Sequence;
	}

	private void SiftDown(int index, int heapSize)
	{
		JobSortEntry item = mSortBuffer[index];
		while (true)
		{
			int left = index * 2 + 1;
			if (left >= heapSize)
			{
				break;
			}
			int right = left + 1;
			int best = left;
			if (right < heapSize && EntryLess(in mSortBuffer[right], in mSortBuffer[left]))
			{
				best = right;
			}
			if (!EntryLess(in mSortBuffer[best], in item))
			{
				break;
			}
			mSortBuffer[index] = mSortBuffer[best];
			index = best;
		}
		mSortBuffer[index] = item;
	}

	public bool ClaimJob(OrderedJob job, Character character)
	{
		if (mJobs.Remove(job))
		{
			mInprogressJobs.Add(job);
			job.Claim(character);
			return true;
		}
		return false;
	}

	public bool CompleteJob(OrderedJob job)
	{
		if (mInprogressJobs.Remove(job))
		{
			return true;
		}
		return false;
	}

	public bool CancelJob(OrderedJob job)
	{
		if (mInprogressJobs.Remove(job))
		{
			mJobs.Add(job);
			return true;
		}
		return false;
	}

	public bool RemoveJob(OrderedJob job)
	{
		if (mJobs.Remove(job))
		{
			return true;
		}
		if (mInprogressJobs.Remove(job))
		{
			return true;
		}
		return false;
	}

	public bool IsInProgress(OrderedJob job)
	{
		return mInprogressJobs.Contains(job);
	}
}
