using Game.BehaviorTree;

namespace Game.Behaviors;

public class RetreatToWork : Selector<Character>
{
	public RetreatToWork()
	{
		AddNode(new RetreatAndHeal());
		AddNode(new RetreatAndEquip());
		AddNode(new RetreatToRefillAmmo());
	}
}
