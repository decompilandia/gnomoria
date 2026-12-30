using Game.BehaviorTree;

namespace Game.Behaviors;

public class GoblinTunnelerBehavior : Selector<Character>
{
	public GoblinTunnelerBehavior()
	{
		AddNode(new SatisfyBreathing());
		AddNode(new SenseThreats());
		AddNode(new LeaveRegion());
		AddNode(new LeaveRegionIfNoRaiders());
		AddNode(new DigTunnel());
		AddNode(new WanderNearTunnelEntrance());
		AddNode(new WanderInGeneral());
	}
}
