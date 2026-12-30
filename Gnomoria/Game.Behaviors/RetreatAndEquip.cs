using Game.BehaviorTree;

namespace Game.Behaviors;

public class RetreatAndEquip : Sequence<Character>
{
	public RetreatAndEquip()
	{
		AddNode(new Condition<Character>(HaveTargetOrEquipping));
		AddNode(new ForceEquipItems());
	}

	private TaskResult HaveTargetOrEquipping(Character character, float dt)
	{
		SquadPosition squadPosition = character.SquadPosition();
		if (squadPosition == null || !squadPosition.RetreatToEquip)
		{
			return TaskResult.Failure;
		}
		if (character.CurrentTarget != null && !character.ShouldRunFromTarget())
		{
			return TaskResult.Success;
		}
		if (character.IsRetreatingToEquip())
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
