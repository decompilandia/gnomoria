using Game.BehaviorTree;

namespace Game.Behaviors;

public class TakePatrolRoute : Selector<Character>
{
	public TakePatrolRoute()
	{
		AddNode(new Condition<Character>(HaveWaypoint));
		AddNode(new Action<Character>(GetNextWaypoint));
	}

	private TaskResult HaveWaypoint(Character character, float dt)
	{
		if (character.Job is DefendOrder)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult GetNextWaypoint(Character character, float dt)
	{
		if (character.FindPatrolWaypoint())
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
