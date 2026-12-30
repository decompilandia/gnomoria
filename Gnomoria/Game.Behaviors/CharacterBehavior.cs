using Game.BehaviorTree;

namespace Game.Behaviors;

public class CharacterBehavior : Selector<Character>
{
	public CharacterBehavior()
	{
		AddNode(new SatisfyBreathing());
		AddNode(new SenseThreats());
		AddNode(new LeaveRegion());
		AddNode(new WanderInGeneral());
	}
}
