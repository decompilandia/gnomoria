using Game.BehaviorTree;

namespace Game.Behaviors;

public class LeaveRegionIfNotClaimed : Sequence<Character>
{
	public LeaveRegionIfNotClaimed()
	{
		AddNode(new Condition<Character>(NotClaimed));
		AddNode(new LeaveRegion());
	}

	private TaskResult NotClaimed(Character character, float dt)
	{
		if (!character.Claimed)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
