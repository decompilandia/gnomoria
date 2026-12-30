using Game.BehaviorTree;

namespace Game.Behaviors;

public class AttackEnemy : Sequence<Character>
{
	public AttackEnemy()
	{
		AddNode(new HandleTarget());
	}
}
