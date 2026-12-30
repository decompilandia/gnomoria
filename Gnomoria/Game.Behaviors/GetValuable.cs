using Game.BehaviorTree;

namespace Game.Behaviors;

public class GetValuable : Selector<Character>
{
	public GetValuable()
	{
		AddNode(new Condition<Character>(HaveValuable));
		AddNode(new PickupNeedGoal());
	}

	private TaskResult HaveValuable(Character character, float dt)
	{
		foreach (Item heldItem in character.Body.HeldItems)
		{
			if (GoblinFaction.IsItemValuable(heldItem.ItemID))
			{
				return TaskResult.Success;
			}
		}
		return TaskResult.Failure;
	}
}
