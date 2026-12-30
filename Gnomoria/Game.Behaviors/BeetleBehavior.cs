using Game.BehaviorTree;

namespace Game.Behaviors;

public class BeetleBehavior : Selector<Character>
{
	public BeetleBehavior()
	{
		AddNode(new SatisfyBreathing());
		AddNode(new SenseThreats());
		AddNode(new LayEgg());
		AddNode(new WanderNearNest());
	}
}
