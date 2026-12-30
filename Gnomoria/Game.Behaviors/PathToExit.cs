using Game.BehaviorTree;

namespace Game.Behaviors;

public class PathToExit : Selector<Character>
{
	public PathToExit()
	{
		AddNode(new Condition<Character>(PathingToExit));
		AddNode(new Action<Character>(PathTo));
	}

	private TaskResult PathTo(Character character, float dt)
	{
		Merchant merchant = character as Merchant;
		if (merchant.PathToExit())
		{
			return TaskResult.Running;
		}
		return TaskResult.Failure;
	}

	private TaskResult PathingToExit(Character character, float dt)
	{
		Merchant merchant = character as Merchant;
		if (character.Pathfinder.Pathing)
		{
			if (merchant.IsLeaving())
			{
				return TaskResult.Running;
			}
			return TaskResult.Failure;
		}
		if (character.AtEndPosition() && merchant.IsLeaving())
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
