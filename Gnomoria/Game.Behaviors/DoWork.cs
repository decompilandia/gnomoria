using Game.BehaviorTree;

namespace Game.Behaviors;

public class DoWork : Selector<Character>
{
	public DoWork()
	{
		AddNode(new ObserveLockdown());
		AddNode(new EquipItems());
		AddNode(new TakeAndPerformJob());
	}
}
