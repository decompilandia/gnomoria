using Game.BehaviorTree;

namespace Game.Behaviors;

public class EatUnTroughedFood : Sequence<Character>
{
	public EatUnTroughedFood()
	{
		AddNode(new Condition<Character>(IsHungry));
		AddNode(new Condition<Character>(NotClaimed));
		AddNode(new FindUntroughedFood());
		AddNode(new PathToFood());
		AddNode(new Action<Character>(EatFood));
	}

	private TaskResult IsHungry(Character character, float dt)
	{
		if (character.Body.IsHungry)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult NotClaimed(Character character, float dt)
	{
		if (!character.Claimed)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult EatFood(Character character, float dt)
	{
		if (character.CurrentNeedGoal.Position != character.Position)
		{
			character.CurrentNeedGoal = null;
			return TaskResult.Failure;
		}
		if (!(character.CurrentNeedGoal is Item item))
		{
			character.CurrentNeedGoal = null;
			return TaskResult.Failure;
		}
		if (item.Parent != null && item.Parent is StorageContainer storageContainer)
		{
			storageContainer.RemoveItem(item);
		}
		character.CurrentNeedGoal = null;
		item.Cell().RemoveObject(item);
		item.InStockpile = false;
		if (item.Cell().Designation is Stockpile stockpile)
		{
			stockpile.RemoveItem(item);
		}
		character.Body.EatFood(item);
		item.Destroy();
		return TaskResult.Success;
	}
}
