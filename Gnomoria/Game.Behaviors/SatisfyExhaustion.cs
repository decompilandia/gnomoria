using Game.BehaviorTree;

namespace Game.Behaviors;

public class SatisfyExhaustion : Selector<Character>
{
	public SatisfyExhaustion()
	{
		AddNode(new SatisfyPassOut());
		AddNode(new HandleExhaustion());
	}
}
