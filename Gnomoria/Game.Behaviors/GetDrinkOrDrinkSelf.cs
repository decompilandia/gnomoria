using Game.BehaviorTree;

namespace Game.Behaviors;

public class GetDrinkOrDrinkSelf : Selector<Character>
{
	public GetDrinkOrDrinkSelf()
	{
		AddNode(new GetFed());
		AddNode(new FindDrink());
	}
}
