using Game.BehaviorTree;

namespace Game.Behaviors;

public class WanderInGeneral : Sequence<Character>
{
	public WanderInGeneral()
	{
		AddNode(new Condition<Character>(NotClaimed));
		AddNode(new GeneralWander());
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
