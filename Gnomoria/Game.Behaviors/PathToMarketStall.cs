using Game.BehaviorTree;

namespace Game.Behaviors;

public class PathToMarketStall : Selector<Character>
{
	public PathToMarketStall()
	{
		AddNode(new Condition<Character>(PathingToMarketStall));
		AddNode(new Action<Character>(PathTo));
	}

	private TaskResult PathTo(Character character, float dt)
	{
		Merchant merchant = character as Merchant;
		if (merchant.PathToMarketStall())
		{
			return TaskResult.Running;
		}
		return TaskResult.Failure;
	}

	private TaskResult PathingToMarketStall(Character character, float dt)
	{
		Merchant merchant = character as Merchant;
		if (character.Pathfinder.Pathing)
		{
			if (merchant.IsHeadingToMarketStall())
			{
				return TaskResult.Running;
			}
			return TaskResult.Failure;
		}
		if (character.AtEndPosition() && merchant.IsHeadingToMarketStall())
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
