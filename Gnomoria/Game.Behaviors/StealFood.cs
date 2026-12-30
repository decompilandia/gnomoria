using Game.BehaviorTree;

namespace Game.Behaviors;

public class StealFood : Sequence<Character>
{
	public StealFood()
	{
		AddNode(new FindFoodOrDrink());
		AddNode(new StealFoodOrDrink());
	}
}
