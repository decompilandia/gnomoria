using Game.BehaviorTree;

namespace Game.Behaviors;

public class RunFromTarget : Sequence<Character>
{
	public RunFromTarget()
	{
		AddNode(new Condition<Character>(ShouldRunFromTarget));
		AddNode(new Action<Character>(RunAway));
	}

	private TaskResult ShouldRunFromTarget(Character character, float dt)
	{
		if (character.ShouldRunFromTarget() && !character.ShouldStopRunning())
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult RunAway(Character character, float dt)
	{
		if (character.RunAwayFromTarget())
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
