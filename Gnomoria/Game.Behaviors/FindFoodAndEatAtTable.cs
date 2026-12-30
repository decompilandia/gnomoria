using Game.BehaviorTree;

namespace Game.Behaviors;

public class FindFoodAndEatAtTable : Sequence<Character>
{
	public FindFoodAndEatAtTable()
	{
		AddNode(new LookForFood());
		AddNode(new GetFood());
		AddNode(new LookForChairThenEatAtTable());
	}
}
