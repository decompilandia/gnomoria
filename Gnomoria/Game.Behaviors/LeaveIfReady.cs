using Game.BehaviorTree;

namespace Game.Behaviors;

public class LeaveIfReady : Sequence<Character>
{
	public LeaveIfReady()
	{
		AddNode(new Condition<Character>(ReadyToLeave));
		AddNode(new PathToExit());
	}

	private TaskResult ReadyToLeave(Character character, float dt)
	{
		Merchant merchant = character as Merchant;
		if (merchant.ReadyToLeave)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
