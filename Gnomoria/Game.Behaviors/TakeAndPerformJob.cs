using Game.BehaviorTree;

namespace Game.Behaviors;

public class TakeAndPerformJob : Sequence<Character>
{
	public TakeAndPerformJob()
	{
		AddNode(new TakeJob());
		AddNode(new PerformJob());
		AddNode(new TakeJob());
	}
}
