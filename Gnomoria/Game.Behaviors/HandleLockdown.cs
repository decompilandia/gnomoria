using Game.BehaviorTree;

namespace Game.Behaviors;

public class HandleLockdown : Selector<Character>
{
	public HandleLockdown()
	{
		AddNode(new IdleAtGreatHall());
		AddNode(new WanderInGeneral());
	}
}
