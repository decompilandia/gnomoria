using Game.BehaviorTree;

namespace Game.Behaviors;

public class LookForTarget : Selector<Character>
{
	public LookForTarget()
	{
		AddNode(new Condition<Character>(HaveTarget));
		AddNode(new Action<Character>(FindAttackTarget));
	}

	private TaskResult HaveTarget(Character character, float dt)
	{
		if (character.CurrentTarget != null)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult FindAttackTarget(Character character, float dt)
	{
		if (character.FindAttackTarget())
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
