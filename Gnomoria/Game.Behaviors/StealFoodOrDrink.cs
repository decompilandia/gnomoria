using Game.BehaviorTree;

namespace Game.Behaviors;

public class StealFoodOrDrink : Sequence<Character>
{
	public StealFoodOrDrink()
	{
		AddNode(new GetFoodOrDrink());
		AddNode(new LeaveRegionWithFoodOrDrink());
	}
}
