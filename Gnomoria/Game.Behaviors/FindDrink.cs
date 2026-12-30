using Game.BehaviorTree;

namespace Game.Behaviors;

public class FindDrink : Sequence<Character>
{
	public FindDrink()
	{
		AddNode(new LookForDrink());
		AddNode(new DrinkItem());
	}
}
