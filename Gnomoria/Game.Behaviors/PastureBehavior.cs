using Game.BehaviorTree;

namespace Game.Behaviors;

public class PastureBehavior : Selector<Character>
{
	public PastureBehavior()
	{
		AddNode(new Breed());
		AddNode(new EatFromTrough());
		AddNode(new EatUnTroughedFood());
		AddNode(new WanderInPasture());
	}
}
