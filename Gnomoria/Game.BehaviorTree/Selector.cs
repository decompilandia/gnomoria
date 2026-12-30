namespace Game.BehaviorTree;

public class Selector<T> : CompositeNode<T> where T : Character
{
	public override TaskResult Execute(T character, float dt)
	{
		foreach (Node<T> mChild in mChildren)
		{
			TaskResult taskResult = mChild.Execute(character, dt);
			if (taskResult != TaskResult.Failure)
			{
				return taskResult;
			}
		}
		return TaskResult.Failure;
	}
}
