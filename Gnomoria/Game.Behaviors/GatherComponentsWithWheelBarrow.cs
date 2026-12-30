using Game.BehaviorTree;

namespace Game.Behaviors;

public class GatherComponentsWithWheelBarrow : Sequence<Character>
{
	public GatherComponentsWithWheelBarrow()
	{
		AddNode(new Condition<Character>(NeedsWheelBarrow));
		AddNode(new GatherWheelbarrow());
		AddNode(new GatherAllThenDropOffWB());
	}

	private TaskResult NeedsWheelBarrow(Character character, float dt)
	{
		if (character.Job.Wheelbarrow != null)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
