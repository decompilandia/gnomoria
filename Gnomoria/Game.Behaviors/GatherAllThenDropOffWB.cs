using Game.BehaviorTree;

namespace Game.Behaviors;

public class GatherAllThenDropOffWB : Selector<Character>
{
	public GatherAllThenDropOffWB()
	{
		AddNode(new GetNextComponentWB());
		AddNode(new DropOffComponentsWB());
	}
}
