using Game.BehaviorTree;

namespace Game.Behaviors;

public class PathToNextComponent : Selector<Character>
{
	public PathToNextComponent()
	{
		AddNode(new Condition<Character>(PathingToEndPos));
		AddNode(new Action<Character>(PathTo));
	}

	private TaskResult PathingToEndPos(Character character, float dt)
	{
		Item item = character.Job.NextComponent();
		if (character.Pathfinder.Pathing)
		{
			if (item != null && item.IsValid() && item.Position == character.DesiredPosition)
			{
				return TaskResult.Running;
			}
			return TaskResult.Failure;
		}
		if (item != null && !item.IsValid())
		{
			return TaskResult.Failure;
		}
		if (character.AtEndPosition() && item != null && item.Position == character.DesiredPosition)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult PathTo(Character character, float dt)
	{
		if (FindItem(character))
		{
			return TaskResult.Running;
		}
		return TaskResult.Failure;
	}

	private bool FindItem(Character character)
	{
		Item item = character.Job.NextComponent();
		if (item == null)
		{
			return false;
		}
		if (!item.IsValid() || !character.PathTo(item.Position, adjacent: false))
		{
			character.ComponentMissing();
			return true;
		}
		return true;
	}
}
