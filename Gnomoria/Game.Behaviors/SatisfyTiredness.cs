using Game.BehaviorTree;

namespace Game.Behaviors;

public class SatisfyTiredness : Sequence<Character>
{
	public SatisfyTiredness()
	{
		AddNode(new Condition<Character>(Tired));
		AddNode(new FindSomePlaceToSleep());
	}

	private TaskResult Tired(Character character, float dt)
	{
		if (character.Body.IsTired && !character.Body.IsStarving && !character.Body.IsDyingOfThirst)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
