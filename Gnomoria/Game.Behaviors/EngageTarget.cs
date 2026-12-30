using Game.BehaviorTree;

namespace Game.Behaviors;

public class EngageTarget : Sequence<Character>
{
	public EngageTarget()
	{
		AddNode(new Condition<Character>(HaveTarget));
		AddNode(new GetInPosition());
		AddNode(new Condition<Character>(AttackTarget));
	}

	private TaskResult HaveTarget(Character character, float dt)
	{
		if (character.CurrentTarget != null)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult AttackTarget(Character character, float dt)
	{
		if (!character.Pathfinder.Pathing)
		{
			character.AttackTarget(dt);
		}
		return TaskResult.Success;
	}
}
