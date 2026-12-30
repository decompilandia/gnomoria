using Game.BehaviorTree;

namespace Game.Behaviors;

public class PickupNeedGoal : Sequence<Character>
{
	public PickupNeedGoal()
	{
		AddNode(new PathToNeedGoal());
		AddNode(new FreeHandsForItem());
		AddNode(new Action<Character>(PickupValuable));
	}

	private TaskResult PickupValuable(Character character, float dt)
	{
		if (character.CurrentNeedGoal is Item item && character.PickupItem(item))
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
