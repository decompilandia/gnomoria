using Game.BehaviorTree;

namespace Game.Behaviors;

public class StealGoods : Selector<Character>
{
	public StealGoods()
	{
		AddNode(new FindAccessibleGoods());
		AddNode(new TravelThroughTunnel());
	}
}
