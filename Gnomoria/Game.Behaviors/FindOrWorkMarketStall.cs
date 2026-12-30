using Game.BehaviorTree;

namespace Game.Behaviors;

public class FindOrWorkMarketStall : Sequence<Character>
{
	public FindOrWorkMarketStall()
	{
		AddNode(new GetMarketStall());
		AddNode(new WorkMarketStall());
	}
}
