using Game.BehaviorTree;

namespace Game.Behaviors;

public class MantWorkerBehavior : Selector<Character>
{
	public MantWorkerBehavior()
	{
		AddNode(new SatisfyBreathing());
		AddNode(new SenseThreats());
		AddNode(new LeaveRegion());
		AddNode(new StealFood());
		AddNode(new WanderInGeneral());
	}
}
