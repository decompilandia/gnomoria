using Game.BehaviorTree;

namespace Game.Behaviors;

public class FindAccessibleGoods : Sequence<Character>
{
	public FindAccessibleGoods()
	{
		AddNode(new FindValuable());
		AddNode(new StealValuable());
	}
}
