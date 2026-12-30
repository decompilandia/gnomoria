using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class PathToDrink : Selector<Character>
{
	public PathToDrink()
	{
		AddNode(new Condition<Character>(PathingToDrink));
		AddNode(new Action<Character>(PathTo));
	}

	private TaskResult PathTo(Character character, float dt)
	{
		bool adjacent = false;
		if (character.CurrentNeedGoal is Construction construction)
		{
			adjacent = construction.Properties.HasFlag(ConstructionProperty.BlocksMovement);
		}
		if (character.PathTo(character.CurrentNeedGoal.Position, adjacent))
		{
			return TaskResult.Running;
		}
		return TaskResult.Failure;
	}

	private TaskResult PathingToDrink(Character character, float dt)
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
