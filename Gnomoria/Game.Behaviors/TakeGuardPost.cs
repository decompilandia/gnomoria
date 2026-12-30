using Game.BehaviorTree;

namespace Game.Behaviors;

public class TakeGuardPost : Selector<Character>
{
	public TakeGuardPost()
	{
		AddNode(new Condition<Character>(HaveGuardPost));
		AddNode(new Action<Character>(FindGuardPost));
	}

	private TaskResult HaveGuardPost(Character character, float dt)
	{
		if (character.Job is DefendOrder)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult FindGuardPost(Character character, float dt)
	{
		if (character.FindGuardPost())
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
