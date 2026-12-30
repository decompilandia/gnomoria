using Game.BehaviorTree;

namespace Game.Behaviors;

public class SatisfyHunger : Sequence<Character>
{
	public SatisfyHunger()
	{
		AddNode(new Condition<Character>(Hungry));
		AddNode(new GetFedOrFeedSelfAtTable());
	}

	private TaskResult Hungry(Character character, float dt)
	{
		if (character.Body.IsHungry)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
