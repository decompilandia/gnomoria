using Game.BehaviorTree;

namespace Game.Behaviors;

public class DropOffComponentsWB : Sequence<Character>
{
	public DropOffComponentsWB()
	{
		AddNode(new Condition<Character>(StillHaveJob));
		AddNode(new PathToDropOff());
		AddNode(new Action<Character>(DropComponents));
	}

	private TaskResult StillHaveJob(Character character, float dt)
	{
		if (character.Job == null)
		{
			return TaskResult.Failure;
		}
		return TaskResult.Success;
	}

	private TaskResult DropComponents(Character character, float dt)
	{
		Item item = character.Job.NextComponentToDrop();
		if (item == null)
		{
			return TaskResult.Failure;
		}
		character.Job.Wheelbarrow.RemoveItem(item);
		item.MoveTo(character.Position);
		if (character.Job.Wheelbarrow.ContainedResources.Count == 0)
		{
			character.DropItem(character.Job.Wheelbarrow);
		}
		return TaskResult.Success;
	}
}
