using Game.BehaviorTree;

namespace Game.Behaviors;

public class GatherComponents : Selector<Character>
{
	public GatherComponents()
	{
		AddNode(new Condition<Character>(AreComponentsGathered));
		AddNode(new GatherComponentsWithWheelBarrow());
		AddNode(new Condition<Character>(StillHaveJob));
		AddNode(new GatherNextComponent());
	}

	private TaskResult AreComponentsGathered(Character character, float dt)
	{
		if (character.Job.AreComponentsGathered())
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult StillHaveJob(Character character, float dt)
	{
		if (character.Job == null)
		{
			return TaskResult.Running;
		}
		return TaskResult.Failure;
	}
}
