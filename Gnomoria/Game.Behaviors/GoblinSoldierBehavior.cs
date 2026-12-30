using Game.BehaviorTree;

namespace Game.Behaviors;

public class GoblinSoldierBehavior : Selector<Character>
{
	public GoblinSoldierBehavior()
	{
		AddNode(new SatisfyBreathing());
		AddNode(new SenseThreats());
		AddNode(new LeaveRegion());
		AddNode(new LeaveRegionIfNoRaiders());
		AddNode(new EscortRaiders());
		AddNode(new TravelThroughTunnelExit());
		AddNode(new WanderNearTunnelEntrance());
		AddNode(new WanderInGeneral());
	}
}
