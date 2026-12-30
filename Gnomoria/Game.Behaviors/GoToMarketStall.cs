using Game.BehaviorTree;

namespace Game.Behaviors;

public class GoToMarketStall : Sequence<Character>
{
	public GoToMarketStall()
	{
		AddNode(new Condition<Character>(NotAtMarketStall));
		AddNode(new PathToMarketStall());
	}

	private TaskResult NotAtMarketStall(Character character, float dt)
	{
		Merchant merchant = character as Merchant;
		if (!merchant.IsAtMarketStall())
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
