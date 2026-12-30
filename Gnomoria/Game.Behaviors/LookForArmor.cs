using Game.BehaviorTree;

namespace Game.Behaviors;

public class LookForArmor : Selector<Character>
{
	public LookForArmor()
	{
		AddNode(new Condition<Character>(FoundArmor));
		AddNode(new FindArmorOrWait());
	}

	private TaskResult FoundArmor(Character character, float dt)
	{
		if (character.CurrentNeedGoal != null && character.CurrentNeedGoal is Item item && GnomanEmpire.Instance.GameDefs.UniformSettings.IsArmor(item.ItemID))
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
