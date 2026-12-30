using Game.BehaviorTree;

namespace Game.Behaviors;

public class PickupFood : Sequence<Character>
{
	public PickupFood()
	{
		AddNode(new PathToFood());
		AddNode(new FreeHandsForItem());
		AddNode(new Action<Character>(Pickup));
	}

	private TaskResult Pickup(Character character, float dt)
	{
		Item item = character.CurrentNeedGoal as Item;
		character.PickupItem(item);
		character.CurrentNeedGoal = null;
		return TaskResult.Success;
	}
}
