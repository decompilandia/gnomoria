using Game.BehaviorTree;
using Microsoft.Xna.Framework;

namespace Game.Behaviors;

public class TryToLeaveWithItem : Selector<Character>
{
	public TryToLeaveWithItem()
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
		Vector3 vector = -Vector3.One;
		Faction faction = GnomanEmpire.Instance.World.AIDirector.Faction(character.FactionID);
		vector = faction.EnvoyExitPos(character);
		if (vector == -Vector3.One || !GnomanEmpire.Instance.Map.IsWalkable(vector) || !character.CanReach(vector, adjacent: false))
		{
			vector = GnomanEmpire.Instance.World.AIDirector.Faction(character.FactionID).FindRegionEntryPosition();
			if (vector == -Vector3.One)
			{
				return TaskResult.Failure;
			}
		}
		if (GnomanEmpire.Instance.Map.IsWalkable(vector) && character.CanReach(vector, adjacent: false))
		{
			StealItemJob job = new StealItemJob(vector);
			character.TakeJob(job);
			if (character.Job == null)
			{
				return TaskResult.Failure;
			}
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
