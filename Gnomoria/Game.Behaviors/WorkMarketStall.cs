using Game.BehaviorTree;

namespace Game.Behaviors;

public class WorkMarketStall : Selector<Character>
{
	public WorkMarketStall()
	{
		AddNode(new Condition<Character>(AtMarketStall));
		AddNode(new GoToMarketStall());
	}

	private TaskResult AtMarketStall(Character character, float dt)
	{
		Merchant merchant = character as Merchant;
		if (merchant.IsAtMarketStall())
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
