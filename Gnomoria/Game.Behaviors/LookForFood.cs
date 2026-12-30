using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class LookForFood : Selector<Character>
{
	public LookForFood()
	{
		AddNode(new Condition<Character>(HaveFood));
		AddNode(new Action<Character>(FindFood));
	}

	private TaskResult HaveFood(Character character, float dt)
	{
		foreach (Item heldItem in character.Body.HeldItems)
		{
			if (!character.EntityHasEffect(heldItem, ItemEffectType.Food))
			{
				continue;
			}
			if (character.Job != null)
			{
				Item item = null;
				if (character.Job.ClaimedComponents.Contains(heldItem))
				{
					item = heldItem;
				}
				character.CancelJob();
				if (item != null)
				{
					character.PickupItem(item);
				}
			}
			return TaskResult.Success;
		}
		if (character.CurrentNeedGoal == null || !character.EntityHasEffect(character.CurrentNeedGoal, ItemEffectType.Food))
		{
			return TaskResult.Failure;
		}
		if (character.Job != null)
		{
			character.CancelJob();
		}
		return TaskResult.Success;
	}

	private TaskResult FindFood(Character character, float dt)
	{
		if (character.FindEntity(ItemEffectType.Food))
		{
			character.Body.LookingForFood();
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
