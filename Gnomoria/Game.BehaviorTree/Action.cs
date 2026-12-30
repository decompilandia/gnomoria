namespace Game.BehaviorTree;

public class Action<T> : Node<T> where T : Character
{
	protected ActionDelegate<T> mAction;

	public Action(ActionDelegate<T> action)
	{
		mAction = action;
	}

	public override TaskResult Execute(T character, float dt)
	{
		return mAction(character, dt);
	}
}
