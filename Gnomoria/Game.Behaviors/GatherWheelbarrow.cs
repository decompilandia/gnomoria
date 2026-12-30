using Game.BehaviorTree;

namespace Game.Behaviors;

public class GatherWheelbarrow : Selector<Character>
{
	public GatherWheelbarrow()
	{
		AddNode(new Condition<Character>(CarryingWheelbarrow));
		AddNode(new GetWheelbarrow());
	}

	private TaskResult CarryingWheelbarrow(Character character, float dt)
	{
		if (character.Job.Wheelbarrow != null && character.HasItem(character.Job.Wheelbarrow))
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
