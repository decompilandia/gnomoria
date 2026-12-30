using Game.BehaviorTree;

namespace Game.Behaviors;

public class MantScoutBehavior : Selector<Character>
{
	public MantScoutBehavior()
	{
		AddNode(new SatisfyBreathing());
		AddNode(new SenseThreats());
		AddNode(new LeaveRegionAtNight());
		AddNode(new WanderInGeneral());
	}
}
