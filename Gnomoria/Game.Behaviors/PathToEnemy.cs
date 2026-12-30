using Game.BehaviorTree;

namespace Game.Behaviors;

public class PathToEnemy : Selector<Character>
{
	public PathToEnemy()
	{
		AddNode(new Condition<Character>(WithinRange));
		AddNode(new Condition<Character>(PathingToEnemy));
		AddNode(new Action<Character>(PathTo));
	}

	private TaskResult WithinRange(Character character, float dt)
	{
		if (character.WithinTargetRange())
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult PathTo(Character character, float dt)
	{
		if (character.PathTo(character.CurrentTarget.Position, adjacent: true))
		{
			return TaskResult.Running;
		}
		return TaskResult.Failure;
	}

	private TaskResult PathingToEnemy(Character character, float dt)
	{
		if (character.Pathfinder.Pathing)
		{
			if (character.CurrentTarget.Position == character.DesiredPosition)
			{
				return TaskResult.Running;
			}
			return TaskResult.Failure;
		}
		if (character.AtEndPosition() && character.CurrentTarget.Position == character.DesiredPosition)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
