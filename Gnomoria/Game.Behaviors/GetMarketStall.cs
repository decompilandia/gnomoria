using Game.BehaviorTree;

namespace Game.Behaviors;

public class GetMarketStall : Selector<Character>
{
	public GetMarketStall()
	{
		AddNode(new Condition<Character>(HasMarketStall));
		AddNode(new Action<Character>(FindMarketStall));
	}

	private TaskResult HasMarketStall(Character character, float dt)
	{
		Merchant merchant = character as Merchant;
		if (merchant.MarketStall != null)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult FindMarketStall(Character character, float dt)
	{
		Merchant merchant = character as Merchant;
		if (merchant.FindNewMarketStall())
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
