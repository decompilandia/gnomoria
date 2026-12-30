using Game.BehaviorTree;

namespace Game.Behaviors;

public class SatisfyBreathing : Sequence<Character>
{
	public SatisfyBreathing()
	{
		AddNode(new Condition<Character>(IsSuffocating));
		AddNode(new Condition<Character>(DoesNotHaveJob));
		AddNode(new PathToDryLand());
	}

	private TaskResult IsSuffocating(Character character, float dt)
	{
		if (character.Body.IsSuffocating)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult DoesNotHaveJob(Character character, float dt)
	{
		if (character.Job == null)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
