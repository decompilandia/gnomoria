using Game.BehaviorTree;

namespace Game.Behaviors;

public class TrainCombat : Sequence<Character>
{
	public TrainCombat()
	{
		AddNode(new Condition<Character>(HaveTrainingGrounds));
		AddNode(new TakeTrainingPost());
		AddNode(new PerformJob());
	}

	private TaskResult HaveTrainingGrounds(Character character, float dt)
	{
		if (!(character.Squad.Station is TrainingStation))
		{
			return TaskResult.Failure;
		}
		return TaskResult.Success;
	}
}
