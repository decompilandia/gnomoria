using Game.BehaviorTree;

namespace Game.Behaviors;

public class StopStarvationOrEatAtTable : Selector<Character>
{
	public StopStarvationOrEatAtTable()
	{
		AddNode(new LookingForFood());
		AddNode(new GetFedOrFeedSelf());
	}
}
