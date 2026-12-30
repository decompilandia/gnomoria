using Game.BehaviorTree;

namespace Game.Behaviors;

public class WanderInPasture : Sequence<Character>
{
	public WanderInPasture()
	{
		AddNode(new Condition<Character>(InPasture));
		AddNode(new Condition<Character>(NotClaimed));
		AddNode(new PastureWander());
	}

	private TaskResult InPasture(Character character, float dt)
	{
		if (character.Pasture != null)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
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
