using Game.BehaviorTree;

namespace Game.Behaviors;

public class GatherNextComponent : Sequence<Character>
{
	public GatherNextComponent()
	{
		AddNode(new PickupNextComponent());
		AddNode(new DropOffComponent());
	}
}
