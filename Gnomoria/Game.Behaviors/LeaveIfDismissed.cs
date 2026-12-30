using Game.BehaviorTree;

namespace Game.Behaviors;

public class LeaveIfDismissed : Sequence<Character>
{
	public LeaveIfDismissed()
	{
		AddNode(new Condition<Character>(ReadyToLeave));
		AddNode(new PathToExitAndLeave());
	}

	private TaskResult ReadyToLeave(Character character, float dt)
	{
		Ambassador ambassador = character as Ambassador;
		if (ambassador.ReadyToLeave)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
