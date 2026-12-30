using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class GetFood : Selector<Character>
{
	public GetFood()
	{
		AddNode(new Condition<Character>(HaveFood));
		AddNode(new PickupFood());
	}

	private TaskResult HaveFood(Character character, float dt)
	{
		foreach (Item heldItem in character.Body.HeldItems)
		{
			if (character.EntityHasEffect(heldItem, ItemEffectType.Food))
			{
				if (character.Job != null)
				{
					character.CancelJob();
				}
				return TaskResult.Success;
			}
		}
		return TaskResult.Failure;
	}
}
