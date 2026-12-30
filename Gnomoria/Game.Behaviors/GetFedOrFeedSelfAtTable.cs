using Game.BehaviorTree;

namespace Game.Behaviors;

public class GetFedOrFeedSelfAtTable : Selector<Character>
{
	public GetFedOrFeedSelfAtTable()
	{
		AddNode(new GetFed());
		AddNode(new FindFoodAndEatAtTable());
	}
}
