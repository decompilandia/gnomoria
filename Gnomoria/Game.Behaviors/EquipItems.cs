using Game.BehaviorTree;

namespace Game.Behaviors;

public class EquipItems : Sequence<Character>
{
	public EquipItems()
	{
		AddNode(new Condition<Character>(NotAutomaton));
		AddNode(new Condition<Character>(HasNoJob));
		AddNode(new Condition<Character>(HasNoNeed));
		AddNode(new Condition<Character>(HaveUniform));
		AddNode(new OutfitUniformAndRefillAmmo());
	}

	private TaskResult NotAutomaton(Character character, float dt)
	{
		if (character is Automaton)
		{
			return TaskResult.Failure;
		}
		return TaskResult.Success;
	}

	private TaskResult HasNoJob(Character character, float dt)
	{
		if (character.Job == null || character.Job is DefendOrder || character.Job is AttackOrder || character.Job is TrainOrder)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult HasNoNeed(Character character, float dt)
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

	private TaskResult HaveUniform(Character character, float dt)
	{
		SquadPosition squadPosition = character.SquadPosition();
		if (squadPosition == null)
		{
			if (character.Mind.Profession.Uniform != null)
			{
				return TaskResult.Success;
			}
			character.DropEverythingEquipped();
			return TaskResult.Failure;
		}
		if (squadPosition.Uniform == null)
		{
			return TaskResult.Failure;
		}
		return TaskResult.Success;
	}
}
