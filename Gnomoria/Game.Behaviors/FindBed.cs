using Game.BehaviorTree;

namespace Game.Behaviors;

public class FindBed : Sequence<Character>
{
	public FindBed()
	{
		AddNode(new LookForBed());
		AddNode(new GoToBed());
	}
}
