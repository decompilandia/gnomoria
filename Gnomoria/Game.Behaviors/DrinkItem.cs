using Game.BehaviorTree;

namespace Game.Behaviors;

public class DrinkItem : Sequence<Character>
{
	public DrinkItem()
	{
		AddNode(new PathToDrink());
		AddNode(new FreeHandsForItem());
		AddNode(new Action<Character>(Drink));
	}

	private TaskResult Drink(Character character, float dt)
	{
		if (character.CurrentNeedGoal is Item item)
		{
			character.PickupItem(item);
			character.DrinkItem(item);
			character.CurrentNeedGoal = null;
		}
		else
		{
			Well well = character.CurrentNeedGoal as Well;
			character.DrinkFromWell(well);
			character.CurrentNeedGoal = null;
		}
		return TaskResult.Success;
	}
}
