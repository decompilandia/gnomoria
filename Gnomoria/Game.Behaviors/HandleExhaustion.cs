using Game.BehaviorTree;

namespace Game.Behaviors;

public class HandleExhaustion : Sequence<Character>
{
	public HandleExhaustion()
	{
		AddNode(new Condition<Character>(Exhausted));
		AddNode(new FindSomePlaceToSleep());
	}

	private TaskResult Exhausted(Character character, float dt)
	{
		if (character.Body.IsExhausted && !character.Body.IsStarving && !character.Body.IsDyingOfThirst && !GnomanEmpire.Instance.Fortress.LockDown)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
