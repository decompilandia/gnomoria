using Game.BehaviorTree;

namespace Game.Behaviors;

public class SatisfyThirst : Sequence<Character>
{
	public SatisfyThirst()
	{
		AddNode(new Condition<Character>(Thirsty));
		AddNode(new GetDrinkOrDrinkSelf());
	}

	private TaskResult Thirsty(Character character, float dt)
	{
		if (character.Body.IsThirsty)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
