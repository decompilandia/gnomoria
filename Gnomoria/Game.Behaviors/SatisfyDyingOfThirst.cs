using Game.BehaviorTree;

namespace Game.Behaviors;

public class SatisfyDyingOfThirst : Sequence<Character>
{
	public SatisfyDyingOfThirst()
	{
		AddNode(new Condition<Character>(DyingOfThirst));
		AddNode(new GetDrinkOrDrinkSelf());
	}

	private TaskResult DyingOfThirst(Character character, float dt)
	{
		if (character.Body.IsDyingOfThirst || character.Body.IsLookingForDrink)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
