using Game.BehaviorTree;

namespace Game.Behaviors;

public class TakeJob : Selector<Character>
{
	public TakeJob()
	{
		AddNode(new Condition<Character>(HaveJob));
		AddNode(new Action<Character>(FindJob));
	}

	private TaskResult HaveJob(Character character, float dt)
	{
		if (character.Job == null)
		{
			return TaskResult.Failure;
		}
		return TaskResult.Success;
	}

	private TaskResult FindJob(Character character, float dt)
	{
		if (character.FindJob())
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
