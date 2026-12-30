using Game.BehaviorTree;

namespace Game.Behaviors;

public class FollowPatrolRoute : Sequence<Character>
{
	public FollowPatrolRoute()
	{
		AddNode(new Condition<Character>(HavePatrolRoute));
		AddNode(new TakePatrolRoute());
		AddNode(new PerformJob());
	}

	private TaskResult HavePatrolRoute(Character character, float dt)
	{
		if (!(character.Squad.Station is PatrolRoute))
		{
			return TaskResult.Failure;
		}
		return TaskResult.Success;
	}
}
