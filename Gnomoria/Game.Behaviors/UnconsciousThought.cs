using Game.BehaviorTree;

namespace Game.Behaviors;

public class UnconsciousThought : Sequence<Character>
{
	public UnconsciousThought()
	{
		AddNode(new Condition<Character>(IsSleeping));
		AddNode(new Action<Character>(WakeUp));
	}

	private TaskResult IsSleeping(Character character, float dt)
	{
		if (character.Body.IsSleeping)
		{
			if (character.Job != null && character.Job.CancelWhenSleeping)
			{
				character.CancelJob();
			}
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult WakeUp(Character character, float dt)
	{
		if (character.Body.ShouldWakeUp())
		{
			character.Body.WakeUp();
		}
		return TaskResult.Success;
	}
}
