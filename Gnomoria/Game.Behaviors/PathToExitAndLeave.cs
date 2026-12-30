using Game.BehaviorTree;

namespace Game.Behaviors;

public class PathToExitAndLeave : Selector<Character>
{
	public PathToExitAndLeave()
	{
		AddNode(new Condition<Character>(PathingToExit));
		AddNode(new Action<Character>(PathTo));
	}

	private TaskResult PathTo(Character character, float dt)
	{
		Ambassador ambassador = character as Ambassador;
		if (ambassador.PathToExit())
		{
			return TaskResult.Running;
		}
		return TaskResult.Failure;
	}

	private TaskResult PathingToExit(Character character, float dt)
	{
		Ambassador ambassador = character as Ambassador;
		if (ambassador.Pathfinder.Pathing)
		{
			if (ambassador.IsLeaving())
			{
				return TaskResult.Running;
			}
			return TaskResult.Failure;
		}
		if (ambassador.AtEndPosition() && ambassador.IsLeaving())
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
