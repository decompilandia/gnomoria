using Game.BehaviorTree;

namespace Game.Behaviors;

public class GoblinRaiderBehavior : Selector<Character>
{
	public GoblinRaiderBehavior()
	{
		AddNode(new SatisfyBreathing());
		AddNode(new SenseThreats());
		AddNode(new LeaveRegion());
		AddNode(new StealGoods());
		AddNode(new WanderNearTunnelEntrance());
		AddNode(new WanderInGeneral());
	}
}
