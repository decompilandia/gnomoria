using Game.BehaviorTree;

namespace Game.Behaviors;

public class PathToNeedGoal : Selector<Character>
{
	public PathToNeedGoal()
	{
		AddNode(new Condition<Character>(PathingToNeed));
		AddNode(new Action<Character>(PathTo));
	}

	private TaskResult PathTo(Character character, float dt)
	{
		if (character.PathTo(character.CurrentNeedGoal.Position, adjacent: false))
		{
			return TaskResult.Running;
		}
		return TaskResult.Failure;
	}

	private TaskResult PathingToNeed(Character character, float dt)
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
}
