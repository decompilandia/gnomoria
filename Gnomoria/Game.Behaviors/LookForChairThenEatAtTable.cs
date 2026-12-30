using Game.BehaviorTree;

namespace Game.Behaviors;

public class LookForChairThenEatAtTable : Sequence<Character>
{
	public LookForChairThenEatAtTable()
	{
		AddNode(new LookForChair());
		AddNode(new EatAtTable());
	}
}
