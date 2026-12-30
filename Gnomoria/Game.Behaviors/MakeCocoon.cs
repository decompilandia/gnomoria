using System.Collections.Generic;
using Game.BehaviorTree;
using Microsoft.Xna.Framework;

namespace Game.Behaviors;

public class MakeCocoon : Selector<Character>
{
	public MakeCocoon()
	{
		AddNode(new Condition<Character>(HasJob));
		AddNode(new Action<Character>(CreateJob));
	}

	public TaskResult HasJob(Character character, float dt)
	{
		if (character.Job == null)
		{
			return TaskResult.Failure;
		}
		return TaskResult.Success;
	}

	public TaskResult CreateJob(Character character, float dt)
	{
		Beetle beetle = character as Beetle;
		List<Vector3> list = new List<Vector3>();
		list.Add(beetle.HatchPos);
		List<Vector3> list2 = new List<Vector3>();
		list2.Add(new Vector3(1f, 0f, 0f));
		list2.Add(new Vector3(-1f, 0f, 0f));
		list2.Add(new Vector3(0f, 1f, 0f));
		list2.Add(new Vector3(0f, -1f, 0f));
		while (list2.Count > 0)
		{
			int index = GnomanEmpire.Instance.Rand.Next(list2.Count);
			list.Add(beetle.HatchPos + list2[index]);
			list.Add(beetle.HatchPos + list2[index] + Vector3.UnitZ);
			list.Add(beetle.HatchPos + list2[index] - Vector3.UnitZ);
			list2.RemoveAt(index);
		}
		foreach (Vector3 item in list)
		{
			if (CanMakeCocoon(beetle, item))
			{
				MakeCocoonJob job = new MakeCocoonJob(item);
				beetle.TakeJob(job);
				if (beetle.Job == null)
				{
					return TaskResult.Failure;
				}
				return TaskResult.Success;
			}
		}
		return TaskResult.Failure;
	}

	private bool CanMakeCocoon(Beetle beetle, Vector3 pos)
	{
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(pos);
		if (GnomanEmpire.Instance.Map.IsWalkable(pos) && beetle.CanReach(pos, adjacent: false))
		{
			foreach (Character character in cell.Characters)
			{
				if (character is Cocoon)
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}
}
