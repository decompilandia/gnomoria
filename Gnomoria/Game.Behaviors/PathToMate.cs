using Game.BehaviorTree;

namespace Game.Behaviors;

public class PathToMate : Selector<Character>
{
	public PathToMate()
	{
		AddNode(new Condition<Character>(WithinMatingRange));
		AddNode(new Condition<Character>(PathingToMate));
		AddNode(new Action<Character>(PathTo));
	}

	public TaskResult WithinMatingRange(Character character, float dt)
	{
		if (character.Position == character.CurrentNeedGoal.Position)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	public TaskResult PathingToMate(Character character, float dt)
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
