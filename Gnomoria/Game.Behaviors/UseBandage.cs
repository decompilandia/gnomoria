using Game.BehaviorTree;

namespace Game.Behaviors;

public class UseBandage : Sequence<Character>
{
	public UseBandage()
	{
		AddNode(new PathToBandage());
		AddNode(new FreeHandsForItem());
		AddNode(new Action<Character>(Heal));
	}

	private TaskResult Heal(Character character, float dt)
	{
		Item item = character.CurrentNeedGoal as Item;
		character.PickupItem(item);
		character.HealWound(item);
		character.CurrentNeedGoal = null;
		return TaskResult.Success;
	}
}
