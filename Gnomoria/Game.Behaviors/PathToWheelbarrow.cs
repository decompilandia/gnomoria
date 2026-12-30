using Game.BehaviorTree;

namespace Game.Behaviors;

public class PathToWheelbarrow : Selector<Character>
{
	public PathToWheelbarrow()
	{
		AddNode(new Condition<Character>(PathingToEndPos));
		AddNode(new Action<Character>(PathTo));
	}

	private TaskResult PathingToEndPos(Character character, float dt)
	{
		Item wheelbarrow = character.Job.Wheelbarrow;
		if (character.Pathfinder.Pathing)
		{
			if (wheelbarrow != null && wheelbarrow.IsValid() && wheelbarrow.Position == character.DesiredPosition)
			{
				return TaskResult.Running;
			}
			if (!wheelbarrow.IsValid())
			{
				character.ComponentMissing();
				return TaskResult.Running;
			}
			return TaskResult.Failure;
		}
		if (wheelbarrow != null && !wheelbarrow.IsValid())
		{
			return TaskResult.Failure;
		}
		if (character.AtEndPosition() && wheelbarrow != null && wheelbarrow.Position == character.DesiredPosition)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult PathTo(Character character, float dt)
	{
		if (character.PathTo(character.Job.Wheelbarrow.Position, adjacent: false))
		{
			return TaskResult.Running;
		}
		return TaskResult.Failure;
	}
}
