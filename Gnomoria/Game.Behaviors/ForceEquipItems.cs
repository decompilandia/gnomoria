using Game.BehaviorTree;

namespace Game.Behaviors;

public class ForceEquipItems : Sequence<Character>
{
	public ForceEquipItems()
	{
		AddNode(new Condition<Character>(HasNoJob));
		AddNode(new Condition<Character>(HaveUniform));
		AddNode(new OutfitUniform());
	}

	private TaskResult HasNoJob(Character character, float dt)
	{
		if (character.Job == null || character.Job is DefendOrder || character.Job is AttackOrder || character.Job is TrainOrder)
		{
			return TaskResult.Success;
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
