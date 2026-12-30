using Game.BehaviorTree;

namespace Game.Behaviors;

public class PathToChair : Selector<Character>
{
	public PathToChair()
	{
		AddNode(new Condition<Character>(PathingToChair));
		AddNode(new Action<Character>(PathTo));
	}

	private TaskResult PathTo(Character character, float dt)
	{
		if (character.CurrentNeedGoal == null)
		{
			return TaskResult.Failure;
		}
		if (character.PathTo(character.CurrentNeedGoal.Position, adjacent: false))
		{
			return TaskResult.Running;
		}
		return TaskResult.Failure;
	}

	private TaskResult PathingToChair(Character character, float dt)
	{
		if (character.CurrentNeedGoal == null)
		{
			return TaskResult.Failure;
		}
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
