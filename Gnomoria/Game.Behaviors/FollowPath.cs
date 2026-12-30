using Game.BehaviorTree;

namespace Game.Behaviors;

public class FollowPath : Selector<Character>
{
	public FollowPath()
	{
		AddNode(new Condition<Character>(Pathing));
		AddNode(new Condition<Character>(AtEndPos));
	}

	private TaskResult Pathing(Character character, float dt)
	{
		if (character.Pathfinder.Pathing)
		{
			return TaskResult.Running;
		}
		return TaskResult.Failure;
	}

	private TaskResult AtEndPos(Character character, float dt)
	{
		if (character.AtEndPosition())
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
