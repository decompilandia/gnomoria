using Game.BehaviorTree;

namespace Game.Behaviors;

public class StealValuable : Sequence<Character>
{
	public StealValuable()
	{
		AddNode(new GetValuable());
		AddNode(new LeaveRegionDirectlyOrThroughTunnel());
	}
}
