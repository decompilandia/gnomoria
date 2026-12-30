using Game.BehaviorTree;

namespace Game.Behaviors;

public class Breed : Sequence<Character>
{
	public Breed()
	{
		AddNode(new Condition<Character>(InPasture));
		AddNode(new Condition<Character>(IsReadyToMate));
		AddNode(new Condition<Character>(NotClaimed));
		AddNode(new MakeBabies());
	}

	private TaskResult InPasture(Character character, float dt)
	{
		if (character.Pasture != null)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult IsReadyToMate(Character character, float dt)
	{
		if (character.Body.ReadyToMate)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult NotClaimed(Character character, float dt)
	{
		if (!character.Claimed)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
