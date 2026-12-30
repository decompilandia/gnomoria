using Game.BehaviorTree;

namespace Game.Behaviors;

public class RetreatAndHeal : Sequence<Character>
{
	public RetreatAndHeal()
	{
		AddNode(new Condition<Character>(ShouldRetreatToHeal));
		AddNode(new SatisfyWounds());
	}

	private TaskResult ShouldRetreatToHeal(Character character, float dt)
	{
		if (!character.Body.IsBleeding)
		{
			return TaskResult.Failure;
		}
		SquadPosition squadPosition = character.SquadPosition();
		if (squadPosition == null || squadPosition.RetreatWhenBleeding)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
