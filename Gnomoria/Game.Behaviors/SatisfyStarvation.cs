using Game.BehaviorTree;

namespace Game.Behaviors;

public class SatisfyStarvation : Sequence<Character>
{
	public SatisfyStarvation()
	{
		AddNode(new Condition<Character>(Starving));
		AddNode(new StopStarvationOrEatAtTable());
	}

	private TaskResult Starving(Character character, float dt)
	{
		if (character.Body.IsStarving || character.Body.IsLookingForFood)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
