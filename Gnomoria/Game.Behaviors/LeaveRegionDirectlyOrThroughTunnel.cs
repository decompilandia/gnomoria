using Game.BehaviorTree;

namespace Game.Behaviors;

public class LeaveRegionDirectlyOrThroughTunnel : Selector<Character>
{
	public LeaveRegionDirectlyOrThroughTunnel()
	{
		AddNode(new LeaveRegionWithValuable());
		AddNode(new LeaveRegionThroughTunnelExit());
	}
}
