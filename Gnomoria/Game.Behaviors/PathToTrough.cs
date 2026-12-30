using Game.BehaviorTree;

namespace Game.Behaviors;

public class PathToTrough : Selector<Character>
{
	public PathToTrough()
	{
		AddNode(new Condition<Character>(PathingToTrough));
		AddNode(new Action<Character>(PathTo));
	}

	public TaskResult PathingToTrough(Character character, float dt)
	{
		if (character.Pathfinder.Pathing)
		{
			if (character.CurrentNeedGoal.Position == character.DesiredPosition)
			{
				return TaskResult.Running;
			}
			return TaskResult.Failure;
		}
		if (character.AtEndPosition() && character.CurrentNeedGoal.Position == character.DesiredPosition)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	public TaskResult PathTo(Character character, float dt)
	{
		if (character.PathTo(character.CurrentNeedGoal.Position, adjacent: false))
		{
			return TaskResult.Running;
		}
		return TaskResult.Failure;
	}
}
