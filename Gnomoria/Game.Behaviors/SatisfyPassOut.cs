using Game.BehaviorTree;

namespace Game.Behaviors;

public class SatisfyPassOut : Sequence<Character>
{
	public SatisfyPassOut()
	{
		AddNode(new Condition<Character>(ShouldPassOut));
		AddNode(new Action<Character>(PassOut));
	}

	private TaskResult ShouldPassOut(Character character, float dt)
	{
		if (character.Body.ShouldPassOut && !character.Body.IsStarving && !character.Body.IsDyingOfThirst && !GnomanEmpire.Instance.Fortress.LockDown)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult PassOut(Character character, float dt)
	{
		character.PassedOut();
		return TaskResult.Success;
	}
}
