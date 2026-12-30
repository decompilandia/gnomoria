using Game.BehaviorTree;

namespace Game.Behaviors;

public class HandleTarget : Selector<Character>
{
	public HandleTarget()
	{
		AddNode(new RunFromTarget());
		AddNode(new EngageTarget());
	}
}
