using Game.BehaviorTree;

namespace Game.Behaviors;

public class LookForWeapon : Selector<Character>
{
	public LookForWeapon()
	{
		AddNode(new Condition<Character>(FoundWeapon));
		AddNode(new FindWeaponOrWait());
	}

	private TaskResult FoundWeapon(Character character, float dt)
	{
		if (character.CurrentNeedGoal != null && character.CurrentNeedGoal is Item item)
		{
			UniformSettings uniformSettings = GnomanEmpire.Instance.GameDefs.UniformSettings;
			if (uniformSettings.IsWeapon(item.ItemID))
			{
				return TaskResult.Success;
			}
		}
		return TaskResult.Failure;
	}
}
