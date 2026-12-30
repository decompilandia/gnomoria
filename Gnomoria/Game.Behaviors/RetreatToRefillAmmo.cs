using Game.BehaviorTree;

namespace Game.Behaviors;

public class RetreatToRefillAmmo : Sequence<Character>
{
	public RetreatToRefillAmmo()
	{
		AddNode(new Condition<Character>(HaveTargetOrRefilling));
		AddNode(new RefillAmmoIfEmpty());
	}

	private TaskResult HaveTargetOrRefilling(Character character, float dt)
	{
		SquadPosition squadPosition = character.SquadPosition();
		if (squadPosition == null || !squadPosition.RetreatToFillAmmo)
		{
			return TaskResult.Failure;
		}
		if (character.CurrentTarget != null && !character.ShouldRunFromTarget())
		{
			return TaskResult.Success;
		}
		if (character.IsRetreatingToRefillAmmo())
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
