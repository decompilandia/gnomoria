using Game.BehaviorTree;

namespace Game.Behaviors;

public class PathToFood : Selector<Character>
{
	public PathToFood()
	{
		AddNode(new Condition<Character>(PathingToFood));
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

	private TaskResult PathingToFood(Character character, float dt)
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
