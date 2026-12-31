using System.Collections.Generic;
using System.IO;
using System.Linq;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class OrderedJob : Job
{
	protected uint mPriority;

	public virtual uint Priority => mPriority;

	public OrderedJob(JobType type, Vector3 position, bool adjacent, float difficulty, JobData data = null, bool setInCell = true)
		: base(type, position, adjacent, difficulty, data, setInCell)
	{
		mPriority = 1u;
	}

	public OrderedJob(BinaryReader reader)
		: base(reader)
	{
		if (GnomanEmpire.Instance.LoadingSaveVersion < 44)
		{
			mPriority = 1u;
		}
		else
		{
			mPriority = reader.ReadUInt32();
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mPriority);
	}

	public override void Clear()
	{
		base.Clear();
		UpdateNeighbours();
	}

	private void SetPriority(uint priority, bool ignoreNeighbors)
	{
		mPriority = priority;
		if (!ignoreNeighbors)
		{
			UpdateNeighbours();
		}
	}

	public virtual void UpdatePriority()
	{
		UpdatePriority(ignoreNeighbors: false);
	}

	public virtual void UpdatePriority(bool ignoreNeighbors)
	{
		Vector3[] array = new Vector3[4]
		{
			new Vector3(-1f, 0f, 0f),
			new Vector3(1f, 0f, 0f),
			new Vector3(0f, -1f, 0f),
			new Vector3(0f, 1f, 0f)
		};
		Map map = GnomanEmpire.Instance.Map;
		uint num = uint.MaxValue;
		Vector3[] array2 = array;
		foreach (Vector3 vector in array2)
		{
			Vector3 pos = mPosition + vector;
			MapCell cell = map.GetCell(pos);
			if (cell == null || (!map.IsWalkable(pos) && !cell.HasRampTop()))
			{
				continue;
			}
			bool flag = true;
			if (cell.ProposedJob != null)
			{
				if (cell.ProposedJob.Type == base.Type)
				{
					flag = false;
				}
				else if (cell.ProposedJob.Type == JobType.BuildWallFloor)
				{
					BuildWallFloorJob buildWallFloorJob = cell.ProposedJob as BuildWallFloorJob;
					if (buildWallFloorJob.CurrentJobType == base.Type)
					{
						flag = false;
					}
				}
			}
			if (flag)
			{
				SetPriority(1u, ignoreNeighbors);
				return;
			}
			OrderedJob orderedJob = cell.ProposedJob as OrderedJob;
			if (orderedJob.Priority < num)
			{
				num = orderedJob.Priority;
			}
		}
		if (num < uint.MaxValue)
		{
			SetPriority(num + 1, ignoreNeighbors);
		}
	}

	protected void UpdateNeighbours()
	{
		Vector3[] array = new Vector3[4]
		{
			new Vector3(-1f, 0f, 0f),
			new Vector3(1f, 0f, 0f),
			new Vector3(0f, -1f, 0f),
			new Vector3(0f, 1f, 0f)
		};
		Map map = GnomanEmpire.Instance.Map;
		HashSet<Vector3> hashSet = new HashSet<Vector3>();
		HashSet<Vector3> hashSet2 = new HashSet<Vector3>();
		LinkedList<Vector3> linkedList = new LinkedList<Vector3>();
		Vector3[] array2 = array;
		foreach (Vector3 vector in array2)
		{
			linkedList.AddFirst(mPosition + vector);
			hashSet2.Add(mPosition + vector);
		}
		int QueueGuard = 0;
		while (linkedList.Count > 0)
		{
			if (++QueueGuard > 1000000)
			{
				FreezeWatchdog.BoundHit("OrderedJob.UpdateNeighbours", QueueGuard, "remaining=" + linkedList.Count);
				break;
			}
			Vector3 vector2 = linkedList.First();
			linkedList.RemoveFirst();
			hashSet2.Remove(vector2);
			hashSet.Add(vector2);
			MapCell cell = map.GetCell(vector2);
			if (cell == null || cell.ProposedJob == null || (cell.ProposedJob.Type != base.Type && (cell.ProposedJob.Type != JobType.BuildWallFloor || (cell.ProposedJob as BuildWallFloorJob).CurrentJobType != base.Type)))
			{
				continue;
			}
			OrderedJob orderedJob = cell.ProposedJob as OrderedJob;
			orderedJob.UpdatePriority(ignoreNeighbors: true);
			array2 = array;
			foreach (Vector3 vector in array2)
			{
				Vector3 vector3 = orderedJob.Position + vector;
				if (!hashSet2.Contains(vector3) && !hashSet.Contains(vector3))
				{
					linkedList.AddLast(vector3);
					hashSet2.Add(vector3);
				}
			}
		}
	}
}
