using Game.BehaviorTree;

namespace Game.Behaviors;

public class LivestockBehavior : Selector<Character>
{
	public LivestockBehavior()
	{
		AddNode(new SatisfyBreathing());
		AddNode(new SenseThreats());
		AddNode(new LeaveRegionIfNotClaimed());
		AddNode(new PastureBehavior());
		AddNode(new WanderInGeneral());
	}
}
