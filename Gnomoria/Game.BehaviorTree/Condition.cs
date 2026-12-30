namespace Game.BehaviorTree;

public class Condition<T> : Node<T> where T : Character
{
	protected ConditionDelegate<T> mCondition;

	public Condition(ConditionDelegate<T> action)
	{
		mCondition = action;
	}

	public override TaskResult Execute(T character, float dt)
	{
		return mCondition(character, dt);
	}
}
