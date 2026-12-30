using Game.BehaviorTree;

namespace Game.Behaviors;

public class LeaveRegionWithValuable : Sequence<Character>
{
	public LeaveRegionWithValuable()
	{
		AddNode(new Condition<Character>(HaveValuable));
		AddNode(new TryToLeaveWithItem());
		AddNode(new PerformJob());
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
