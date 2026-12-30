namespace Game.BehaviorTree;

public abstract class Node<T> where T : Character
{
	public abstract TaskResult Execute(T character, float dt);
}
