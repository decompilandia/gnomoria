using Game.BehaviorTree;

namespace Game.Behaviors;

public class PickupNextComponent : Selector<Character>
{
	public PickupNextComponent()
	{
		AddNode(new Condition<Character>(CarryingNextComponent));
		AddNode(new GetNextComponent());
	}

	private TaskResult CarryingNextComponent(Character character, float dt)
	{
		Item item = character.Job.NextComponent();
		if (item != null && character.HasItem(item))
		{
			return TaskResult.Success;
		}
		if (item == null && !character.Job.AreComponentsGathered())
		{
			character.Job.Clear();
			return TaskResult.Running;
		}
		return TaskResult.Failure;
	}
}
