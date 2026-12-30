using Game.BehaviorTree;

namespace Game.Behaviors;

public class TakeTrainingPost : Selector<Character>
{
	public TakeTrainingPost()
	{
		AddNode(new Condition<Character>(HaveGuardPost));
		AddNode(new Action<Character>(FindGuardPost));
	}

	private TaskResult HaveGuardPost(Character character, float dt)
	{
		if (character.Job is TrainOrder)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult FindGuardPost(Character character, float dt)
	{
		if (character.FindTrainingPost())
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
