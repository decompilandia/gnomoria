using Game.BehaviorTree;

namespace Game.Behaviors;

public class PerformMilitaryDuties : Sequence<Character>
{
	public PerformMilitaryDuties()
	{
		AddNode(new Condition<Character>(HaveSquad));
		AddNode(new Condition<Character>(NotSatisfyingNeed));
		AddNode(new PerformMilitaryDuty());
	}

	private TaskResult HaveSquad(Character character, float dt)
	{
		if (character.Squad == null)
		{
			return TaskResult.Failure;
		}
		return TaskResult.Success;
	}

	private TaskResult NotSatisfyingNeed(Character character, float dt)
	{
		if (character.CurrentNeedGoal == null)
		{
			return TaskResult.Success;
		}
		ItemSettings itemSettings = GnomanEmpire.Instance.GameDefs.ItemSettings;
		UniformSettings uniformSettings = GnomanEmpire.Instance.GameDefs.UniformSettings;
		if (character.CurrentNeedGoal is Item item)
		{
			if (uniformSettings.IsWeapon(item.ItemID))
			{
				return TaskResult.Success;
			}
			if (uniformSettings.IsArmor(item.ItemID))
			{
				return TaskResult.Success;
			}
			if (itemSettings.IsAmmoContainer(item.ItemID))
			{
				return TaskResult.Success;
			}
			if (itemSettings.ItemIDToAmmoID(item.ItemID) != "AMMOID_NONE")
			{
				return TaskResult.Success;
			}
		}
		return TaskResult.Failure;
	}
}
