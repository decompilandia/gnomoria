using Game.BehaviorTree;

namespace Game.Behaviors;

public class GoToBed : Sequence<Character>
{
	public GoToBed()
	{
		AddNode(new PathToBed());
		AddNode(new Action<Character>(Sleep));
	}

	private TaskResult Sleep(Character character, float dt)
	{
		character.Sleep();
		return TaskResult.Success;
	}
}
