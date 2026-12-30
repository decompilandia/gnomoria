using Game.BehaviorTree;

namespace Game.Behaviors;

public class WildAnimalBehavior : Selector<Character>
{
	public WildAnimalBehavior()
	{
		AddNode(new SatisfyBreathing());
		AddNode(new SenseThreats());
		AddNode(new LeaveRegion());
		AddNode(new WanderInGeneral());
	}
}
